namespace Wfe.Domain.Common;

/// <summary>
/// Marks an entity that belongs to one tenant. Persistence applies the global tenant
/// query filter to every implementer and stamps <see cref="TenantId"/> on insert.
/// </summary>
public interface ITenantOwned
{
    Guid TenantId { get; }
}
