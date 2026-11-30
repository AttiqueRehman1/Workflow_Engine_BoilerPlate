using System.Net;
using System.Net.Http.Json;
using Wfe.Api.IntegrationTests.Infrastructure;
using Wfe.Contracts.Common;
using Wfe.Contracts.V1.Management.AuditLogs;
using Wfe.Contracts.V1.Management.Company;
using Wfe.Contracts.V1.Management.Registration;

namespace Wfe.Api.IntegrationTests.Registration;

/// <summary>
/// Feature 2 "Done when": a new company becomes Active through the email link; a duplicate email
/// is rejected; an unverified company cannot sign in.
/// </summary>
public sealed class CompanyRegistrationTests(PostgresDatabaseFixture database) : IAsyncLifetime
{
    private readonly ApiFactory _factory = new(database);

    public ValueTask InitializeAsync() => ValueTask.CompletedTask;

    public async ValueTask DisposeAsync() => await _factory.DisposeAsync();

    [Fact]
    public async Task Register_ThenVerifyWithEmailLink_CompanyBecomesActive()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = _factory.CreateClient();
        var request = Registrations.NewRequest();

        var registered = await Registrations.RegisterOkAsync(client, request, ct);
        var email = await Registrations.ReadVerificationEmailAsync(_factory, registered.CompanyId, ct);
        var verify = await Registrations.VerifyAsync(client, new VerifyEmailRequest { CompanyCode = request.CompanyCode, Token = email.Token }, ct);

        registered.Status.ShouldBe(CompanyStatus.Pending);
        email.Message.To.ShouldBe(request.AdminEmail);
        email.Message.Link.AbsoluteUri.ShouldStartWith($"{ApiFactory.PortalBaseUrl}verify-email?company={request.CompanyCode}&token=");
        verify.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await verify.Content.ReadFromJsonAsync<VerifyEmailResponse>(TestJson.Options, ct))!.Status.ShouldBe(CompanyStatus.Active);
    }

    [Fact]
    public async Task Register_ThenVerifyWithCode_CompanyBecomesActive()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = _factory.CreateClient();
        var request = Registrations.NewRequest();
        var registered = await Registrations.RegisterOkAsync(client, request, ct);
        var email = await Registrations.ReadVerificationEmailAsync(_factory, registered.CompanyId, ct);

        var verify = await Registrations.VerifyAsync(client, new VerifyEmailRequest { CompanyCode = request.CompanyCode, Code = email.Message.Code }, ct);

        email.Message.Code.Length.ShouldBe(6);
        (await verify.Content.ReadFromJsonAsync<VerifyEmailResponse>(TestJson.Options, ct))!.Status.ShouldBe(CompanyStatus.Active);
    }

    [Fact]
    public async Task Register_DuplicateEmail_Returns409EmailTaken()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = _factory.CreateClient();
        var first = Registrations.NewRequest();
        await Registrations.RegisterOkAsync(client, first, ct);

        var response = await Registrations.RegisterAsync(client, Registrations.NewRequest(email: first.AdminEmail.ToUpperInvariant()), ct);

        response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        (await ProblemJson.ReadCodeAsync(response, ct)).ShouldBe(ProblemCodes.EmailTaken);
    }

    [Fact]
    public async Task Register_DuplicateCompanyCode_Returns409CompanyCodeTaken()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = _factory.CreateClient();
        var first = Registrations.NewRequest();
        await Registrations.RegisterOkAsync(client, first, ct);

        var response = await Registrations.RegisterAsync(client, Registrations.NewRequest(companyCode: first.CompanyCode), ct);

        response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        (await ProblemJson.ReadCodeAsync(response, ct)).ShouldBe(ProblemCodes.CompanyCodeTaken);
    }

    [Fact]
    public async Task SignIn_UnverifiedCompany_Returns403CompanyNotVerified()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = _factory.CreateClient();
        var request = Registrations.NewRequest();
        await Registrations.RegisterOkAsync(client, request, ct);

        var response = await Registrations.SignInAsync(client, request.CompanyCode, request.AdminEmail, Registrations.Password, ct);

        response.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        (await ProblemJson.ReadCodeAsync(response, ct)).ShouldBe(ProblemCodes.CompanyNotVerified);
    }

    [Fact]
    public async Task SignIn_VerifiedCompany_ReturnsTokenThatOpensTheCompany()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = _factory.CreateClient();
        var request = await Registrations.RegisterVerifiedAsync(_factory, client, ct);

        var token = await Registrations.SignInTokenAsync(client, request, ct);
        client.DefaultRequestHeaders.Authorization = new("Bearer", token);
        var company = await client.GetFromJsonAsync<CompanyResponse>(new Uri("/api/v1/manage/company", UriKind.Relative), TestJson.Options, ct);

        company!.Code.ShouldBe(request.CompanyCode);
        company.Status.ShouldBe(CompanyStatus.Active);
        company.Environment.ShouldBe("Sandbox");
        company.SetupChecklist.Select(s => s.Key).ShouldBe(["create-module", "add-trigger", "define-entity", "design-workflow", "generate-api-key"]);
    }

    [Theory]
    [InlineData("wrong-password")]
    [InlineData("unknown-email")]
    public async Task SignIn_BadCredentials_Returns401WithTheSameCode(string mistake)
    {
        var ct = TestContext.Current.CancellationToken;
        var client = _factory.CreateClient();
        var request = await Registrations.RegisterVerifiedAsync(_factory, client, ct);
        var email = mistake == "unknown-email" ? Registrations.UniqueEmail() : request.AdminEmail;
        var password = mistake == "wrong-password" ? "Wr0ng!Password" : Registrations.Password;

        var response = await Registrations.SignInAsync(client, request.CompanyCode, email, password, ct);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        (await ProblemJson.ReadCodeAsync(response, ct)).ShouldBe(ProblemCodes.InvalidCredentials);
    }

    [Fact]
    public async Task SignIn_UnknownCompanyCode_Returns404()
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await Registrations.SignInAsync(_factory.CreateClient(), Registrations.UniqueCode(), Registrations.UniqueEmail(), Registrations.Password, ct);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        (await ProblemJson.ReadCodeAsync(response, ct)).ShouldBe(ProblemCodes.CompanyNotFound);
    }

    [Fact]
    public async Task Verify_FiveWrongCodes_RevokesTheCode()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = _factory.CreateClient();
        var request = Registrations.NewRequest();
        var registered = await Registrations.RegisterOkAsync(client, request, ct);
        var email = await Registrations.ReadVerificationEmailAsync(_factory, registered.CompanyId, ct);
        var wrong = email.Message.Code == "000000" ? "111111" : "000000";

        for (var i = 0; i < 5; i++)
        {
            var miss = await Registrations.VerifyAsync(client, new VerifyEmailRequest { CompanyCode = request.CompanyCode, Code = wrong }, ct);
            (await ProblemJson.ReadCodeAsync(miss, ct)).ShouldBe(ProblemCodes.VerificationInvalid);
        }

        var right = await Registrations.VerifyAsync(client, new VerifyEmailRequest { CompanyCode = request.CompanyCode, Code = email.Message.Code }, ct);

        right.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await ProblemJson.ReadCodeAsync(right, ct)).ShouldBe(ProblemCodes.VerificationInvalid);
    }

    [Fact]
    public async Task Verify_UnknownCompanyOrToken_ReturnsTheSameError()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = _factory.CreateClient();
        var request = Registrations.NewRequest();
        await Registrations.RegisterOkAsync(client, request, ct);

        var unknownCompany = await Registrations.VerifyAsync(client, new VerifyEmailRequest { CompanyCode = Registrations.UniqueCode(), Token = "abc" }, ct);
        var wrongToken = await Registrations.VerifyAsync(client, new VerifyEmailRequest { CompanyCode = request.CompanyCode, Token = "not-the-token" }, ct);

        (await ProblemJson.ReadCodeAsync(unknownCompany, ct)).ShouldBe(ProblemCodes.VerificationInvalid);
        (await ProblemJson.ReadCodeAsync(wrongToken, ct)).ShouldBe(ProblemCodes.VerificationInvalid);
    }

    [Fact]
    public async Task Register_InvalidFields_Returns400WithFieldErrors()
    {
        var ct = TestContext.Current.CancellationToken;
        var request = Registrations.NewRequest() with
        {
            CompanyCode = "Bad Code!",
            Password = "weak",
            AcceptTerms = false,
            Country = "XX",
            TimeZone = "Mars/Olympus",
            BrandColor = "blue",
        };

        var response = await Registrations.RegisterAsync(_factory.CreateClient(), request, ct);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblem>(TestJson.Options, ct);
        problem!.Code.ShouldBe(ProblemCodes.ValidationFailed);
        problem.Errors.Keys.ShouldBe(["companyCode", "password", "acceptTerms", "country", "timeZone", "brandColor"], ignoreOrder: true);
    }

    [Fact]
    public async Task RegisterAndVerify_WriteAuditEntries()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = _factory.CreateClient();
        var request = await Registrations.RegisterVerifiedAsync(_factory, client, ct);
        client.DefaultRequestHeaders.Authorization = new("Bearer", await Registrations.SignInTokenAsync(client, request, ct));

        var audit = await client.GetFromJsonAsync<PagedResponse<AuditLogEntryResponse>>(new Uri("/api/v1/manage/audit-logs", UriKind.Relative), TestJson.Options, ct);

        audit!.Items.Select(i => i.Action).ShouldBe(["company.activated", "company.registered"]);
        audit.Items.ShouldAllBe(i => i.After != null && !i.After.Contains(Registrations.Password, StringComparison.Ordinal));
    }

    [Fact]
    public async Task CheckCompanyCode_ReportsTakenInvalidAndFree()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = _factory.CreateClient();
        var request = Registrations.NewRequest();
        await Registrations.RegisterOkAsync(client, request, ct);

        async Task<bool> AvailableAsync(string code) =>
            (await client.GetFromJsonAsync<CompanyCodeAvailabilityResponse>(
                new Uri($"/api/v1/manage/registration/company-codes/{Uri.EscapeDataString(code)}", UriKind.Relative), TestJson.Options, ct))!.Available;

        (await AvailableAsync(request.CompanyCode)).ShouldBeFalse();
        (await AvailableAsync("admin")).ShouldBeFalse();
        (await AvailableAsync("-bad-")).ShouldBeFalse();
        (await AvailableAsync(Registrations.UniqueCode())).ShouldBeTrue();
    }

    [Fact]
    public async Task GetCompany_AsTenantA_ReturnsOnlyTenantA()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = _factory.CreateClient();
        var companyA = await Registrations.RegisterVerifiedAsync(_factory, client, ct);
        var companyB = await Registrations.RegisterVerifiedAsync(_factory, client, ct);
        client.DefaultRequestHeaders.Authorization = new("Bearer", await Registrations.SignInTokenAsync(client, companyA, ct));

        var company = await client.GetFromJsonAsync<CompanyResponse>(new Uri("/api/v1/manage/company", UriKind.Relative), TestJson.Options, ct);

        company!.Code.ShouldBe(companyA.CompanyCode);
        company.Code.ShouldNotBe(companyB.CompanyCode);
    }

    [Fact]
    public async Task SignIn_AdminOfCompanyAWithCompanyBCode_Returns401()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = _factory.CreateClient();
        var companyA = await Registrations.RegisterVerifiedAsync(_factory, client, ct);
        var companyB = await Registrations.RegisterVerifiedAsync(_factory, client, ct);

        var response = await Registrations.SignInAsync(client, companyB.CompanyCode, companyA.AdminEmail, Registrations.Password, ct);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    private sealed record ValidationProblem(string Code, Dictionary<string, string[]> Errors);
}
