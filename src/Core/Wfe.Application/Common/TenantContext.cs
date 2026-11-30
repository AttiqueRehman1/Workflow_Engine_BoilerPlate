using Wfe.Application.Abstractions;

namespace Wfe.Application.Common;

/// <summary>
/// Scoped holder of the current tenant. The Api's tenant resolution middleware or a
/// Worker job sets it once; a second, different value is a bug.
/// </summary>
public sealed class TenantContext : ITenantContext
{
    public Guid TenantId { get; private set; }

    public bool IsResolved => TenantId != Guid.Empty;

    public void Set(Guid tenantId)
    {
        if (tenantId == Guid.Empty)
        {
            throw new ArgumentException("A tenant id cannot be empty.", nameof(tenantId));
        }

        if (IsResolved && TenantId != tenantId)
        {
            throw new InvalidOperationException("The tenant is already resolved for this scope.");
        }

        TenantId = tenantId;
    }
}
