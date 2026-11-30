using Wfe.Domain.Tenants;

namespace Wfe.Application.Abstractions;

/// <summary>Companies. <see cref="Tenant"/> is the tenant itself, so these lookups are not tenant-filtered.</summary>
public interface ITenantRepository
{
    void Add(Tenant tenant);

    Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken);

    /// <summary>Tracked, for state changes.</summary>
    Task<Tenant?> FindByCodeAsync(string code, CancellationToken cancellationToken);

    /// <summary>Tracked, for state changes.</summary>
    Task<Tenant?> FindAsync(Guid id, CancellationToken cancellationToken);
}
