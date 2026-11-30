using Wfe.Domain.Users;

namespace Wfe.Application.Abstractions;

/// <summary>Password resets of the current tenant (tenant-filtered). Results are tracked.</summary>
public interface IPasswordResetRepository
{
    void Add(PasswordReset reset);

    /// <summary>The reset with this token hash, if it is not used, revoked or expired.</summary>
    Task<PasswordReset?> FindUsableByTokenHashAsync(string tokenHash, DateTimeOffset now, CancellationToken cancellationToken);

    /// <summary>The user's resets that are not used, revoked or expired.</summary>
    Task<IReadOnlyList<PasswordReset>> ListUsableForUserAsync(Guid portalUserId, DateTimeOffset now, CancellationToken cancellationToken);

    /// <summary>When the newest reset for the user was issued, if any.</summary>
    Task<DateTimeOffset?> LastIssuedAtAsync(Guid portalUserId, CancellationToken cancellationToken);
}
