using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Wfe.Api.Auth;
using Wfe.Api.Errors;
using Wfe.Api.Hosting;
using Wfe.Api.RateLimiting;
using Wfe.Application.Abstractions;
using Wfe.Application.Auth;
using Wfe.Application.Common;
using Wfe.Contracts.Common;
using Wfe.Contracts.V1.Management.Auth;

namespace Wfe.Api.Controllers.Manage;

/// <summary>
/// Company user sign-in, sessions and password reset (ADR-014, ADR-018). Sign-in, refresh and the
/// two password-reset calls are anonymous by ADR-017 and rate limited per IP. Tokens travel in
/// headers and bodies only, never in cookies, so they work inside cross-site iframes.
/// </summary>
[ApiController]
[Route("api/v1/manage/auth")]
[ApiExplorerSettings(GroupName = ApiSurfaces.Manage)]
public sealed class AuthController : ControllerBase
{
    private const string ProblemJson = "application/problem+json";

    [HttpPost("sign-in")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitPolicies.Anonymous)]
    [EndpointName("Auth_SignIn")]
    [EndpointSummary("Sign in")]
    [EndpointDescription("Starts a session for a user of an Active company and returns a short-lived access token and a single-use refresh token. A company whose email is not verified cannot sign in. Five wrong passwords in a row lock the account for 15 minutes; a locked account gets the same error as a wrong password.")]
    [ProducesResponseType<SignInResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemJson)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status404NotFound, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests, ProblemJson)]
    public async Task<ActionResult<SignInResponse>> SignInAsync(
        [FromBody] SignInRequest request,
        [FromServices] ICommandHandler<SignInCommand, SignInResponse> handler,
        CancellationToken cancellationToken)
    {
        var client = new ClientInfo(Request.Headers.UserAgent.ToString(), HttpContext.Connection.RemoteIpAddress?.ToString());
        var result = await handler.HandleAsync(new SignInCommand(request, client), cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitPolicies.Anonymous)]
    [EndpointName("Auth_Refresh")]
    [EndpointSummary("Refresh a session")]
    [EndpointDescription("Exchanges the refresh token for a new access token and a new refresh token. The old refresh token stops working. Presenting an old refresh token again ends the session.")]
    [ProducesResponseType<SignInResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests, ProblemJson)]
    public async Task<ActionResult<SignInResponse>> RefreshAsync(
        [FromBody] RefreshSessionRequest request,
        [FromServices] ICommandHandler<RefreshSessionCommand, SignInResponse> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new RefreshSessionCommand(request), cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpPost("sign-out")]
    [Authorize(Policy = Policies.CompanyMember)]
    [EndpointName("Auth_SignOut")]
    [EndpointSummary("Sign out")]
    [EndpointDescription("Ends the session of the access token. Its access and refresh tokens stop working at once.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemJson)]
    public async Task<IActionResult> SignOutAsync(
        [FromServices] ICommandHandler<SignOutCommand, bool> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new SignOutCommand(), cancellationToken);
        return result.ToStatusResult(this, StatusCodes.Status204NoContent);
    }

    [HttpGet("sessions")]
    [Authorize(Policy = Policies.CompanyMember)]
    [EndpointName("Auth_ListSessions")]
    [EndpointSummary("List my sessions")]
    [EndpointDescription("The signed-in user's active sessions, most recently active first, with the current one marked. Paged, at most 200 items per page.")]
    [ProducesResponseType<PagedResponse<SessionResponse>>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemJson)]
    public async Task<ActionResult<PagedResponse<SessionResponse>>> ListSessionsAsync(
        [FromServices] IQueryHandler<ListSessionsQuery, PagedResponse<SessionResponse>> handler,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = PageRequest.DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        var result = await handler.HandleAsync(new ListSessionsQuery(page, pageSize), cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpDelete("sessions/{sessionId:guid}")]
    [Authorize(Policy = Policies.CompanyMember)]
    [EndpointName("Auth_EndSession")]
    [EndpointSummary("End a session")]
    [EndpointDescription("Ends one of the signed-in user's sessions, for example a forgotten browser. Its tokens stop working at once.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemJson)]
    public async Task<IActionResult> EndSessionAsync(
        Guid sessionId,
        [FromServices] ICommandHandler<EndSessionCommand, bool> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new EndSessionCommand(sessionId), cancellationToken);
        return result.ToStatusResult(this, StatusCodes.Status204NoContent);
    }

    [HttpPost("password/forgot")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitPolicies.Anonymous)]
    [EndpointName("Auth_RequestPasswordReset")]
    [EndpointSummary("Request a password reset")]
    [EndpointDescription("Emails a one-time reset link that expires after 30 minutes, at most once a minute per user. Always returns 202, whether or not the company and email exist.")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests, ProblemJson)]
    public async Task<IActionResult> RequestPasswordResetAsync(
        [FromBody] ForgotPasswordRequest request,
        [FromServices] ICommandHandler<RequestPasswordResetCommand, bool> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new RequestPasswordResetCommand(request), cancellationToken);
        return result.ToStatusResult(this, StatusCodes.Status202Accepted);
    }

    [HttpPost("password/reset")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitPolicies.Anonymous)]
    [EndpointName("Auth_ResetPassword")]
    [EndpointSummary("Reset the password")]
    [EndpointDescription("Sets a new password with the token from the emailed link, unlocks the account and ends every session of the user. The link works once.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests, ProblemJson)]
    public async Task<IActionResult> ResetPasswordAsync(
        [FromBody] ResetPasswordRequest request,
        [FromServices] ICommandHandler<ResetPasswordCommand, bool> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new ResetPasswordCommand(request), cancellationToken);
        return result.ToStatusResult(this, StatusCodes.Status204NoContent);
    }
}
