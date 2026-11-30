namespace Wfe.Infrastructure.Persistence;

/// <summary>
/// Returns the connection string for the current tenant. The default returns the shared
/// database; a dedicated-database implementation can replace it later (ADR-009).
/// </summary>
public interface ITenantConnectionResolver
{
    string GetConnectionString();
}
