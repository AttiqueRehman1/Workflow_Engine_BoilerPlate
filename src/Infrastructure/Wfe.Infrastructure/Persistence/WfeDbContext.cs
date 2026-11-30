using System.Linq.Expressions;
using System.Reflection;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Wfe.Application.Abstractions;
using Wfe.Domain.Auditing;
using Wfe.Domain.Common;
using Wfe.Infrastructure.Identity;

namespace Wfe.Infrastructure.Persistence;

/// <summary>
/// The engine's single DbContext, including the ASP.NET Core Identity user tables (ADR-014).
/// Every <see cref="ITenantOwned"/> entity gets the global tenant filter automatically, so a
/// new entity cannot be added without it.
/// </summary>
public sealed class WfeDbContext(DbContextOptions<WfeDbContext> options, ITenantContext tenantContext)
    : IdentityUserContext<PortalUser, Guid, PortalUserClaim, PortalUserLogin, PortalUserToken>(options), IUnitOfWork
{
    public const string Schema = "wfe";

    public const string MigrationsHistoryTable = "__EFMigrationsHistory";

    private static readonly MethodInfo ApplyTenantFilterMethod = typeof(WfeDbContext)
        .GetMethod(nameof(ApplyTenantFilter), BindingFlags.NonPublic | BindingFlags.Instance)!;

    /// <summary>Read by the query filter on every query, so it always reflects the current scope.</summary>
    internal Guid CurrentTenantId => tenantContext.TenantId;

    internal DbSet<AuditLogEntry> AuditLogs => Set<AuditLogEntry>();

    public async Task CommitAsync(CancellationToken cancellationToken) =>
        await SaveChangesAsync(cancellationToken);

    public async Task<string?> TryCommitAsync(CancellationToken cancellationToken)
    {
        try
        {
            await SaveChangesAsync(cancellationToken);
            return null;
        }
        catch (DbUpdateException ex) when (PostgresUniqueViolationTranslator.Translate(ex) is { } key)
        {
            return key;
        }
    }

    public async Task<bool> CommitIfUnchangedAsync(CancellationToken cancellationToken)
    {
        try
        {
            await SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            // SaveChanges runs in one transaction, so nothing was saved.
            return false;
        }
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.HasDefaultSchema(Schema);
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(WfeDbContext).Assembly);

        foreach (var entityType in builder.Model.GetEntityTypes())
        {
            if (typeof(ITenantOwned).IsAssignableFrom(entityType.ClrType) && entityType.BaseType is null)
            {
                ApplyTenantFilterMethod.MakeGenericMethod(entityType.ClrType).Invoke(this, [builder]);
            }
        }
    }

    private void ApplyTenantFilter<TEntity>(ModelBuilder builder)
        where TEntity : class, ITenantOwned
    {
        Expression<Func<TEntity, bool>> filter = e => e.TenantId == CurrentTenantId;
        builder.Entity<TEntity>().HasQueryFilter(TenantQueryFilter.Name, filter);
    }
}
