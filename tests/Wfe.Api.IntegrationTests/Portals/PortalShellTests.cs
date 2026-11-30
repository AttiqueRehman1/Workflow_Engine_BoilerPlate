using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Wfe.Portal;

namespace Wfe.Api.IntegrationTests.Portals;

/// <summary>Feature 1 "Done when": the empty portal runs in English, Arabic and an iframe.</summary>
public sealed class PortalShellTests : IAsyncLifetime
{
    private readonly WebApplicationFactory<PortalAssembly> _factory = new PortalFactory();

    public ValueTask InitializeAsync() => ValueTask.CompletedTask;

    public async ValueTask DisposeAsync() => await _factory.DisposeAsync();

    [Fact]
    public async Task Home_InEnglish_RendersLeftToRight()
    {
        var html = await GetHtmlAsync("/?culture=en");

        html.ShouldContain("<html lang=\"en\" dir=\"ltr\">");
        html.ShouldContain("Dashboard");
        html.ShouldContain("wfe-sidebar");
    }

    [Fact]
    public async Task Home_InArabic_RendersRightToLeft()
    {
        var html = await GetHtmlAsync("/?culture=ar");

        html.ShouldContain("<html lang=\"ar\" dir=\"rtl\">");
        html.ShouldContain("لوحة المعلومات");
    }

    [Fact]
    public async Task Home_WithCultureCookie_UsesArabic()
    {
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        var switchResponse = await client.GetAsync(new Uri("/culture/set?culture=ar&returnUrl=/", UriKind.Relative), TestContext.Current.CancellationToken);
        var cookie = switchResponse.Headers.GetValues("Set-Cookie").ShouldHaveSingleItem();
        using var request = new HttpRequestMessage(HttpMethod.Get, "/");
        request.Headers.Add("Cookie", cookie.Split(';')[0]);
        var html = await (await client.SendAsync(request, TestContext.Current.CancellationToken)).Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        switchResponse.StatusCode.ShouldBe(HttpStatusCode.Redirect);
        html.ShouldContain("dir=\"rtl\"");
    }

    [Theory]
    [InlineData("//evil.example/")]
    [InlineData("/\\evil.example/")]
    [InlineData("https://evil.example/")]
    public async Task CultureSwitch_ExternalReturnUrl_RedirectsHome(string returnUrl)
    {
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        var response = await client.GetAsync(
            new Uri($"/culture/set?culture=ar&returnUrl={Uri.EscapeDataString(returnUrl)}", UriKind.Relative),
            TestContext.Current.CancellationToken);

        response.Headers.Location!.OriginalString.ShouldBe("/");
    }

    [Fact]
    public async Task Page_WithCultureQuery_StoresItForTheInteractiveCircuit()
    {
        var response = await _factory.CreateClient().GetAsync(new Uri("/register?culture=ar", UriKind.Relative), TestContext.Current.CancellationToken);

        response.Headers.GetValues("Set-Cookie").ShouldContain(c => c.StartsWith(".AspNetCore.Culture=c%3Dar%7Cuic%3Dar", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("/register?culture=en", "/register")]
    [InlineData("/register?embed=true&culture=en", "/register?embed=true")]
    [InlineData("/?ui-culture=en&culture=en", "/")]
    public async Task CultureSwitch_ReturnUrlWithCultureQuery_DropsItSoTheCookieApplies(string returnUrl, string expected)
    {
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        var response = await client.GetAsync(
            new Uri($"/culture/set?culture=ar&returnUrl={Uri.EscapeDataString(returnUrl)}", UriKind.Relative),
            TestContext.Current.CancellationToken);

        response.Headers.Location!.OriginalString.ShouldBe(expected);
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/iframe-test.html")]
    public async Task Response_AllowsFramingBySelfAndConfiguredOriginsOnly(string path)
    {
        var response = await _factory.CreateClient().GetAsync(new Uri(path, UriKind.Relative), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.Headers.GetValues("Content-Security-Policy").ShouldHaveSingleItem()
            .ShouldBe("frame-ancestors 'self' http://localhost:5500");
        response.Headers.Contains("X-Frame-Options").ShouldBeFalse();
    }

    [Fact]
    public async Task IframeTestPage_FramesThePortalInBothLanguages()
    {
        var html = await GetHtmlAsync("/iframe-test.html");

        html.ShouldContain("<iframe src=\"/?culture=en\"");
        html.ShouldContain("<iframe src=\"/?culture=ar\"");
    }

    [Fact]
    public async Task Home_InEmbedMode_HidesTheShell()
    {
        var html = await GetHtmlAsync("/?embed=true");

        html.ShouldContain("wfe-embed-content");
        html.ShouldNotContain("wfe-sidebar");
    }

    [Fact]
    public async Task Register_InEnglish_RendersWizardStepOneWithoutShell()
    {
        var html = await GetHtmlAsync("/register?culture=en");

        html.ShouldContain("Register your company");
        html.ShouldContain("wfe-stepper");
        html.ShouldContain("id=\"companyName\"");
        html.ShouldContain("flowengine.app/");
        html.ShouldNotContain("wfe-sidebar");
    }

    [Fact]
    public async Task Register_InArabic_RendersRightToLeftWizard()
    {
        var html = await GetHtmlAsync("/register?culture=ar");

        html.ShouldContain("dir=\"rtl\"");
        html.ShouldContain("سجّل شركتك");
        html.ShouldContain("رمز الشركة");
    }

    [Fact]
    public async Task VerifyEmailPage_BeforeInteractivity_ShowsChecking()
    {
        var html = await GetHtmlAsync("/verify-email?company=acme&token=abc&culture=en");

        html.ShouldContain("Checking your link");
    }

    [Theory]
    [InlineData("/register")]
    [InlineData("/verify-email")]
    public async Task AuthPages_AllowFramingBySelfAndConfiguredOriginsOnly(string path)
    {
        var response = await _factory.CreateClient().GetAsync(new Uri(path, UriKind.Relative), TestContext.Current.CancellationToken);

        response.Headers.GetValues("Content-Security-Policy").ShouldHaveSingleItem()
            .ShouldBe("frame-ancestors 'self' http://localhost:5500");
    }

    [Fact]
    public async Task UnknownPage_RendersNotFound()
    {
        var response = await _factory.CreateClient().GetAsync(new Uri("/no-such-page", UriKind.Relative), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        (await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken)).ShouldContain("Page not found");
    }

    [Fact]
    public void Startup_WildcardFrameAncestor_FailsValidation()
    {
        using var factory = new PortalFactory().WithWebHostBuilder(b => b.UseSetting("Embedding:AllowedFrameAncestors:0", "*"));

        Should.Throw<Exception>(() => factory.CreateClient()).ToString().ShouldContain("frame-ancestors");
    }

    [Fact]
    public async Task SignIn_InEnglish_RendersTheSplitLayoutWithoutTheShell()
    {
        var html = await GetHtmlAsync("/signin?culture=en");

        html.ShouldContain("wfe-signin-brand");
        html.ShouldContain("id=\"companyCode\"");
        html.ShouldContain("id=\"email\"");
        html.ShouldContain("id=\"password\"");
        html.ShouldContain("Keep me signed in");
        html.ShouldContain("Forgot password?");
        html.ShouldNotContain("wfe-sidebar");
    }

    [Fact]
    public async Task SignIn_InArabic_RendersRightToLeft()
    {
        var html = await GetHtmlAsync("/signin?culture=ar");

        html.ShouldContain("dir=\"rtl\"");
        html.ShouldContain("تسجيل الدخول");
        html.ShouldContain("إبقائي مسجّلًا للدخول");
    }

    [Theory]
    [InlineData("/signin?embed=true")]
    [InlineData("/forgot-password?embed=true")]
    [InlineData("/reset-password?company=acme&token=abc")]
    public async Task SignInPages_RenderAndAllowFramingBySelfAndConfiguredOriginsOnly(string path)
    {
        var response = await _factory.CreateClient().GetAsync(new Uri(path, UriKind.Relative), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.Headers.GetValues("Content-Security-Policy").ShouldHaveSingleItem()
            .ShouldBe("frame-ancestors 'self' http://localhost:5500");
        response.Headers.Contains("X-Frame-Options").ShouldBeFalse();
        // Only the antiforgery cookie of the <form> may be set; no session or token cookie (ADR-018).
        var cookies = response.Headers.TryGetValues("Set-Cookie", out var values) ? values.ToList() : [];
        cookies.ShouldAllBe(c => c.StartsWith(".AspNetCore.Antiforgery.", StringComparison.Ordinal), "signing in must not depend on cookies inside an iframe");
    }

    [Fact]
    public async Task IframeTestPage_FramesSignInInBothLanguages()
    {
        var html = await GetHtmlAsync("/iframe-test.html");

        html.ShouldContain("<iframe src=\"/signin?culture=en&amp;embed=true\"");
        html.ShouldContain("<iframe src=\"/signin?culture=ar&amp;embed=true\"");
    }

    [Fact]
    public async Task Home_BeforeTheSessionIsRestored_ShowsTheShellButNotThePage()
    {
        var html = await GetHtmlAsync("/?culture=en");

        html.ShouldContain("wfe-gate");
        html.ShouldNotContain("wfe-page-head");
    }

    private async Task<string> GetHtmlAsync(string path)
    {
        var response = await _factory.CreateClient().GetAsync(new Uri(path, UriKind.Relative), TestContext.Current.CancellationToken);
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        return await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
    }

    private sealed class PortalFactory : WebApplicationFactory<PortalAssembly>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder) => builder.UseEnvironment("Development");
    }
}
