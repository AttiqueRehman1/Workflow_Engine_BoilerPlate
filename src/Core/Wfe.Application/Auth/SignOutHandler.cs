using Wfe.Application.Abstractions;
using Wfe.Application.Common;
using Wfe.Domain.Users;

namespace Wfe.Application.Auth;

/// <summary>Ends the session of the caller's access token. Its refresh token and access token stop working at once.</summary>
public sealed class SignOutHandler(
    ITenantContext tenantContext,
    ICurrentUser currentUser,
    IPortalSessionRepository sessions,
    IUnitOfWork unitOfWork,
    IClock clock) : ICommandHandler<SignOutCommand, bool>
{
    public async Task<Result<bool>> HandleAsync(SignOutCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (!tenantContext.IsResolved)
        {
            return Errors.Tenant.Unresolved;
        }

        if (currentUser.SessionId is not { } sessionId)
        {
            // A token without a session (for example a future embed token): nothing to end.
            return true;
        }

        var session = await sessions.FindAsync(sessionId, cancellationToken);
        if (session is null)
        {
            return true;
        }

        session.End(SessionEndReason.SignedOut, clock.UtcNow);
        await unitOfWork.CommitIfUnchangedAsync(cancellationToken);
        return true;
    }
}
