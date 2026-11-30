using Wfe.Application.Common;
using Wfe.Contracts.Common;
using Wfe.Contracts.V1.Management.Auth;

namespace Wfe.Application.Abstractions;

/// <summary>Read-only session queries of the current tenant (tenant-filtered, not tracked).</summary>
public interface IPortalSessionQueries
{
    /// <summary>True while the session exists, belongs to the user, is not ended and has not expired.</summary>
    Task<bool> IsActiveAsync(Guid sessionId, Guid portalUserId, DateTimeOffset now, CancellationToken cancellationToken);

    /// <summary>The user's active sessions, most recently active first.</summary>
    Task<PagedResponse<SessionResponse>> ListActiveAsync(
        Guid portalUserId,
        Guid? currentSessionId,
        DateTimeOffset now,
        PageRequest page,
        CancellationToken cancellationToken);
}
