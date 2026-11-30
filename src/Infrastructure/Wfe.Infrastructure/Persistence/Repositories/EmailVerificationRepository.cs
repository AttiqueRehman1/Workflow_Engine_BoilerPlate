using Microsoft.EntityFrameworkCore;
using Wfe.Application.Abstractions;
using Wfe.Domain.Tenants;

namespace Wfe.Infrastructure.Persistence.Repositories;

/// <summary>Tenant-filtered by the global query filter.</summary>
internal sealed class EmailVerificationRepository(WfeDbContext dbContext) : IEmailVerificationRepository
{
    private const int MaxUsable = 10;

    public void Add(EmailVerification verification) => dbContext.Set<EmailVerification>().Add(verification);

    public async Task<IReadOnlyList<EmailVerification>> ListUsableAsync(DateTimeOffset now, CancellationToken cancellationToken) =>
        await dbContext.Set<EmailVerification>()
            .Where(v => v.ConsumedAt == null && v.RevokedAt == null && v.ExpiresAt > now)
            .OrderByDescending(v => v.CreatedAt)
            .Take(MaxUsable)
            .ToListAsync(cancellationToken);

    public async Task<DateTimeOffset?> LastIssuedAtAsync(Guid portalUserId, CancellationToken cancellationToken) =>
        await dbContext.Set<EmailVerification>()
            .AsNoTracking()
            .Where(v => v.PortalUserId == portalUserId)
            .OrderByDescending(v => v.CreatedAt)
            .Select(v => (DateTimeOffset?)v.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);
}
