using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wfe.Api.Auth;
using Wfe.Api.Errors;
using Wfe.Api.Hosting;
using Wfe.Application.Abstractions;
using Wfe.Application.Company;
using Wfe.Contracts.V1.Management.Company;

namespace Wfe.Api.Controllers.Manage;

/// <summary>The caller's company.</summary>
[ApiController]
[Route("api/v1/manage/company")]
[ApiExplorerSettings(GroupName = ApiSurfaces.Manage)]
[Authorize(Policy = Policies.CompanyMember)]
public sealed class CompanyController(IQueryHandler<GetCompanyQuery, CompanyResponse> getHandler) : ControllerBase
{
    [HttpGet]
    [EndpointName("Company_Get")]
    [EndpointSummary("Get my company")]
    [EndpointDescription("The signed-in user's company profile, its status and environment, and the five-step setup checklist.")]
    [ProducesResponseType<CompanyResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
    public async Task<ActionResult<CompanyResponse>> GetAsync(CancellationToken cancellationToken)
    {
        var result = await getHandler.HandleAsync(new GetCompanyQuery(), cancellationToken);
        return result.ToActionResult(this);
    }
}
