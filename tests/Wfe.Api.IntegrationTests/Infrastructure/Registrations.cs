using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Wfe.Application.Common;
using Wfe.Application.Registration;
using Wfe.Contracts.V1.Management.Auth;
using Wfe.Contracts.V1.Management.Registration;
using Wfe.Domain.Outbox;
using Wfe.Infrastructure.Persistence;

namespace Wfe.Api.IntegrationTests.Infrastructure;

/// <summary>Registration helpers: unique valid requests, the API calls, and the emailed secrets.</summary>
internal static class Registrations
{
    public const string Password = "Str0ng!Passw0rd";

    public static RegisterCompanyRequest NewRequest(string? companyCode = null, string? email = null) => new()
    {
        CompanyName = "Test Insurance Co",
        Industry = Industry.Insurance,
        CompanySize = CompanySize.From51To200,
        Country = "SA",
        TimeZone = "Asia/Riyadh",
        DefaultLanguage = WorkspaceLanguage.ArabicAndEnglish,
        CompanyCode = companyCode ?? UniqueCode(),
        BrandColor = "#2F5BEA",
        AdminFullName = "Sara Admin",
        AdminJobTitle = "Operations lead",
        AdminEmail = email ?? UniqueEmail(),
        Password = Password,
        AcceptTerms = true,
        EmailLanguage = "en",
    };

    public static string UniqueCode() => $"co-{Guid.CreateVersion7():N}"[..20];

    public static string UniqueEmail() => $"admin-{Guid.CreateVersion7():N}@example.test";

    public static Task<HttpResponseMessage> RegisterAsync(HttpClient client, RegisterCompanyRequest request, CancellationToken ct) =>
        client.PostAsJsonAsync(new Uri("/api/v1/manage/registration", UriKind.Relative), request, TestJson.Options, ct);

    public static async Task<RegisterCompanyResponse> RegisterOkAsync(HttpClient client, RegisterCompanyRequest request, CancellationToken ct)
    {
        var response = await RegisterAsync(client, request, ct);
        response.StatusCode.ShouldBe(System.Net.HttpStatusCode.Created, await response.Content.ReadAsStringAsync(ct));
        return (await response.Content.ReadFromJsonAsync<RegisterCompanyResponse>(TestJson.Options, ct))!;
    }

    public static Task<HttpResponseMessage> VerifyAsync(HttpClient client, VerifyEmailRequest request, CancellationToken ct) =>
        client.PostAsJsonAsync(new Uri("/api/v1/manage/registration/verification", UriKind.Relative), request, TestJson.Options, ct);

    public static Task<HttpResponseMessage> SignInAsync(HttpClient client, string companyCode, string email, string password, CancellationToken ct) =>
        client.PostAsJsonAsync(
            new Uri("/api/v1/manage/auth/sign-in", UriKind.Relative),
            new SignInRequest { CompanyCode = companyCode, Email = email, Password = password },
            TestJson.Options,
            ct);

    /// <summary>The newest pending verification email of a company, read from its outbox row (the Worker is not running).</summary>
    public static async Task<VerificationEmail> ReadVerificationEmailAsync(ApiFactory factory, Guid companyId, CancellationToken ct)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<TenantContext>().Set(companyId);
        var row = await scope.ServiceProvider.GetRequiredService<WfeDbContext>().Set<OutboxEvent>()
            .Where(e => e.Type == VerificationEmailIssuer.OutboxType && e.Status == OutboxStatus.Pending)
            .OrderByDescending(e => e.CreatedAt)
            .FirstAsync(ct);

        var message = JsonSerializer.Deserialize<VerificationEmailMessage>(row.Payload, TestJson.Options)!;
        var token = QueryHelpers.ParseQuery(message.Link.Query)["token"].ToString();
        return new VerificationEmail(row.Id, message, token);
    }

    /// <summary>Registers and verifies by link. Returns the request used.</summary>
    public static async Task<RegisterCompanyRequest> RegisterVerifiedAsync(ApiFactory factory, HttpClient client, CancellationToken ct)
    {
        var request = NewRequest();
        var registered = await RegisterOkAsync(client, request, ct);
        var email = await ReadVerificationEmailAsync(factory, registered.CompanyId, ct);
        var verified = await VerifyAsync(client, new VerifyEmailRequest { CompanyCode = request.CompanyCode, Token = email.Token }, ct);
        verified.EnsureSuccessStatusCode();
        return request;
    }

    public static async Task<string> SignInTokenAsync(HttpClient client, RegisterCompanyRequest request, CancellationToken ct)
    {
        var response = await SignInAsync(client, request.CompanyCode, request.AdminEmail, Password, ct);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<SignInResponse>(TestJson.Options, ct))!.AccessToken;
    }

    public sealed record VerificationEmail(Guid OutboxId, VerificationEmailMessage Message, string Token);
}
