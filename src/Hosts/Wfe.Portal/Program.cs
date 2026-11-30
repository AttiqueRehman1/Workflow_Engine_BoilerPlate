using Wfe.Client.Extensions;
using Wfe.Portal.Components;
using Wfe.UI.Components.Hosting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddWfeUiShell(builder.Configuration);

// The portal talks to the engine only through the generated client (ADR-007).
// Feature 3 adds the bearer-token handler that forwards the signed-in user's access token.
var apiBaseUrl = builder.Configuration.GetSection(WfeClientOptions.SectionName).Get<WfeClientOptions>()?.BaseUrl
    ?? throw new InvalidOperationException("WfeApi:BaseUrl is required: the portal reaches the engine only through its API.");
builder.Services.AddWfeManageClients(apiBaseUrl);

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
