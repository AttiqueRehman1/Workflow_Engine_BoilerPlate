using Wfe.Portal.Auth;

namespace Wfe.Api.IntegrationTests.Portals;

public sealed class SignInLinksTests
{
    [Theory]
    [InlineData("/account/sessions", false, "/account/sessions")]
    [InlineData("/account/sessions?embed=true", true, "/account/sessions?embed=true")]
    [InlineData(null, false, "/dashboard")]
    [InlineData(null, true, "/dashboard?embed=true")]
    [InlineData("https://evil.example/", false, "/dashboard")]
    [InlineData("//evil.example/", false, "/dashboard")]
    [InlineData("/\\evil.example/", false, "/dashboard")]
    [InlineData("/signin?returnUrl=/signin", false, "/dashboard")]
    public void AfterSignIn_FollowsOnlyLocalPages(string? returnPath, bool embed, string expected)
    {
        SignInLinks.AfterSignIn(returnPath, embed).ShouldBe(expected);
    }

    [Theory]
    [InlineData("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36 Edg/131.0.0.0", "Edge", "Windows")]
    [InlineData("Mozilla/5.0 (Macintosh; Intel Mac OS X 14_5) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/17.5 Safari/605.1.15", "Safari", "macOS")]
    [InlineData("Mozilla/5.0 (Linux; Android 14) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0.0.0 Mobile Safari/537.36", "Chrome", "Android")]
    [InlineData("Mozilla/5.0 (X11; Linux x86_64; rv:133.0) Gecko/20100101 Firefox/133.0", "Firefox", "Linux")]
    public void DeviceName_KnownBrowsers_AreNamed(string userAgent, string browser, string system)
    {
        var name = DeviceName.From(userAgent);

        name.ShouldNotBeNull();
        name.Value.Browser.ShouldBe(browser);
        name.Value.System.ShouldBe(system);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("curl/8.0")]
    public void DeviceName_UnknownAgent_IsNull(string? userAgent)
    {
        DeviceName.From(userAgent).ShouldBeNull();
    }
}
