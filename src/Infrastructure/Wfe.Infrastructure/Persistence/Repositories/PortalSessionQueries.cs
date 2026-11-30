using Microsoft.EntityFrameworkCore;
using Wfe.Application.Abstractions;
using Wfe.Application.Common;
using Wfe.Contracts.Common;
using Wfe.Contracts.V1.Management.Auth;
using Wfe.Domain.Users;

namespace Wfe.Infrastructure.Persistence.Repositories;

/// <summary>Tenant-filtered, read-only session queries.</summary>
internal sealed class PortalSessionQueries(WfeDbContext dbContext) : IPortalSessionQueries
{
    public async Task<bool> IsActiveAsync(Guid sessionId, Guid portalUserId, DateTimeOffset now, CancellationToken cancellationToken) =>
        await dbContext.Set<PortalSession>()
            .AsNoTracking()
            .AnyAsync(
                s => s.Id == sessionId && s.PortalUserId == portalUserId && s.EndedAt == null && s.ExpiresAt > now && s.AbsoluteExpiresAt > now,
                cancellationToken);

    public async Task<PagedResponse<SessionResponse>> ListActiveAsync(
        Guid portalUserId,
        Guid? currentSessionId,
        DateTimeOffset now,
        PageRequest page,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(page);

        var active = dbContext.Set<PortalSession>()
            .AsNoTracking()
            .Where(s => s.PortalUserId == portalUserId && s.EndedAt == null && s.ExpiresAt > now && s.AbsoluteExpiresAt > now);

        var total = await active.LongCountAsync(cancellationToken);
        var items = await active
            .OrderByDescending(s => s.LastRefreshedAt ?? s.CreatedAt)
            .ThenByDescending(s => s.Id)
            .Skip(page.Skip)
            .Take(page.PageSize)
            .Select(s => new SessionResponse
            {
                Id = s.Id,
                IsCurrent = currentSessionId != null && s.Id == currentSessionId,
                IsPersistent = s.IsPersistent,
                UserAgent = s.UserAgent,
                IpAddress = s.IpAddress,
                CreatedAt = s.CreatedAt,
                LastActiveAt = s.LastRefreshedAt ?? s.CreatedAt,
                ExpiresAt = s.ExpiresAt,
            })
            .ToListAsync(cancellationToken);

        return new PagedResponse<SessionResponse>
        {
            Items = items,
            Page = page.Page,
            PageSize = page.PageSize,
            Total = total,
        };
    }
}
