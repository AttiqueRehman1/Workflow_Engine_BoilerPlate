using Wfe.Domain.Common;

namespace Wfe.Domain.Users;

/// <summary>
/// One signed-in device of a portal user (ADR-014, ADR-018). It holds the hash of the current
/// rotating refresh token and of the one before it, so a replayed old token can be detected.
/// A session ends when it is revoked, when it is idle longer than its lifetime, or when it
/// reaches its absolute age limit.
/// </summary>
public sealed class PortalSession : ITenantOwned
{
    public const int MaxUserAgentLength = 256;
    public const int MaxIpAddressLength = 64;

    private PortalSession()
    {
        RefreshTokenHash = string.Empty;
    }

    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public Guid PortalUserId { get; private set; }

    public string RefreshTokenHash { get; private set; }

    /// <summary>The hash of the token this session rotated away from last.</summary>
    public string? PreviousRefreshTokenHash { get; private set; }

    /// <summary>True for "keep me signed in": the longer idle lifetime applies.</summary>
    public bool IsPersistent { get; private set; }

    public string? UserAgent { get; private set; }

    public string? IpAddress { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    /// <summary>When the refresh token was last rotated; null until the first refresh.</summary>
    public DateTimeOffset? LastRefreshedAt { get; private set; }

    /// <summary>Idle expiry. Each refresh moves it forward, never past <see cref="AbsoluteExpiresAt"/>.</summary>
    public DateTimeOffset ExpiresAt { get; private set; }

    public DateTimeOffset AbsoluteExpiresAt { get; private set; }

    public DateTimeOffset? EndedAt { get; private set; }

    public SessionEndReason? EndReason { get; private set; }

    public DateTimeOffset LastActiveAt => LastRefreshedAt ?? CreatedAt;

    public static PortalSession Start(
        Guid id,
        Guid portalUserId,
        string refreshTokenHash,
        bool isPersistent,
        string? userAgent,
        string? ipAddress,
        DateTimeOffset now,
        TimeSpan lifetime,
        TimeSpan maxAge)
    {
        if (id == Guid.Empty || portalUserId == Guid.Empty)
        {
            throw new DomainException("session.ids-required", "A session needs an id and a user.");
        }

        if (string.IsNullOrWhiteSpace(refreshTokenHash))
        {
            throw new DomainException("session.hash-required", "A session needs a refresh token hash.");
        }

        if (lifetime <= TimeSpan.Zero || maxAge < lifetime)
        {
            throw new DomainException("session.lifetime-invalid", "A session must expire in the future, within its maximum age.");
        }

        var utcNow = now.ToUniversalTime();
        return new PortalSession
        {
            Id = id,
            PortalUserId = portalUserId,
            RefreshTokenHash = refreshTokenHash,
            IsPersistent = isPersistent,
            UserAgent = Truncate(userAgent, MaxUserAgentLength),
            IpAddress = Truncate(ipAddress, MaxIpAddressLength),
            CreatedAt = utcNow,
            ExpiresAt = utcNow + lifetime,
            AbsoluteExpiresAt = utcNow + maxAge,
        };
    }

    public bool IsActive(DateTimeOffset now) => EndedAt is null && now < ExpiresAt && now < AbsoluteExpiresAt;

    /// <summary>True when the token was rotated less than <paramref name="grace"/> ago (two tabs refreshing at once).</summary>
    public bool RotatedWithin(TimeSpan grace, DateTimeOffset now) =>
        LastRefreshedAt is { } last && now - last < grace;

    /// <summary>Replaces the refresh token and extends the idle expiry.</summary>
    public void Rotate(string newRefreshTokenHash, DateTimeOffset now, TimeSpan lifetime)
    {
        if (!IsActive(now))
        {
            throw new DomainException("session.not-active", "An ended or expired session cannot be refreshed.");
        }

        if (string.IsNullOrWhiteSpace(newRefreshTokenHash) || newRefreshTokenHash == RefreshTokenHash)
        {
            throw new DomainException("session.hash-required", "A refresh needs a new refresh token hash.");
        }

        var utcNow = now.ToUniversalTime();
        PreviousRefreshTokenHash = RefreshTokenHash;
        RefreshTokenHash = newRefreshTokenHash;
        LastRefreshedAt = utcNow;
        var idle = utcNow + lifetime;
        ExpiresAt = idle < AbsoluteExpiresAt ? idle : AbsoluteExpiresAt;
    }

    /// <summary>Ends the session. Ending an ended session changes nothing.</summary>
    public void End(SessionEndReason reason, DateTimeOffset now)
    {
        if (EndedAt is not null)
        {
            return;
        }

        EndedAt = now.ToUniversalTime();
        EndReason = reason;
    }

    private static string? Truncate(string? value, int maxLength)
    {
        var trimmed = value?.Trim();
        if (string.IsNullOrEmpty(trimmed))
        {
            return null;
        }

        return trimmed.Length <= maxLength ? trimmed : trimmed[..maxLength];
    }
}
