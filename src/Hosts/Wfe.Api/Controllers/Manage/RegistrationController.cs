using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Wfe.Api.Errors;
using Wfe.Api.Hosting;
using Wfe.Api.RateLimiting;
using Wfe.Application.Abstractions;
using Wfe.Application.Registration;
using Wfe.Contracts.V1.Management.Registration;

namespace Wfe.Api.Controllers.Manage;

/// <summary>
/// Company self-registration and email verification. Anonymous by ADR-017: rate limited per IP,
/// and registration and resend pass the bot check.
/// </summary>
[ApiController]
[Route("api/v1/manage/registration")]
[ApiExplorerSettings(GroupName = ApiSurfaces.Manage)]
[EnableRateLimiting(RateLimitPolicies.Anonymous)]
public sealed class RegistrationController : ControllerBase
{
    private const string ProblemJson = "application/problem+json";

    [HttpPost]
    [AllowAnonymous]
    [EndpointName("Registration_Register")]
    [EndpointSummary("Register a company")]
    [EndpointDescription("Creates the company (Pending, Sandbox) and its Company Admin, and emails a verification link and a 6-digit code. Nobody can sign in until the email is verified.")]
    [ProducesResponseType<RegisterCompanyResponse>(StatusCodes.Status201Created, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemJson)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status409Conflict, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests, ProblemJson)]
    public async Task<ActionResult<RegisterCompanyResponse>> RegisterAsync(
        [FromBody] RegisterCompanyRequest request,
        [FromServices] ICommandHandler<RegisterCompanyCommand, RegisterCompanyResponse> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new RegisterCompanyCommand(request), cancellationToken);
        return result.ToActionResult(this, StatusCodes.Status201Created);
    }

    [HttpPost("verification")]
    [AllowAnonymous]
    [EndpointName("Registration_VerifyEmail")]
    [EndpointSummary("Verify the admin email")]
    [EndpointDescription("Activates the company with the token from the emailed link or the 6-digit code. Links and codes work once and expire after 24 hours; five wrong codes revoke the code.")]
    [ProducesResponseType<VerifyEmailResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests, ProblemJson)]
    public async Task<ActionResult<VerifyEmailResponse>> VerifyEmailAsync(
        [FromBody] VerifyEmailRequest request,
        [FromServices] ICommandHandler<VerifyEmailCommand, VerifyEmailResponse> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new VerifyEmailCommand(request), cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpPost("verification/resend")]
    [AllowAnonymous]
    [EndpointName("Registration_ResendVerification")]
    [EndpointSummary("Resend the verification email")]
    [EndpointDescription("Sends a new link and code to the admin of a Pending company, at most once a minute. Always returns 202, whether or not the company and email exist.")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests, ProblemJson)]
    public async Task<IActionResult> ResendVerificationAsync(
        [FromBody] ResendVerificationRequest request,
        [FromServices] ICommandHandler<ResendVerificationCommand, bool> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new ResendVerificationCommand(request), cancellationToken);
        return result.ToStatusResult(this, StatusCodes.Status202Accepted);
    }

    [HttpGet("company-codes/{companyCode}")]
    [AllowAnonymous]
    [EndpointName("Registration_CheckCompanyCode")]
    [EndpointSummary("Check a company code")]
    [EndpointDescription("Tells whether a company code is valid and free to register.")]
    [ProducesResponseType<CompanyCodeAvailabilityResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests, ProblemJson)]
    public async Task<ActionResult<CompanyCodeAvailabilityResponse>> CheckCompanyCodeAsync(
        string companyCode,
        [FromServices] IQueryHandler<CheckCompanyCodeQuery, CompanyCodeAvailabilityResponse> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new CheckCompanyCodeQuery(companyCode), cancellationToken);
        return result.ToActionResult(this);
    }
}
