using Microsoft.AspNetCore.Mvc;
using Wfe.Application.Common;

namespace Wfe.Api.Errors;

/// <summary>The single mapping from a failed <see cref="Result"/> to an RFC 9457 ProblemDetails response.</summary>
internal static class ResultToProblemDetails
{
    public static ActionResult<T> ToActionResult<T>(this Result<T> result, ControllerBase controller, int successStatus = StatusCodes.Status200OK)
    {
        ArgumentNullException.ThrowIfNull(result);
        ArgumentNullException.ThrowIfNull(controller);

        return result.IsSuccess
            ? new ObjectResult(result.Value) { StatusCode = successStatus }
            : ToProblem(result.Error!, controller);
    }

    /// <summary>Success without a body (for example 202 Accepted).</summary>
    public static IActionResult ToStatusResult<T>(this Result<T> result, ControllerBase controller, int successStatus)
    {
        ArgumentNullException.ThrowIfNull(result);
        ArgumentNullException.ThrowIfNull(controller);

        return result.IsSuccess ? controller.StatusCode(successStatus) : ToProblem(result.Error!, controller);
    }

    public static ObjectResult ToProblem(Error error, ControllerBase controller)
    {
        ArgumentNullException.ThrowIfNull(error);
        ArgumentNullException.ThrowIfNull(controller);

        var status = StatusFor(error.Type);
        var problem = error.Fields is { Count: > 0 }
            ? new ValidationProblemDetails(error.Fields.ToDictionary(f => f.Key, f => f.Value))
            : new ProblemDetails();

        problem.Status = status;
        problem.Title = error.Message;
        problem.Extensions["code"] = error.Code;

        return new ObjectResult(problem)
        {
            StatusCode = status,
            ContentTypes = { "application/problem+json" },
        };
    }

    public static int StatusFor(ErrorType type) => type switch
    {
        ErrorType.Validation => StatusCodes.Status400BadRequest,
        ErrorType.NotFound => StatusCodes.Status404NotFound,
        ErrorType.Conflict => StatusCodes.Status409Conflict,
        ErrorType.Forbidden => StatusCodes.Status403Forbidden,
        ErrorType.Unauthenticated => StatusCodes.Status401Unauthorized,
        _ => StatusCodes.Status500InternalServerError,
    };
}
