using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Wfe.Admin;

namespace Wfe.Api.IntegrationTests.Portals;

public sealed class AdminShellTests : IAsyncLifetime
{
    private readonly WebApplicationFactory<AdminAssembly> _factory = new AdminFactory();

    public ValueTask InitializeAsync() => ValueTask.CompletedTask;

    public async ValueTask DisposeAsync() => await _factory.DisposeAsync();

    [Theory]
    [InlineData("en", "ltr", "Platform admin")]
    [InlineData("ar", "rtl", "إدارة المنصة")]
    public async Task Home_InEachLanguage_RendersShellWithDirection(string culture, string direction, string tagline)
    {
        var response = await _factory.CreateClient().GetAsync(new Uri($"/?culture={culture}", UriKind.Relative), TestContext.Current.CancellationToken);
        var html = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        html.ShouldContain($"<html lang=\"{culture}\" dir=\"{direction}\">");
        html.ShouldContain(tagline);
        response.Headers.GetValues("Content-Security-Policy").ShouldHaveSingleItem().ShouldStartWith("frame-ancestors 'self'");
    }

    private sealed class AdminFactory : WebApplicationFactory<AdminAssembly>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder) => builder.UseEnvironment("Development");
    }
}
