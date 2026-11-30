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

    Task ConfirmEmailAsync(Guid userId, CancellationToken cancellationToken);

    /// <summary>The user when the password is right; otherwise null. Takes similar time either way.</summary>
    Task<PortalUserSummary?> CheckPasswordAsync(string email, string password, CancellationToken cancellationToken);
}
