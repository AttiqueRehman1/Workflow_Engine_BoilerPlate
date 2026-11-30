using Microsoft.EntityFrameworkCore;
using Wfe.Application.Common;
using Wfe.Domain.Common;
using Wfe.Infrastructure.Persistence;

namespace Wfe.ArchitectureTests;

/// <summary>Isolation depends on the filter (ADR-009), so every tenant-owned entity must carry it.</summary>
public sealed class TenantFilterTests
{
    /// <summary>Tenant-owned types in Domain and Infrastructure (the Identity user tables live there).</summary>
    private static readonly Type[] TenantOwnedTypes = new[] { typeof(ITenantOwned).Assembly, typeof(WfeDbContext).Assembly }
        .SelectMany(a => a.GetTypes())
        .Where(t => t is { IsClass: true, IsAbstract: false } && typeof(ITenantOwned).IsAssignableFrom(t))
        .ToArray();

    [Fact]
    public void EveryTenantOwnedType_IsMappedWithTheTenantFilter()
    {
        using var context = CreateContext();

        var missing = TenantOwnedTypes
            .Where(t =>
            {
                var entityType = context.Model.FindEntityType(t);
                return entityType is null
                    || !entityType.GetDeclaredQueryFilters().Any(f => f.Key == TenantQueryFilter.Name);
            })
            .Select(t => t.Name)
            .ToList();

        TenantOwnedTypes.Length.ShouldBeGreaterThan(1);
        missing.ShouldBeEmpty("Every ITenantOwned entity needs the named tenant query filter");
    }

    [Fact]
    public void EveryMappedEntity_IsTenantOwnedOrAnApprovedGlobalTable()
    {
        // Tenants is the tenant itself. Any other global table needs an explicit decision.
        string[] globalTables = ["Tenant"];
        using var context = CreateContext();

        var unscoped = context.Model.GetEntityTypes()
            .Where(e => !typeof(ITenantOwned).IsAssignableFrom(e.ClrType) && !globalTables.Contains(e.ClrType.Name))
            .Select(e => e.ClrType.Name)
            .ToList();

        unscoped.ShouldBeEmpty();
    }

    [Fact]
    public void EveryMappedEntity_LivesInTheWfeSchema()
    {
        using var context = CreateContext();

        var outside = context.Model.GetEntityTypes()
            .Where(e => e.GetSchema() != WfeDbContext.Schema)
            .Select(e => e.Name)
            .ToList();

        outside.ShouldBeEmpty();
    }

    private static WfeDbContext CreateContext()
    {
        // No connection is opened: the model is built from configuration only.
        var options = new DbContextOptionsBuilder<WfeDbContext>()
            .UseNpgsql("Host=model-only;Database=none")
            .Options;
        return new WfeDbContext(options, new TenantContext());
    }
}
