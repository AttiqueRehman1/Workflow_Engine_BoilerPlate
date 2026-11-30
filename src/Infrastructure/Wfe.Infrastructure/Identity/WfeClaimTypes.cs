namespace Wfe.Infrastructure.Identity;

/// <summary>Claim names in Wfe access tokens. Inbound claim mapping is off, so these are the raw JWT names.</summary>
public static class WfeClaimTypes
{
    public const string Subject = "sub";
    public const string Name = "name";
    public const string Email = "email";
    public const string TenantId = "tenant_id";
    public const string Role = "role";
}
