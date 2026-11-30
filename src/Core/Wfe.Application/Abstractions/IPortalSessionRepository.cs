using Wfe.Domain.Users;

namespace Wfe.Application.Abstractions;

/// <summary>Portal sessions of the current tenant (tenant-filtered). Results are tracked, for state changes.</summary>
public interface IPortalSessionRepository
{
    void Add(PortalSession session);

    /// <summary>The session whose current or previous refresh token has this hash.</summary>
    Task<PortalSession?> FindByRefreshTokenHashAsync(string refreshTokenHash, CancellationToken cancellationToken);

    Task<PortalSession?> FindAsync(Guid sessionId, CancellationToken cancellationToken);

    /// <summary>Every active session of a user (at most 200).</summary>
    Task<IReadOnlyList<PortalSession>> ListActiveForUserAsync(Guid portalUserId, DateTimeOffset now, CancellationToken cancellationToken);
}
