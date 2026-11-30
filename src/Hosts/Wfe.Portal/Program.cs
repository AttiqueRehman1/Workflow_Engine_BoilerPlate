using Wfe.Client.Extensions;
using Wfe.Portal.Auth;
using Wfe.Portal.Components;
using Wfe.UI.Components.Hosting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddWfeUiShell(builder.Configuration);

// The portal talks to the engine only through the generated client (ADR-007). Each circuit's
// clients send the signed-in user's access token in a header; the refresh token lives in
// encrypted browser storage, never in a cookie, so sign-in works inside iframes (ADR-018).
var apiBaseUrl = builder.Configuration.GetSection(WfeClientOptions.SectionName).Get<WfeClientOptions>()?.BaseUrl
    ?? throw new InvalidOperationException("WfeApi:BaseUrl is required: the portal reaches the engine only through its API.");
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<ISessionStore, BrowserSessionStore>();
builder.Services.AddScoped<UserSession>();
builder.Services.AddWfeManageClientsForCircuits(apiBaseUrl, services => new PortalApiHandler(services));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseWfeUiShell();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapWfeUiShellEndpoints();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

await app.RunAsync();
