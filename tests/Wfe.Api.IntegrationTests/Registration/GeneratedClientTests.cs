using Wfe.Api.IntegrationTests.Infrastructure;
using Manage = Wfe.Client.Manage;

namespace Wfe.Api.IntegrationTests.Registration;

/// <summary>
/// The portal reaches the engine only through the generated client (ADR-007), so the client must
/// read the API's JSON. Regressions: enums arrive as strings ("Pending") and the client had no
/// string enum converter; declared error responses carry the problem code only in the typed
/// Result, so every API error showed as "Something went wrong".
/// </summary>
public sealed class GeneratedClientTests(PostgresDatabaseFixture database) : IAsyncLifetime
{
    private readonly ApiFactory _factory = new(database);

    public ValueTask InitializeAsync() => ValueTask.CompletedTask;

    public async ValueTask DisposeAsync() => await _factory.DisposeAsync();

    [Fact]
    public async Task RegisterThenVerify_ThroughGeneratedClient_ReadsEnumsAndProblemCodes()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = new Manage.RegistrationClient(_factory.CreateClient());
        var request = Registrations.NewRequest();

        var available = await client.CheckCompanyCodeAsync(request.CompanyCode, ct);
        var registered = await client.RegisterAsync(
            new Manage.RegisterCompanyRequest(
                acceptTerms: true,
                adminEmail: request.AdminEmail,
                adminFullName: request.AdminFullName,
                adminJobTitle: null,
                adminMobile: null,
                botCheckToken: null,
                brandColor: "#0E7C66",
                companyCode: request.CompanyCode,
                companyName: request.CompanyName,
                companySize: Manage.CompanySize.From51To200,
                country: request.Country,
                defaultLanguage: Manage.WorkspaceLanguage.English,
                emailLanguage: "en",
                industry: Manage.Industry.Legal,
                password: request.Password,
                timeZone: request.TimeZone),
            ct);
        var email = await Registrations.ReadVerificationEmailAsync(_factory, registered.CompanyId, ct);

        var wrongCode = email.Message.Code == "000000" ? "111111" : "000000";
        var wrong = await Should.ThrowAsync<Exception>(() =>
            client.VerifyEmailAsync(new Manage.VerifyEmailRequest(code: wrongCode, companyCode: request.CompanyCode, token: null), ct));
        var verified = await client.VerifyEmailAsync(new Manage.VerifyEmailRequest(code: email.Message.Code, companyCode: request.CompanyCode, token: null), ct);

        Wfe.UI.Components.Shared.ApiProblem.From(wrong).Code.ShouldBe("registration.verification-invalid", wrong.ToString());
        available.Available.ShouldBeTrue();
        registered.Status.ShouldBe(Manage.CompanyStatus.Pending);
        verified.Status.ShouldBe(Manage.CompanyStatus.Active);
    }
}
