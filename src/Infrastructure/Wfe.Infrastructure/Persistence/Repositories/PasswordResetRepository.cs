using Microsoft.EntityFrameworkCore;
using Wfe.Application.Abstractions;
using Wfe.Domain.Users;

namespace Wfe.Infrastructure.Persistence.Repositories;

/// <summary>Tenant-filtered by the global query filter.</summary>
internal sealed class PasswordResetRepository(WfeDbContext dbContext) : IPasswordResetRepository
{
    private const int MaxUsable = 10;

    public void Add(PasswordReset reset) => dbContext.Set<PasswordReset>().Add(reset);

    public async Task<PasswordReset?> FindUsableByTokenHashAsync(string tokenHash, DateTimeOffset now, CancellationToken cancellationToken) =>
        await dbContext.Set<PasswordReset>()
            .Where(r => r.TokenHash == tokenHash && r.ConsumedAt == null && r.RevokedAt == null && r.ExpiresAt > now)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<PasswordReset>> ListUsableForUserAsync(Guid portalUserId, DateTimeOffset now, CancellationToken cancellationToken) =>
        await dbContext.Set<PasswordReset>()
            .Where(r => r.PortalUserId == portalUserId && r.ConsumedAt == null && r.RevokedAt == null && r.ExpiresAt > now)
            .OrderByDescending(r => r.CreatedAt)
            .Take(MaxUsable)
            .ToListAsync(cancellationToken);

    public async Task<DateTimeOffset?> LastIssuedAtAsync(Guid portalUserId, CancellationToken cancellationToken) =>
        await dbContext.Set<PasswordReset>()
            .AsNoTracking()
            .Where(r => r.PortalUserId == portalUserId)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => (DateTimeOffset?)r.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);
}
