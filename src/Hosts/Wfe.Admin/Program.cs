using Wfe.Admin.Components;
using Wfe.UI.Components.Hosting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddWfeUiShell(builder.Configuration);

// Platform screens call /api/v1/platform/* through Wfe.Client once those endpoints exist (ADR-007).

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
