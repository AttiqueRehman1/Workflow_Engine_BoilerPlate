using Microsoft.AspNetCore.Mvc;
using Wfe.Api.Correlation;
using Wfe.Contracts.Common;

namespace Wfe.Api.Errors;

/// <summary>
/// Gives every ProblemDetails, including framework-generated ones (model binding, 404,
/// 405), a catalog <c>code</c> and the request's correlation id.
/// </summary>
internal static class ProblemDetailsDefaults
{
    public static void Apply(ProblemDetailsContext context)
    {
        var problem = context.ProblemDetails;
        problem.Extensions["correlationId"] = context.HttpContext.TraceIdentifier;
        problem.Instance ??= context.HttpContext.Request.Path;
        context.HttpContext.Response.Headers[CorrelationIdMiddleware.HeaderName] = context.HttpContext.TraceIdentifier;

        if (!problem.Extensions.ContainsKey("code"))
        {
            problem.Extensions["code"] = CodeFor(problem);
        }

        // Never leak exception details or the server's activity id format to callers.
        problem.Extensions.Remove("traceId");
        problem.Extensions.Remove("exception");
    }

    private static string CodeFor(ProblemDetails problem) => problem switch
    {
        ValidationProblemDetails => ProblemCodes.ValidationFailed,
        { Status: StatusCodes.Status400BadRequest } => ProblemCodes.ValidationFailed,
        { Status: StatusCodes.Status401Unauthorized } => ProblemCodes.Unauthenticated,
        { Status: StatusCodes.Status403Forbidden } => ProblemCodes.Forbidden,
        { Status: StatusCodes.Status404NotFound } => ProblemCodes.NotFound,
        { Status: StatusCodes.Status409Conflict } => ProblemCodes.Conflict,
        _ => ProblemCodes.Unexpected,
    };
}
