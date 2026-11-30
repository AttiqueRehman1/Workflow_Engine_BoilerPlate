using Microsoft.EntityFrameworkCore;
using Wfe.Application.Abstractions;
using Wfe.Domain.Tenants;

namespace Wfe.Infrastructure.Persistence.Repositories;

internal sealed class TenantRepository(WfeDbContext dbContext) : ITenantRepository
{
    public void Add(Tenant tenant) => dbContext.Set<Tenant>().Add(tenant);

    public Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken) =>
        dbContext.Set<Tenant>().AsNoTracking().AnyAsync(t => t.Code == code, cancellationToken);

    public Task<Tenant?> FindByCodeAsync(string code, CancellationToken cancellationToken) =>
        dbContext.Set<Tenant>().SingleOrDefaultAsync(t => t.Code == code, cancellationToken);

    public Task<Tenant?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.Set<Tenant>().SingleOrDefaultAsync(t => t.Id == id, cancellationToken);
}
