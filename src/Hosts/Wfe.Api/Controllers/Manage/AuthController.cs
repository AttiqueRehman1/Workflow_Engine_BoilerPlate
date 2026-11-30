using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Wfe.Api.Errors;
using Wfe.Api.Hosting;
using Wfe.Api.RateLimiting;
using Wfe.Application.Abstractions;
using Wfe.Application.Auth;
using Wfe.Contracts.V1.Management.Auth;

namespace Wfe.Api.Controllers.Manage;

/// <summary>Company user sign-in (ADR-014). Anonymous by ADR-017 and rate limited per IP.</summary>
[ApiController]
[Route("api/v1/manage/auth")]
[ApiExplorerSettings(GroupName = ApiSurfaces.Manage)]
[EnableRateLimiting(RateLimitPolicies.Anonymous)]
public sealed class AuthController : ControllerBase
{
    private const string ProblemJson = "application/problem+json";

    [HttpPost("sign-in")]
    [AllowAnonymous]
    [EndpointName("Auth_SignIn")]
    [EndpointSummary("Sign in")]
    [EndpointDescription("Returns a short-lived access token for a user of an Active company. A company whose email is not verified cannot sign in. Refresh tokens, lockout and sessions come in feature 3.")]
    [ProducesResponseType<SignInResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemJson)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status404NotFound, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests, ProblemJson)]
    public async Task<ActionResult<SignInResponse>> SignInAsync(
        [FromBody] SignInRequest request,
        [FromServices] ICommandHandler<SignInCommand, SignInResponse> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new SignInCommand(request), cancellationToken);
        return result.ToActionResult(this);
    }
}
