using Wfe.Application.Common;
using Wfe.Contracts.Common;
using Wfe.Contracts.V1.Management.AuditLogs;

namespace Wfe.Application.Abstractions;

/// <summary>Read-side queries over the current tenant's audit log, newest first.</summary>
public interface IAuditLogQueries
{
    Task<PagedResponse<AuditLogEntryResponse>> ListAsync(PageRequest page, CancellationToken cancellationToken);
}
