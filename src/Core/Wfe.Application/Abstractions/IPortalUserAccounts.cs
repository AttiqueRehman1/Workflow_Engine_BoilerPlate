using Wfe.Application.Common;

namespace Wfe.Application.Abstractions;

/// <summary>
/// Portal user accounts of the current tenant (ASP.NET Core Identity in Infrastructure, ADR-014).
/// Changes join the current unit of work; nothing is saved until <see cref="IUnitOfWork.CommitAsync"/>.
/// </summary>
public interface IPortalUserAccounts
{
    /// <summary>Adds the user. Fails with a validation error when the password breaks the policy.</summary>
    Task<Result<Guid>> CreateAsync(NewPortalUser user, string password, CancellationToken cancellationToken);

    Task<PortalUserSummary?> FindByEmailAsync(string email, CancellationToken cancellationToken);

    Task<PortalUserSummary?> FindByIdAsync(Guid userId, CancellationToken cancellationToken);

    Task ConfirmEmailAsync(Guid userId, CancellationToken cancellationToken);

    /// <summary>
    /// Checks the password and applies lockout: a wrong password counts a failed attempt, the
    /// right one clears the count, and a locked-out account fails even with the right password.
    /// Takes similar time whether or not the email exists. The caller commits the attempt count.
    /// </summary>
    Task<PasswordCheck> CheckPasswordAsync(string email, string password, CancellationToken cancellationToken);

    /// <summary>
    /// Sets a new password, clears the lockout and changes the security stamp. Fails with a
    /// validation error on <c>newPassword</c> when the password breaks the policy.
    /// </summary>
    Task<Result<bool>> SetPasswordAsync(Guid userId, string newPassword, CancellationToken cancellationToken);
}
