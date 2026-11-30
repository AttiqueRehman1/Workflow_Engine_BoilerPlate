using Microsoft.EntityFrameworkCore;
using Wfe.Application.Abstractions;
using Wfe.Application.Common;
using Wfe.Contracts.Common;
using Wfe.Contracts.V1.Management.AuditLogs;
using Wfe.Infrastructure.Persistence;

namespace Wfe.Infrastructure.Auditing;

/// <summary>Reads the current tenant's audit log. The global tenant filter scopes every query.</summary>
internal sealed class AuditLogQueries(WfeDbContext dbContext) : IAuditLogQueries
{
    public async Task<PagedResponse<AuditLogEntryResponse>> ListAsync(PageRequest page, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(page);

        var query = dbContext.AuditLogs.AsNoTracking();

        var total = await query.LongCountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(e => e.OccurredAt)
            .ThenByDescending(e => e.Id)
            .Skip(page.Skip)
            .Take(page.PageSize)
            .Select(e => new AuditLogEntryResponse
            {
                Id = e.Id,
                OccurredAt = e.OccurredAt,
                Action = e.Action,
                TargetType = e.TargetType,
                TargetId = e.TargetId,
                ActorId = e.ActorId,
                ActorName = e.ActorName,
                Before = e.Before,
                After = e.After,
                CorrelationId = e.CorrelationId,
            })
            .ToListAsync(cancellationToken);

        return new PagedResponse<AuditLogEntryResponse>
        {
            Items = items,
            Page = page.Page,
            PageSize = page.PageSize,
            Total = total,
        };
    }
}
