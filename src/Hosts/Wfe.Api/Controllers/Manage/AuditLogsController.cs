using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wfe.Api.Auth;
using Wfe.Api.Errors;
using Wfe.Api.Hosting;
using Wfe.Application.Abstractions;
using Wfe.Application.AuditLogs;
using Wfe.Application.Common;
using Wfe.Contracts.Common;
using Wfe.Contracts.V1.Management.AuditLogs;

namespace Wfe.Api.Controllers.Manage;

/// <summary>The company's audit log of configuration changes.</summary>
[ApiController]
[Route("api/v1/manage/audit-logs")]
[ApiExplorerSettings(GroupName = ApiSurfaces.Manage)]
[Authorize(Policy = Policies.ViewAuditLog)]
public sealed class AuditLogsController(
    IQueryHandler<ListAuditLogsQuery, PagedResponse<AuditLogEntryResponse>> listHandler) : ControllerBase
{
    /// <summary>List the audit log</summary>
    /// <remarks>Configuration changes of the caller's company, newest first. Paged, at most 200 per page.</remarks>
    [HttpGet]
    [EndpointName("AuditLogs_List")]
    [EndpointSummary("List the audit log")]
    [EndpointDescription("Configuration changes of the caller's company, newest first. Paged, at most 200 items per page.")]
    [ProducesResponseType<PagedResponse<AuditLogEntryResponse>>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
    public async Task<ActionResult<PagedResponse<AuditLogEntryResponse>>> ListAsync(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = PageRequest.DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        var result = await listHandler.HandleAsync(new ListAuditLogsQuery(page, pageSize), cancellationToken);
        return result.ToActionResult(this);
    }
}
