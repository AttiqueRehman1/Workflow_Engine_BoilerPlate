using Serilog.Context;

namespace Wfe.Api.Correlation;

/// <summary>
/// Accepts a safe <c>X-Correlation-Id</c> or keeps the generated trace identifier, returns it
/// on the response and adds it to every log entry of the request.
/// </summary>
internal sealed class CorrelationIdMiddleware(RequestDelegate next)
{
    public const string HeaderName = "X-Correlation-Id";
    private const int MaxLength = 100;

    public async Task InvokeAsync(HttpContext httpContext)
    {
        if (httpContext.Request.Headers.TryGetValue(HeaderName, out var values) && IsSafe(values.ToString()))
        {
            httpContext.TraceIdentifier = values.ToString();
        }

        var correlationId = httpContext.TraceIdentifier;
        httpContext.Response.OnStarting(() =>
        {
            httpContext.Response.Headers[HeaderName] = correlationId;
            return Task.CompletedTask;
        });

        using (LogContext.PushProperty("CorrelationId", correlationId))
        {
            await next(httpContext);
        }
    }

    private static bool IsSafe(string value) =>
        value.Length is > 0 and <= MaxLength
        && value.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' or '.' or ':');
}
