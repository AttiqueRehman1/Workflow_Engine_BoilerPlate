using Wfe.Domain.Tenants;

namespace Wfe.Application.Abstractions;

/// <summary>Email verifications of the current tenant (tenant-filtered).</summary>
public interface IEmailVerificationRepository
{
    void Add(EmailVerification verification);

    /// <summary>Verifications that are not used, revoked or expired, newest first. Tracked.</summary>
    Task<IReadOnlyList<EmailVerification>> ListUsableAsync(DateTimeOffset now, CancellationToken cancellationToken);

    /// <summary>When the newest verification for <paramref name="portalUserId"/> was issued, if any.</summary>
    Task<DateTimeOffset?> LastIssuedAtAsync(Guid portalUserId, CancellationToken cancellationToken);
}
