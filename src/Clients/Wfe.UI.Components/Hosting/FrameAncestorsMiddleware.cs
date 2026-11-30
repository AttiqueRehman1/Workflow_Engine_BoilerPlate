using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace Wfe.UI.Components.Hosting;

/// <summary>
/// Sends <c>Content-Security-Policy: frame-ancestors 'self' &lt;allowed origins&gt;</c> on every
/// response, so the portal can be framed only by itself and the configured origins.
/// <c>X-Frame-Options</c> is not sent: it cannot express an allow-list and would block embedding.
/// </summary>
internal sealed class FrameAncestorsMiddleware(RequestDelegate next, IOptions<EmbeddingOptions> options)
{
    private readonly string _policy = BuildPolicy(options.Value);

    public async Task InvokeAsync(HttpContext httpContext)
    {
        httpContext.Response.OnStarting(() =>
        {
            var headers = httpContext.Response.Headers;
            headers.ContentSecurityPolicy = _policy;
            headers.Remove("X-Frame-Options");
            return Task.CompletedTask;
        });

        await next(httpContext);
    }

    internal static string BuildPolicy(EmbeddingOptions options)
    {
        var origins = options.AllowedFrameAncestors
            .Select(o => o.TrimEnd('/'))
            .Distinct(StringComparer.OrdinalIgnoreCase);

        return string.Join(' ', origins.Prepend("'self'").Prepend("frame-ancestors"));
    }
}
