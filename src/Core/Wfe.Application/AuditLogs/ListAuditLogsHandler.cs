using Wfe.Application.Abstractions;
using Wfe.Application.Common;
using Wfe.Contracts.Common;
using Wfe.Contracts.V1.Management.AuditLogs;

namespace Wfe.Application.AuditLogs;

public sealed class ListAuditLogsHandler(ITenantContext tenantContext, IAuditLogQueries queries)
    : IQueryHandler<ListAuditLogsQuery, PagedResponse<AuditLogEntryResponse>>
{
    public async Task<Result<PagedResponse<AuditLogEntryResponse>>> HandleAsync(
        ListAuditLogsQuery query,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);

        if (!tenantContext.IsResolved)
        {
            return Errors.Tenant.Unresolved;
        }

        var page = PageRequest.Create(query.Page, query.PageSize);
        if (page.IsFailure)
        {
            return page.Error!;
        }

        return await queries.ListAsync(page.Value, cancellationToken);
    }
}
