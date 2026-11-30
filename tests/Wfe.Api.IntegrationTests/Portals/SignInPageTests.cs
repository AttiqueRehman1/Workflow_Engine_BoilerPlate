using System.Globalization;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Radzen;
using Wfe.Client.Manage;
using Wfe.Portal.Auth;
using Wfe.Portal.Components.Pages.Auth;

namespace Wfe.Api.IntegrationTests.Portals;

/// <summary>
/// Feature 3 "Done when": the admin signs in inside the iframe. The sign-in screen starts a
/// cookie-free session (tokens in memory, refresh token in browser storage) and returns to the
/// embedded page. Failures show a message and never end the Blazor circuit.
/// </summary>
public sealed class SignInPageTests : IDisposable
{
    private readonly BunitContext _context = new();
    private readonly FakeAuthClient _auth = new();
    private readonly InMemorySessionStore _store = new();
    private readonly CultureInfo _previousUiCulture = CultureInfo.CurrentUICulture;

    public SignInPageTests()
    {
        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en");
        _context.JSInterop.Mode = JSRuntimeMode.Loose;
        _context.Services.AddLocalization();
        _context.Services.AddRadzenComponents();
        _context.Services.AddSingleton<IConfiguration>(new ConfigurationBuilder().Build());
        _context.Services.AddSingleton(TimeProvider.System);
        _context.Services.AddSingleton<IAuthClient>(_auth);
        _context.Services.AddSingleton<ISessionStore>(_store);
        _context.Services.AddScoped<UserSession>();

        // Last: it reads services, after which bUnit accepts no new registrations.
        _context.SetRendererInfo(new RendererInfo("Server", true));
    }

    [Fact]
    public void SignIn_InEmbedMode_StartsTheSessionAndReturnsToTheEmbeddedDashboard()
    {
        var cut = RenderAt(("embed", "true"));

        Fill(cut, "acme-legal", "sara@acme.example", "Str0ng!Passw0rd");
        cut.Find("form").Submit();
        cut.WaitForAssertion(() => _context.Services.GetRequiredService<NavigationManager>().Uri.ShouldEndWith("/dashboard?embed=true"));

        _auth.LastSignIn!.CompanyCode.ShouldBe("acme-legal");
        _auth.LastSignIn.RememberMe.ShouldBe(true);
        _store.Saved!.RefreshToken.ShouldBe("refresh-1");
        _store.Saved.Persistent.ShouldBeTrue();
        _context.Services.GetRequiredService<UserSession>().User!.FullName.ShouldBe("Sara Admin");
    }

    [Fact]
    public void SignIn_WithReturnPath_GoesBackThere()
    {
        var cut = RenderAt(("returnUrl", "/account/sessions?embed=true"));

        Fill(cut, "acme-legal", "sara@acme.example", "Str0ng!Passw0rd");
        cut.Find("form").Submit();

        cut.WaitForAssertion(() => _context.Services.GetRequiredService<NavigationManager>().Uri.ShouldEndWith("/account/sessions?embed=true"));
    }

    [Theory]
    [InlineData("https://evil.example/")]
    [InlineData("//evil.example/")]
    public void SignIn_WithExternalReturnPath_GoesToTheDashboard(string returnPath)
    {
        var cut = RenderAt(("returnUrl", returnPath));

        Fill(cut, "acme-legal", "sara@acme.example", "Str0ng!Passw0rd");
        cut.Find("form").Submit();

        cut.WaitForAssertion(() => _context.Services.GetRequiredService<NavigationManager>().Uri.ShouldEndWith("/dashboard"));
    }

    [Fact]
    public void SignIn_WrongPassword_ShowsTheGenericMessageAndStaysOnThePage()
    {
        _auth.Failure = () => Problem(401, "auth.invalid-credentials");
        var cut = _context.Render<SignIn>();

        Fill(cut, "acme-legal", "sara@acme.example", "Wr0ng!Passw0rd");
        cut.Find("form").Submit();
        var alert = cut.WaitForElement(".wfe-alert-danger").TextContent;

        alert.ShouldContain("Email or password is incorrect.");
        _store.Saved.ShouldBeNull();
        _context.Services.GetRequiredService<NavigationManager>().Uri.ShouldNotContain("dashboard");
        _context.Renderer.UnhandledException.IsCompleted.ShouldBeFalse();
    }

    [Fact]
    public void SignIn_UnknownCompany_ShowsTheFieldError()
    {
        _auth.Failure = () => Problem(404, "auth.company-not-found");
        var cut = _context.Render<SignIn>();

        Fill(cut, "no-such-co", "sara@acme.example", "Str0ng!Passw0rd");
        cut.Find("form").Submit();

        cut.WaitForElement("#companyCode-error").TextContent.ShouldBe("We couldn't find this company code.");
    }

    [Fact]
    public void SignIn_ApiUnreachable_ShowsAnErrorAndTheFormStillWorks()
    {
        _auth.Failure = () => new HttpRequestException("The SSL connection could not be established.");
        var cut = _context.Render<SignIn>();

        Fill(cut, "acme-legal", "sara@acme.example", "Str0ng!Passw0rd");
        cut.Find("form").Submit();
        cut.WaitForElement(".wfe-alert-danger");
        cut.Find(".wfe-password-toggle").Click();

        _context.Renderer.UnhandledException.IsCompleted.ShouldBeFalse("an unhandled exception ends the circuit");
        cut.Find("input#password").GetAttribute("type").ShouldNotBe("password");
    }

    [Fact]
    public void SignIn_EmptyForm_ShowsFieldErrorsWithoutCallingTheApi()
    {
        var cut = _context.Render<SignIn>();

        cut.Find("form").Submit();

        cut.FindAll(".wfe-field-error").Count.ShouldBe(3);
        _auth.LastSignIn.ShouldBeNull();
    }

    [Fact]
    public void SignIn_AlreadySignedInOnThisBrowser_ContinuesWithoutTheForm()
    {
        _store.Saved = new StoredSession("acme-legal", "refresh-0", Persistent: true);

        var cut = RenderAt(("embed", "true"));

        cut.WaitForAssertion(() => _context.Services.GetRequiredService<NavigationManager>().Uri.ShouldEndWith("/dashboard?embed=true"));
        _auth.LastRefresh!.RefreshToken.ShouldBe("refresh-0");
        _store.Saved!.RefreshToken.ShouldBe("refresh-rotated");
    }

    [Fact]
    public void SignIn_LastCompanyOnThisBrowser_PrefillsTheCode()
    {
        _store.LastCompany = "acme-legal";

        var cut = _context.Render<SignIn>();

        cut.WaitForAssertion(() => cut.Find("input#companyCode").GetAttribute("value").ShouldBe("acme-legal"));
    }

    public void Dispose()
    {
        CultureInfo.CurrentUICulture = _previousUiCulture;
        _context.Dispose();
    }

    /// <summary>[SupplyParameterFromQuery] values come from the address, so navigate there first, as the browser does.</summary>
    private IRenderedComponent<SignIn> RenderAt(params (string Name, string Value)[] query)
    {
        var navigation = _context.Services.GetRequiredService<NavigationManager>();
        var uri = navigation.GetUriWithQueryParameters(
            navigation.ToAbsoluteUri("/signin").AbsoluteUri,
            query.ToDictionary(q => q.Name, q => (object?)q.Value, StringComparer.Ordinal));
        navigation.NavigateTo(uri);
        return _context.Render<SignIn>();
    }

    private static void Fill(IRenderedComponent<SignIn> cut, string companyCode, string email, string password)
    {
        cut.Find("input#companyCode").Change(companyCode);
        cut.Find("input#email").Change(email);
        cut.Find("input#password").Change(password);
    }

    private static WfeApiException<ProblemDetails> Problem(int status, string code)
    {
        var problem = new ProblemDetails(detail: null, instance: null, status: status, title: "Problem", type: null);
        problem.AdditionalProperties["code"] = code;
        return new WfeApiException<ProblemDetails>("Problem", status, string.Empty, new Dictionary<string, IEnumerable<string>>(), problem, null);
    }

    private static SignInResponse Tokens(string refreshToken) => new(
        accessToken: "access-token",
        expiresAt: DateTimeOffset.UtcNow.AddMinutes(15),
        refreshToken: refreshToken,
        refreshTokenExpiresAt: DateTimeOffset.UtcNow.AddDays(30),
        sessionId: Guid.CreateVersion7(),
        tokenType: "Bearer",
        user: new SignedInUser(
            companyCode: "acme-legal",
            companyName: "Acme Legal",
            email: "sara@acme.example",
            fullName: "Sara Admin",
            id: Guid.CreateVersion7(),
            role: PortalRole.CompanyAdmin));

    /// <summary>The generated client with the network replaced. Only sign-in and refresh are used here.</summary>
    private sealed class FakeAuthClient : AuthClient
    {
        private static readonly HttpClient Unused = new();

        public FakeAuthClient()
            : base(Unused)
        {
        }

        public Func<Exception>? Failure { get; set; }

        public SignInRequest? LastSignIn { get; private set; }

        public RefreshSessionRequest? LastRefresh { get; private set; }

        public override async Task<SignInResponse> SignInAsync(SignInRequest body, CancellationToken cancellationToken)
        {
            LastSignIn = body;
            await Task.Yield();
            return Failure is { } fail ? throw fail() : Tokens("refresh-1");
        }

        public override Task<SignInResponse> RefreshAsync(RefreshSessionRequest body, CancellationToken cancellationToken)
        {
            LastRefresh = body;
            return Task.FromResult(Tokens("refresh-rotated"));
        }
    }

    private sealed class InMemorySessionStore : ISessionStore
    {
        public StoredSession? Saved { get; set; }

        public string? LastCompany { get; set; }

        public Task<StoredSession?> LoadAsync() => Task.FromResult(Saved);

        public Task SaveAsync(StoredSession session)
        {
            Saved = session;
            return Task.CompletedTask;
        }

        public Task ClearAsync()
        {
            Saved = null;
            return Task.CompletedTask;
        }

        public Task<string?> LoadLastCompanyAsync() => Task.FromResult(LastCompany);

        public Task SaveLastCompanyAsync(string companyCode)
        {
            LastCompany = companyCode;
            return Task.CompletedTask;
        }
    }
}
