using Wfe.Application.Abstractions;
using Wfe.Domain.Auditing;
using Wfe.Infrastructure.Persistence;

namespace Wfe.Infrastructure.Auditing;

/// <summary>Adds an audit row to the current unit of work. It does not call SaveChanges.</summary>
internal sealed class AuditLogWriter(
    WfeDbContext dbContext,
    IClock clock,
    IIdGenerator idGenerator,
    ICurrentUser currentUser,
    ICorrelationContext correlationContext) : IAuditLog
{
    public void Record(AuditChange change)
    {
        var entry = AuditLogEntry.Record(
            idGenerator.NewId(),
            clock.UtcNow,
            change,
            new AuditActor(currentUser.UserId, currentUser.DisplayName, correlationContext.CorrelationId));

        dbContext.AuditLogs.Add(entry);
    }
}
