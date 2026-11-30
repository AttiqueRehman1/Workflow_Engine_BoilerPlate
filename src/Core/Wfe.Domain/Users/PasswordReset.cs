using Wfe.Domain.Common;

namespace Wfe.Domain.Users;

/// <summary>
/// One emailed password-reset link, stored only as a hash (ADR-017). Single use, short-lived,
/// and revoked when a newer link is requested.
/// </summary>
public sealed class PasswordReset : ITenantOwned
{
    private PasswordReset()
    {
        TokenHash = string.Empty;
    }

    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public Guid PortalUserId { get; private set; }

    public string TokenHash { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset ExpiresAt { get; private set; }

    public DateTimeOffset? ConsumedAt { get; private set; }

    public DateTimeOffset? RevokedAt { get; private set; }

    public static PasswordReset Issue(Guid id, Guid portalUserId, string tokenHash, DateTimeOffset now, TimeSpan lifetime)
    {
        if (id == Guid.Empty || portalUserId == Guid.Empty)
        {
            throw new DomainException("password-reset.ids-required", "A password reset needs an id and a user.");
        }

        if (string.IsNullOrWhiteSpace(tokenHash))
        {
            throw new DomainException("password-reset.hash-required", "A password reset needs a token hash.");
        }

        if (lifetime <= TimeSpan.Zero)
        {
            throw new DomainException("password-reset.lifetime-invalid", "A password reset must expire in the future.");
        }

        var utcNow = now.ToUniversalTime();
        return new PasswordReset
        {
            Id = id,
            PortalUserId = portalUserId,
            TokenHash = tokenHash,
            CreatedAt = utcNow,
            ExpiresAt = utcNow + lifetime,
        };
    }

    public bool IsUsable(DateTimeOffset now) => ConsumedAt is null && RevokedAt is null && now < ExpiresAt;

    public void Consume(DateTimeOffset now)
    {
        if (!IsUsable(now))
        {
            throw new DomainException("password-reset.not-usable", "This password reset is used, revoked or expired.");
        }

        ConsumedAt = now.ToUniversalTime();
    }

    public void Revoke(DateTimeOffset now)
    {
        if (ConsumedAt is null && RevokedAt is null)
        {
            RevokedAt = now.ToUniversalTime();
        }
    }
}
