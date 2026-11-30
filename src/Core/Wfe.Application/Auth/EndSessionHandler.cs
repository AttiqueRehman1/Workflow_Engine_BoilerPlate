using System.Text.Json;
using Wfe.Application.Abstractions;
using Wfe.Application.Common;
using Wfe.Domain.Auditing;
using Wfe.Domain.Users;

namespace Wfe.Application.Auth;

/// <summary>
/// Ends one of the caller's sessions. Its tokens stop working at once (ADR-018). Another user's
/// session, or one in another company, is reported as not found.
/// </summary>
public sealed class EndSessionHandler(
    ITenantContext tenantContext,
    ICurrentUser currentUser,
    IPortalSessionRepository sessions,
    IAuditLog auditLog,
    IUnitOfWork unitOfWork,
    IClock clock) : ICommandHandler<EndSessionCommand, bool>
{
    public async Task<Result<bool>> HandleAsync(EndSessionCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (!tenantContext.IsResolved)
        {
            return Errors.Tenant.Unresolved;
        }

        if (!Guid.TryParse(currentUser.UserId, out var userId))
        {
            return Errors.Auth.Unauthenticated;
        }

        var now = clock.UtcNow;
        var session = await sessions.FindAsync(command.SessionId, cancellationToken);
        if (session is null || session.PortalUserId != userId || !session.IsActive(now))
        {
            return Errors.Auth.SessionNotFound;
        }

        session.End(SessionEndReason.EndedByUser, now);
        auditLog.Record(new AuditChange(
            "session.ended",
            nameof(PortalSession),
            session.Id.ToString(),
            JsonSerializer.Serialize(new { Active = true }),
            JsonSerializer.Serialize(new { Active = false, Reason = SessionEndReason.EndedByUser.ToString() })));

        await unitOfWork.CommitIfUnchangedAsync(cancellationToken);
        return true;
    }
}
