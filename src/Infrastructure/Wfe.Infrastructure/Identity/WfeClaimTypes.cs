namespace Wfe.Infrastructure.Identity;

/// <summary>Claim names in Wfe access tokens. Inbound claim mapping is off, so these are the raw JWT names.</summary>
public static class WfeClaimTypes
{
    public const string Subject = "sub";
    public const string Name = "name";
    public const string Email = "email";
    public const string TenantId = "tenant_id";
    public const string Role = "role";

    /// <summary>The portal session. A token that carries one works only while that session is active (ADR-018).</summary>
    public const string SessionId = "sid";
}
