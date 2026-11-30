using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Wfe.Application.Abstractions;
using Wfe.Domain.Common;

namespace Wfe.Infrastructure.Persistence.Interceptors;

/// <summary>
/// Sets <see cref="ITenantOwned.TenantId"/> on every new row from the current tenant context,
/// and refuses to save tenant-owned rows when no tenant is resolved or when a row would
/// move to another tenant.
/// </summary>
internal sealed class TenantStampInterceptor(ITenantContext tenantContext) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        Stamp(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        Stamp(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void Stamp(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        foreach (var entry in context.ChangeTracker.Entries<ITenantOwned>())
        {
            if (entry.State is EntityState.Unchanged or EntityState.Detached)
            {
                continue;
            }

            if (!tenantContext.IsResolved)
            {
                throw new InvalidOperationException(
                    $"Cannot save {entry.Metadata.ClrType.Name}: no tenant is resolved for this scope.");
            }

            var tenantProperty = entry.Property(nameof(ITenantOwned.TenantId));

            if (entry.State == EntityState.Added)
            {
                tenantProperty.CurrentValue = tenantContext.TenantId;
            }
            else if ((Guid)tenantProperty.OriginalValue! != tenantContext.TenantId
                || (Guid)tenantProperty.CurrentValue! != tenantContext.TenantId)
            {
                throw new InvalidOperationException(
                    $"Cannot change {entry.Metadata.ClrType.Name}: it belongs to another tenant.");
            }
        }
    }
}
