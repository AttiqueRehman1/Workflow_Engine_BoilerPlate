namespace Wfe.Infrastructure.Persistence;

/// <summary>
/// The name of the global tenant query filter. Named filters (EF Core 10) let a later
/// soft-delete filter be disabled without ever disabling tenant isolation.
/// </summary>
public static class TenantQueryFilter
{
    public const string Name = "Tenant";
}
