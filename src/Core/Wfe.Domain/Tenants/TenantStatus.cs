namespace Wfe.Domain.Tenants;

/// <summary>Lifecycle of a company. Values are appended only, never renumbered.</summary>
public enum TenantStatus
{
    /// <summary>Registered; the admin has not verified the email yet. Nobody can sign in.</summary>
    Pending = 0,

    Active = 1,

    Suspended = 2,
}
