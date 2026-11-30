using Microsoft.AspNetCore.Mvc;

namespace Wfe.Api.Auth;

/// <summary>Writes a ProblemDetails response from middleware, outside MVC.</summary>
internal static class ProblemResponses
{
    public static async Task WriteAsync(HttpContext httpContext, int status, string code, string title)
    {
        if (httpContext.Response.HasStarted)
        {
            return;
        }

        httpContext.Response.StatusCode = status;
        var problemDetailsService = httpContext.RequestServices.GetRequiredService<IProblemDetailsService>();
        var problem = new ProblemDetails { Status = status, Title = title };
        problem.Extensions["code"] = code;

        await problemDetailsService.WriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem,
        });
    }
}
