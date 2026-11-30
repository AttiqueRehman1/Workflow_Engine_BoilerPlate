using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.HttpOverrides;
using Serilog;
using Wfe.Api.Correlation;
using Wfe.Api.Tenancy;

namespace Wfe.Api.Hosting;

internal static class ApiApplicationBuilderExtensions
{
    /// <summary>The middleware order from api-host.md.</summary>
    public static WebApplication UseWfeApi(this WebApplication app)
    {
        app.UseForwardedHeaders(new ForwardedHeadersOptions
        {
            ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto,
        });
        app.UseExceptionHandler();
        app.UseStatusCodePages();
        app.UseMiddleware<CorrelationIdMiddleware>();
        app.UseSerilogRequestLogging();

        if (!app.Environment.IsDevelopment())
        {
            app.UseHsts();
            app.UseHttpsRedirection();
        }

        app.UseCors(ApiServiceCollectionExtensions.PortalCorsPolicy);
        app.UseAuthentication();
        app.UseMiddleware<TenantResolutionMiddleware>();
        app.UseAuthorization();
        app.UseRateLimiter();

        app.MapControllers();

        app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false }).AllowAnonymous();
        app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = c => c.Tags.Contains("ready") }).AllowAnonymous();

        // OpenAPI documents are anonymous outside production only (api-host.md).
        if (!app.Environment.IsProduction())
        {
            app.MapOpenApi("/openapi/{documentName}.json").AllowAnonymous();
        }

        return app;
    }
}
