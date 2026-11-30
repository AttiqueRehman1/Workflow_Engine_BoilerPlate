using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Wfe.Api.IntegrationTests.Infrastructure;
using Wfe.Contracts.Common;
using Wfe.Contracts.V1.Management.AuditLogs;

namespace Wfe.Api.IntegrationTests.Auth;

/// <summary>Feature 3 "Done when": password reset works, through a single-use emailed link (ADR-017).</summary>
public sealed class PasswordResetTests(PostgresDatabaseFixture database) : IAsyncLifetime
{
    private readonly ApiFactory _factory = new(database);

    public ValueTask InitializeAsync() => ValueTask.CompletedTask;

    public async ValueTask DisposeAsync() => await _factory.DisposeAsync();

    [Fact]
    public async Task ResetPassword_WithEmailedLink_SetsThePasswordUnlocksAndEndsEverySession()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = _factory.CreateClient();
        var (request, companyId) = await AuthCalls.RegisterVerifiedAsync(_factory, client, ct);
        var before = await AuthCalls.SignInOkAsync(client, request, ct);
        for (var i = 0; i < 5; i++)
        {
            await Registrations.SignInAsync(client, request.CompanyCode, request.AdminEmail, "Wr0ng!Password", ct);
        }

        var forgot = await AuthCalls.ForgotPasswordAsync(client, request.CompanyCode, request.AdminEmail, ct);
        var email = (await AuthCalls.ReadResetEmailsAsync(_factory, companyId, ct)).ShouldHaveSingleItem();
        var reset = await AuthCalls.ResetPasswordAsync(client, request.CompanyCode, email.Token, AuthCalls.NewPassword, ct);

        forgot.StatusCode.ShouldBe(HttpStatusCode.Accepted);
        email.Message.To.ShouldBe(request.AdminEmail);
        email.Message.Link.AbsoluteUri.ShouldStartWith($"{ApiFactory.PortalBaseUrl}reset-password?company={request.CompanyCode}&token=");
        reset.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        var oldSession = await AuthCalls.GetCompanyAsync(client, before.AccessToken, ct);
        oldSession.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        (await ProblemJson.ReadCodeAsync(oldSession, ct)).ShouldBe(ProblemCodes.SessionEnded);
        (await AuthCalls.RefreshAsync(client, request.CompanyCode, before.RefreshToken, ct)).StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        (await Registrations.SignInAsync(client, request.CompanyCode, request.AdminEmail, Registrations.Password, ct)).StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        await AuthCalls.SignInOkAsync(client, request, ct, AuthCalls.NewPassword);
    }

    [Fact]
    public async Task ResetPassword_LinkUsedTwice_Returns400ResetLinkInvalid()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = _factory.CreateClient();
        var (request, companyId) = await AuthCalls.RegisterVerifiedAsync(_factory, client, ct);
        await AuthCalls.ForgotPasswordAsync(client, request.CompanyCode, request.AdminEmail, ct);
        var email = (await AuthCalls.ReadResetEmailsAsync(_factory, companyId, ct)).ShouldHaveSingleItem();

        var first = await AuthCalls.ResetPasswordAsync(client, request.CompanyCode, email.Token, AuthCalls.NewPassword, ct);
        var second = await AuthCalls.ResetPasswordAsync(client, request.CompanyCode, email.Token, "An0ther!Passw0rd", ct);

        first.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        second.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await ProblemJson.ReadCodeAsync(second, ct)).ShouldBe(ProblemCodes.ResetLinkInvalid);
    }

    [Fact]
    public async Task ResetPassword_UnknownCompanyOrToken_ReturnsTheSameError()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = _factory.CreateClient();
        var (request, _) = await AuthCalls.RegisterVerifiedAsync(_factory, client, ct);

        var wrongToken = await AuthCalls.ResetPasswordAsync(client, request.CompanyCode, "not-a-real-token", AuthCalls.NewPassword, ct);
        var wrongCompany = await AuthCalls.ResetPasswordAsync(client, Registrations.UniqueCode(), "not-a-real-token", AuthCalls.NewPassword, ct);

        (await ProblemJson.ReadCodeAsync(wrongToken, ct)).ShouldBe(ProblemCodes.ResetLinkInvalid);
        (await ProblemJson.ReadCodeAsync(wrongCompany, ct)).ShouldBe(ProblemCodes.ResetLinkInvalid);
    }

    [Fact]
    public async Task ResetPassword_WeakPassword_Returns400OnNewPasswordAndKeepsTheLink()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = _factory.CreateClient();
        var (request, companyId) = await AuthCalls.RegisterVerifiedAsync(_factory, client, ct);
        await AuthCalls.ForgotPasswordAsync(client, request.CompanyCode, request.AdminEmail, ct);
        var email = (await AuthCalls.ReadResetEmailsAsync(_factory, companyId, ct)).ShouldHaveSingleItem();

        var weak = await AuthCalls.ResetPasswordAsync(client, request.CompanyCode, email.Token, "weak", ct);
        var body = await weak.Content.ReadFromJsonAsync<JsonElement>(ct);
        var strong = await AuthCalls.ResetPasswordAsync(client, request.CompanyCode, email.Token, AuthCalls.NewPassword, ct);

        weak.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        body.GetProperty("errors").TryGetProperty("newPassword", out _).ShouldBeTrue();
        strong.StatusCode.ShouldBe(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task ForgotPassword_UnknownEmailOrCompany_Returns202AndSendsNothing()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = _factory.CreateClient();
        var (request, companyId) = await AuthCalls.RegisterVerifiedAsync(_factory, client, ct);

        var unknownEmail = await AuthCalls.ForgotPasswordAsync(client, request.CompanyCode, Registrations.UniqueEmail(), ct);
        var unknownCompany = await AuthCalls.ForgotPasswordAsync(client, Registrations.UniqueCode(), request.AdminEmail, ct);

        unknownEmail.StatusCode.ShouldBe(HttpStatusCode.Accepted);
        unknownCompany.StatusCode.ShouldBe(HttpStatusCode.Accepted);
        (await AuthCalls.ReadResetEmailsAsync(_factory, companyId, ct)).ShouldBeEmpty();
    }

    [Fact]
    public async Task ForgotPassword_TwiceWithinAMinute_SendsOneEmail()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = _factory.CreateClient();
        var (request, companyId) = await AuthCalls.RegisterVerifiedAsync(_factory, client, ct);

        await AuthCalls.ForgotPasswordAsync(client, request.CompanyCode, request.AdminEmail, ct);
        var again = await AuthCalls.ForgotPasswordAsync(client, request.CompanyCode, request.AdminEmail, ct);

        again.StatusCode.ShouldBe(HttpStatusCode.Accepted);
        (await AuthCalls.ReadResetEmailsAsync(_factory, companyId, ct)).Count.ShouldBe(1);
    }

    [Fact]
    public async Task ResetPassword_WritesAnAuditEntryForTheCompanyOnly()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = _factory.CreateClient();
        var (request, companyId) = await AuthCalls.RegisterVerifiedAsync(_factory, client, ct);
        await AuthCalls.ForgotPasswordAsync(client, request.CompanyCode, request.AdminEmail, ct);
        var email = (await AuthCalls.ReadResetEmailsAsync(_factory, companyId, ct)).ShouldHaveSingleItem();
        await AuthCalls.ResetPasswordAsync(client, request.CompanyCode, email.Token, AuthCalls.NewPassword, ct);
        var tokens = await AuthCalls.SignInOkAsync(client, request, ct, AuthCalls.NewPassword);

        var response = await AuthCalls.SendAsync(client, HttpMethod.Get, "/api/v1/manage/audit-logs", tokens.AccessToken, ct);
        var audit = (await response.Content.ReadFromJsonAsync<PagedResponse<AuditLogEntryResponse>>(TestJson.Options, ct))!;

        audit.Items.ShouldContain(e => e.Action == "user.password-reset");
    }
}
