using Microsoft.EntityFrameworkCore;
using Wfe.Application.Abstractions;
using Wfe.Domain.Users;

namespace Wfe.Infrastructure.Persistence.Repositories;

/// <summary>Tenant-filtered by the global query filter. Results are tracked.</summary>
internal sealed class PortalSessionRepository(WfeDbContext dbContext) : IPortalSessionRepository
{
    private const int MaxActive = 200;

    public void Add(PortalSession session) => dbContext.Set<PortalSession>().Add(session);

    public async Task<PortalSession?> FindByRefreshTokenHashAsync(string refreshTokenHash, CancellationToken cancellationToken) =>
        await dbContext.Set<PortalSession>()
            .Where(s => s.RefreshTokenHash == refreshTokenHash || s.PreviousRefreshTokenHash == refreshTokenHash)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<PortalSession?> FindAsync(Guid sessionId, CancellationToken cancellationToken) =>
        await dbContext.Set<PortalSession>().FirstOrDefaultAsync(s => s.Id == sessionId, cancellationToken);

    public async Task<IReadOnlyList<PortalSession>> ListActiveForUserAsync(Guid portalUserId, DateTimeOffset now, CancellationToken cancellationToken) =>
        await dbContext.Set<PortalSession>()
            .Where(s => s.PortalUserId == portalUserId && s.EndedAt == null && s.ExpiresAt > now && s.AbsoluteExpiresAt > now)
            .OrderByDescending(s => s.CreatedAt)
            .Take(MaxActive)
            .ToListAsync(cancellationToken);
}
