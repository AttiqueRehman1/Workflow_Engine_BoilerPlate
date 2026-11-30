using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Wfe.Application.Auth;
using Wfe.Application.Common;
using Wfe.Contracts.Common;
using Wfe.Contracts.V1.Management.Auth;
using Wfe.Contracts.V1.Management.Registration;
using Wfe.Domain.Outbox;
using Wfe.Infrastructure.Persistence;

namespace Wfe.Api.IntegrationTests.Infrastructure;

/// <summary>Feature 3 helpers: sign-in with full tokens, refresh, sessions and the emailed reset link.</summary>
internal static class AuthCalls
{
    public const string NewPassword = "N3w!Passw0rd";

    /// <summary>Registers and verifies a company. Returns the request and the company id.</summary>
    public static async Task<(RegisterCompanyRequest Request, Guid CompanyId)> RegisterVerifiedAsync(ApiFactory factory, HttpClient client, CancellationToken ct)
    {
        var request = Registrations.NewRequest();
        var registered = await Registrations.RegisterOkAsync(client, request, ct);
        var email = await Registrations.ReadVerificationEmailAsync(factory, registered.CompanyId, ct);
        var verified = await Registrations.VerifyAsync(client, new VerifyEmailRequest { CompanyCode = request.CompanyCode, Token = email.Token }, ct);
        verified.EnsureSuccessStatusCode();
        return (request, registered.CompanyId);
    }

    public static async Task<SignInResponse> SignInOkAsync(HttpClient client, RegisterCompanyRequest request, CancellationToken ct, string? password = null)
    {
        var response = await Registrations.SignInAsync(client, request.CompanyCode, request.AdminEmail, password ?? Registrations.Password, ct);
        response.StatusCode.ShouldBe(HttpStatusCode.OK, await response.Content.ReadAsStringAsync(ct));
        return (await response.Content.ReadFromJsonAsync<SignInResponse>(TestJson.Options, ct))!;
    }

    public static Task<HttpResponseMessage> RefreshAsync(HttpClient client, string companyCode, string refreshToken, CancellationToken ct) =>
        client.PostAsJsonAsync(
            new Uri("/api/v1/manage/auth/refresh", UriKind.Relative),
            new RefreshSessionRequest { CompanyCode = companyCode, RefreshToken = refreshToken },
            TestJson.Options,
            ct);

    public static async Task<HttpResponseMessage> SendAsync(HttpClient client, HttpMethod method, string path, string accessToken, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(method, new Uri(path, UriKind.Relative));
        request.Headers.Authorization = new("Bearer", accessToken);
        return await client.SendAsync(request, ct);
    }

    public static Task<HttpResponseMessage> GetCompanyAsync(HttpClient client, string accessToken, CancellationToken ct) =>
        SendAsync(client, HttpMethod.Get, "/api/v1/manage/company", accessToken, ct);

    public static async Task<PagedResponse<SessionResponse>> ListSessionsAsync(HttpClient client, string accessToken, CancellationToken ct)
    {
        var response = await SendAsync(client, HttpMethod.Get, "/api/v1/manage/auth/sessions", accessToken, ct);
        response.StatusCode.ShouldBe(HttpStatusCode.OK, await response.Content.ReadAsStringAsync(ct));
        return (await response.Content.ReadFromJsonAsync<PagedResponse<SessionResponse>>(TestJson.Options, ct))!;
    }

    public static Task<HttpResponseMessage> EndSessionAsync(HttpClient client, Guid sessionId, string accessToken, CancellationToken ct) =>
        SendAsync(client, HttpMethod.Delete, $"/api/v1/manage/auth/sessions/{sessionId}", accessToken, ct);

    public static Task<HttpResponseMessage> ForgotPasswordAsync(HttpClient client, string companyCode, string email, CancellationToken ct) =>
        client.PostAsJsonAsync(
            new Uri("/api/v1/manage/auth/password/forgot", UriKind.Relative),
            new ForgotPasswordRequest { CompanyCode = companyCode, Email = email, EmailLanguage = "en" },
            TestJson.Options,
            ct);

    public static Task<HttpResponseMessage> ResetPasswordAsync(HttpClient client, string companyCode, string token, string newPassword, CancellationToken ct) =>
        client.PostAsJsonAsync(
            new Uri("/api/v1/manage/auth/password/reset", UriKind.Relative),
            new ResetPasswordRequest { CompanyCode = companyCode, Token = token, NewPassword = newPassword },
            TestJson.Options,
            ct);

    /// <summary>The pending password-reset emails of a company, newest first, read from the outbox (the Worker is not running).</summary>
    public static async Task<IReadOnlyList<ResetEmail>> ReadResetEmailsAsync(ApiFactory factory, Guid companyId, CancellationToken ct)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<TenantContext>().Set(companyId);
        var rows = await scope.ServiceProvider.GetRequiredService<WfeDbContext>().Set<OutboxEvent>()
            .Where(e => e.Type == RequestPasswordResetHandler.OutboxType && e.Status == OutboxStatus.Pending)
            .OrderByDescending(e => e.CreatedAt)
            .ToListAsync(ct);

        return rows.Select(row =>
        {
            var message = JsonSerializer.Deserialize<PasswordResetEmailMessage>(row.Payload, TestJson.Options)!;
            var token = QueryHelpers.ParseQuery(message.Link.Query)["token"].ToString();
            return new ResetEmail(message, token);
        }).ToList();
    }

    public sealed record ResetEmail(PasswordResetEmailMessage Message, string Token);
}
