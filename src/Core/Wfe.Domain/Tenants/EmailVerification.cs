using Wfe.Domain.Common;

namespace Wfe.Domain.Tenants;

/// <summary>
/// One verification email: a link token and a 6-digit code for the same request, stored
/// only as hashes. Single use, expires, and is revoked after too many wrong codes or when a
/// newer one is issued.
/// </summary>
public sealed class EmailVerification : ITenantOwned
{
    public const int MaxFailedAttempts = 5;
    public const int MaxEmailLength = 256;

    private EmailVerification()
    {
        Email = string.Empty;
        TokenHash = string.Empty;
        CodeHash = string.Empty;
    }

    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public Guid PortalUserId { get; private set; }

    public string Email { get; private set; }

    public string TokenHash { get; private set; }

    public string CodeHash { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset ExpiresAt { get; private set; }

    public DateTimeOffset? ConsumedAt { get; private set; }

    public DateTimeOffset? RevokedAt { get; private set; }

    public int FailedAttempts { get; private set; }

    public static EmailVerification Issue(
        Guid id,
        Guid portalUserId,
        string email,
        string tokenHash,
        string codeHash,
        DateTimeOffset now,
        TimeSpan lifetime)
    {
        if (id == Guid.Empty || portalUserId == Guid.Empty)
        {
            throw new DomainException("verification.ids-required", "A verification needs an id and a user.");
        }

        if (string.IsNullOrWhiteSpace(tokenHash) || string.IsNullOrWhiteSpace(codeHash))
        {
            throw new DomainException("verification.hash-required", "A verification needs token and code hashes.");
        }

        if (lifetime <= TimeSpan.Zero)
        {
            throw new DomainException("verification.lifetime-invalid", "A verification must expire in the future.");
        }

        var utcNow = now.ToUniversalTime();
        return new EmailVerification
        {
            Id = id,
            PortalUserId = portalUserId,
            Email = email,
            TokenHash = tokenHash,
            CodeHash = codeHash,
            CreatedAt = utcNow,
            ExpiresAt = utcNow + lifetime,
        };
    }

    public bool IsUsable(DateTimeOffset now) =>
        ConsumedAt is null && RevokedAt is null && now < ExpiresAt;

    public void Consume(DateTimeOffset now)
    {
        if (!IsUsable(now))
        {
            throw new DomainException("verification.not-usable", "This verification is used, revoked or expired.");
        }

        ConsumedAt = now.ToUniversalTime();
    }

    /// <summary>Counts a wrong code. The verification is revoked once the limit is reached.</summary>
    public void RecordFailedAttempt(DateTimeOffset now)
    {
        if (!IsUsable(now))
        {
            return;
        }

        FailedAttempts++;
        if (FailedAttempts >= MaxFailedAttempts)
        {
            RevokedAt = now.ToUniversalTime();
        }
    }

    public void Revoke(DateTimeOffset now)
    {
        if (ConsumedAt is null && RevokedAt is null)
        {
            RevokedAt = now.ToUniversalTime();
        }
    }
}
