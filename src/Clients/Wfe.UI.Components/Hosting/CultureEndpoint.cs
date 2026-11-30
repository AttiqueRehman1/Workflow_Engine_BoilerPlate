using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.WebUtilities;
using Wfe.UI.Components.Layout;

namespace Wfe.UI.Components.Hosting;

/// <summary>
/// <c>GET /culture/set?culture=ar&amp;returnUrl=/dashboard</c>: stores the UI language in the
/// culture cookie and redirects back. Only local return URLs are followed (no open redirect).
/// Feature 3 also stores the choice on the signed-in user.
/// </summary>
internal static class CultureEndpoint
{
    public static IEndpointConventionBuilder MapCultureEndpoint(this IEndpointRouteBuilder endpoints) =>
        endpoints.MapGet(UiCultures.SwitchPath, (string? culture, string? returnUrl, HttpContext httpContext) =>
        {
            if (culture is not null && UiCultures.Supported.Contains(culture, StringComparer.OrdinalIgnoreCase))
            {
                AppendCultureCookie(httpContext, culture);
            }

            return Results.LocalRedirect(IsLocal(returnUrl) ? WithoutCultureQuery(returnUrl!) : "/");
        }).AllowAnonymous();

    /// <summary>Stores a supported UI language in the culture cookie.</summary>
    internal static void AppendCultureCookie(HttpContext httpContext, string culture) =>
        httpContext.Response.Cookies.Append(
            CookieRequestCultureProvider.DefaultCookieName,
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
            new CookieOptions
            {
                MaxAge = TimeSpan.FromDays(365),
                IsEssential = true,
                HttpOnly = true,
                Secure = httpContext.Request.IsHttps,
                SameSite = SameSiteMode.Lax,
            });

    /// <summary>
    /// Drops <c>culture</c> and <c>ui-culture</c> from the return URL: the query string outranks the
    /// cookie, so <c>/register?culture=en</c> would otherwise stay English after switching to Arabic.
    /// </summary>
    internal static string WithoutCultureQuery(string url)
    {
        var queryStart = url.IndexOf('?', StringComparison.Ordinal);
        if (queryStart < 0)
        {
            return url;
        }

        var kept = QueryHelpers.ParseQuery(url[queryStart..])
            .Where(p => !p.Key.Equals("culture", StringComparison.OrdinalIgnoreCase) && !p.Key.Equals("ui-culture", StringComparison.OrdinalIgnoreCase))
            .SelectMany(p => p.Value.Select(v => new KeyValuePair<string, string?>(p.Key, v)));

        return url[..queryStart] + QueryString.Create(kept).ToUriComponent();
    }

    internal static bool IsLocal(string? url) =>
        !string.IsNullOrEmpty(url)
        && url[0] == '/'
        && (url.Length == 1 || (url[1] != '/' && url[1] != '\\'));
}
