namespace Wfe.Domain.Tenants;

/// <summary>New workspaces start in Sandbox (design decision D10). Appended only.</summary>
public enum TenantEnvironment
{
    Sandbox = 0,
    Live = 1,
}
