using System.Globalization;
using Bunit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Radzen;
using Radzen.Blazor;
using Wfe.Client.Manage;
using Wfe.Portal.Components.Pages.Registration;

namespace Wfe.Api.IntegrationTests.Portals;

/// <summary>
/// The registration wizard's Back and Continue actions (design doc 09). Regression: when the
/// portal could not reach the API (for example an untrusted development certificate), the
/// company-code check threw, the Blazor circuit ended and no button on the page responded.
/// </summary>
public sealed class RegisterWizardTests : IDisposable
{
    private readonly BunitContext _context = new();
    private readonly UnreachableRegistrationClient _client = new();
    private readonly CultureInfo _previousUiCulture = CultureInfo.CurrentUICulture;

    public RegisterWizardTests()
    {
        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en");
        _context.JSInterop.Mode = JSRuntimeMode.Loose;
        _context.Services.AddLocalization();
        _context.Services.AddRadzenComponents();
        _context.Services.AddSingleton<IConfiguration>(new ConfigurationBuilder().Build());
        _context.Services.AddSingleton<IRegistrationClient>(_client);
    }

    [Fact]
    public void CompanyCodeCheck_ApiUnreachable_WizardKeepsWorking()
    {
        var cut = _context.Render<Register>();

        FillCompanyStep(cut);
        cut.WaitForState(() => _client.CodeChecks > 0);
        cut.Find("button.wfe-btn-continue").Click();
        var afterContinue = Heading(cut);
        cut.Find("button.wfe-btn-back").Click();

        _context.Renderer.UnhandledException.IsCompleted.ShouldBeFalse("an unhandled exception ends the circuit");
        afterContinue.ShouldBe("Admin account");
        Heading(cut).ShouldBe("Company details");
        cut.Find("input#companyName").GetAttribute("value").ShouldBe("Acme Legal");
    }

    [Fact]
    public void Back_OnFirstStep_IsDisabled()
    {
        var cut = _context.Render<Register>();

        cut.Find("button.wfe-btn-back").HasAttribute("disabled").ShouldBeTrue();
    }

    [Fact]
    public void Continue_WithEmptyCompanyStep_StaysAndShowsErrors()
    {
        var cut = _context.Render<Register>();

        cut.Find("button.wfe-btn-continue").Click();

        Heading(cut).ShouldBe("Company details");
        cut.FindAll(".wfe-field-error").Count.ShouldBeGreaterThanOrEqualTo(4);
    }

    [Fact]
    public void FieldError_AfterTheFieldChanges_Disappears()
    {
        var cut = _context.Render<Register>();
        cut.Find("button.wfe-btn-continue").Click();
        var before = cut.FindAll("#companyName-error").Count;

        cut.Find("input#companyName").Change("Acme Legal");

        before.ShouldBe(1);
        cut.FindAll("#companyName-error").ShouldBeEmpty();
        cut.FindAll("#industry-error").Count.ShouldBe(1);
    }

    [Fact]
    public void Summary_TypingCompanyName_UpdatesCompanyAndWorkspaceUrl()
    {
        var cut = _context.Render<Register>();

        cut.Find("input#companyName").Change("Acme Legal");

        var values = cut.FindAll(".wfe-summary dd").Select(dd => dd.TextContent.Trim()).ToList();
        values[0].ShouldBe("Acme Legal");
        values[2].ShouldBe("acme-legal");
    }

    [Fact]
    public void CreateWorkspace_ApiUnreachable_ShowsErrorAndBackStillWorks()
    {
        var cut = _context.Render<Register>();
        GoToVerifyStep(cut);
        cut.Find("#acceptTerms-label").Click();

        cut.FindAll("button").Single(b => b.TextContent.Contains("Create workspace", StringComparison.Ordinal)).Click();
        var alert = cut.WaitForElement(".wfe-alert-danger").TextContent;
        cut.Find("button.wfe-btn-back").Click();

        _context.Renderer.UnhandledException.IsCompleted.ShouldBeFalse("an unhandled exception ends the circuit");
        alert.ShouldNotBeNullOrWhiteSpace();
        Heading(cut).ShouldBe("Workspace setup");
    }

    [Fact]
    public void TermsLabel_Click_TicksAndUnticksTheBox()
    {
        var cut = _context.Render<Register>();
        GoToVerifyStep(cut);

        cut.Find("#acceptTerms-label").Click();
        var afterFirst = cut.Find("#acceptTerms").GetAttribute("aria-checked");
        cut.Find("#acceptTerms-label").Click();

        afterFirst.ShouldBe("true");
        cut.Find("#acceptTerms").GetAttribute("aria-checked").ShouldBe("false");
    }

    public void Dispose()
    {
        CultureInfo.CurrentUICulture = _previousUiCulture;
        _context.Dispose();
    }

    private static string Heading(IRenderedComponent<Register> cut) => cut.Find(".wfe-section-head h2").TextContent;

    private static void GoToVerifyStep(IRenderedComponent<Register> cut)
    {
        FillCompanyStep(cut);
        cut.Find("button.wfe-btn-continue").Click();
        cut.Find("input#fullName").Change("Sara Admin");
        cut.Find("input#email").Change("sara@acme.example");
        cut.Find("input#password").Input("Passw0rd!x");
        cut.Find("input#confirmPassword").Change("Passw0rd!x");
        cut.Find("button.wfe-btn-continue").Click();
        cut.Find("button.wfe-btn-continue").Click();
        Heading(cut).ShouldBe("Verify your email");
    }

    private static void FillCompanyStep(IRenderedComponent<Register> cut)
    {
        cut.Find("input#companyName").Change("Acme Legal");
        cut.InvokeAsync(() => cut.FindComponent<RadzenDropDown<Industry?>>().Instance.ValueChanged.InvokeAsync(Industry.Legal));
        var strings = cut.FindComponents<RadzenDropDown<string>>();
        cut.InvokeAsync(() => strings[0].Instance.ValueChanged.InvokeAsync("KW"));
        cut.InvokeAsync(() => strings[1].Instance.ValueChanged.InvokeAsync("Asia/Kuwait"));

        // Leaving the company code field runs the availability check against the unreachable API.
        cut.Find("input#companyCode").Change("acme-legal-kw");
    }

    /// <summary>
    /// Every call fails the way an untrusted certificate or a stopped API does: asynchronously,
    /// after the request has started.
    /// </summary>
    private sealed class UnreachableRegistrationClient : IRegistrationClient
    {
        private int _codeChecks;

        public int CodeChecks => Volatile.Read(ref _codeChecks);

        public Task<RegisterCompanyResponse> RegisterAsync(RegisterCompanyRequest body) => FailAsync<RegisterCompanyResponse>();

        public Task<RegisterCompanyResponse> RegisterAsync(RegisterCompanyRequest body, CancellationToken cancellationToken) => FailAsync<RegisterCompanyResponse>();

        public Task<VerifyEmailResponse> VerifyEmailAsync(VerifyEmailRequest body) => FailAsync<VerifyEmailResponse>();

        public Task<VerifyEmailResponse> VerifyEmailAsync(VerifyEmailRequest body, CancellationToken cancellationToken) => FailAsync<VerifyEmailResponse>();

        public Task ResendVerificationAsync(ResendVerificationRequest body) => FailAsync<bool>();

        public Task ResendVerificationAsync(ResendVerificationRequest body, CancellationToken cancellationToken) => FailAsync<bool>();

        public Task<CompanyCodeAvailabilityResponse> CheckCompanyCodeAsync(string companyCode) =>
            CheckCompanyCodeAsync(companyCode, CancellationToken.None);

        public Task<CompanyCodeAvailabilityResponse> CheckCompanyCodeAsync(string companyCode, CancellationToken cancellationToken)
        {
            Interlocked.Increment(ref _codeChecks);
            return FailAsync<CompanyCodeAvailabilityResponse>();
        }

        private static async Task<T> FailAsync<T>()
        {
            await Task.Yield();
            throw new HttpRequestException("The SSL connection could not be established.");
        }
    }
}
