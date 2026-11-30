using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Radzen;
using Wfe.UI.Components.Layout;

namespace Wfe.UI.Components.Hosting;

/// <summary>Shared host setup for Wfe.Admin and Wfe.Portal: Radzen, English/Arabic, iframe CSP.</summary>
public static class UiShellHostingExtensions
{
    public static IServiceCollection AddWfeUiShell(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddRadzenComponents();
        services.AddLocalization();

        // Render Arabic (and any other script) as text, not as &#x...; entities.
        services.AddWebEncoders(o => o.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));
        services.Configure<RequestLocalizationOptions>(options =>
        {
            var cultures = UiCultures.Supported.Select(c => new CultureInfo(c)).ToList();
            options.DefaultRequestCulture = new Microsoft.AspNetCore.Localization.RequestCulture(UiCultures.English);
            options.SupportedCultures = cultures;
            options.SupportedUICultures = cultures;
        });

        services.AddOptions<EmbeddingOptions>()
            .Bind(configuration.GetSection(EmbeddingOptions.SectionName))
            .ValidateOnStart();
        services.AddSingleton<IValidateOptions<EmbeddingOptions>, EmbeddingOptionsValidator>();

        // frame-ancestors governs framing; X-Frame-Options cannot express an allow-list.
        services.Configure<AntiforgeryOptions>(o => o.SuppressXFrameOptionsHeader = true);

        return services;
    }

    /// <summary>Adds request localization (query string, cookie, Accept-Language) and the frame-ancestors CSP.</summary>
    public static IApplicationBuilder UseWfeUiShell(this IApplicationBuilder app)
    {
        app.UseMiddleware<FrameAncestorsMiddleware>();
        app.UseRequestLocalization();

        // ?culture=ar applies only to the request that carries it. The interactive circuit
        // connects without it and would fall back to English, so remember it in the cookie.
        app.Use(async (context, next) =>
        {
            var culture = context.Request.Query["culture"].ToString();
            if (UiCultures.Supported.Contains(culture, StringComparer.OrdinalIgnoreCase)
                && !context.Request.Path.Equals(UiCultures.SwitchPath, StringComparison.OrdinalIgnoreCase))
            {
                CultureEndpoint.AppendCultureCookie(context, culture);
            }

            await next(context);
        });
        return app;
    }

    public static IEndpointRouteBuilder MapWfeUiShellEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapCultureEndpoint();
        return endpoints;
    }
}
