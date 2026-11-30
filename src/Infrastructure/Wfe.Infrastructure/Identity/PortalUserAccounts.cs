using Microsoft.AspNetCore.Identity;
using Wfe.Application.Abstractions;
using Wfe.Application.Common;
using Wfe.Contracts.Common;

namespace Wfe.Infrastructure.Identity;

/// <summary>
/// <see cref="IPortalUserAccounts"/> over ASP.NET Core Identity. Lookups are tenant-filtered,
/// so a user is only found within the current company.
/// </summary>
internal sealed class PortalUserAccounts(
    UserManager<PortalUser> userManager,
    IPasswordHasher<PortalUser> passwordHasher,
    IIdGenerator ids,
    IClock clock) : IPortalUserAccounts
{
    // Compared against when the email is unknown, so both paths cost one hash verification.
    private static readonly Lazy<string> DummyHash =
        new(() => new PasswordHasher<PortalUser>().HashPassword(new PortalUser(), "dummy-password-for-timing"));

    public async Task<Result<Guid>> CreateAsync(NewPortalUser user, string password, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(user);

        var entity = new PortalUser
        {
            Id = ids.NewId(),
            UserName = user.Email,
            Email = user.Email,
            FullName = user.FullName,
            JobTitle = user.JobTitle,
            PhoneNumber = user.Mobile,
            Role = user.Role,
            PreferredLanguage = user.PreferredLanguage,
            CreatedAt = clock.UtcNow,
        };

        var result = await userManager.CreateAsync(entity, password);
        if (result.Succeeded)
        {
            return entity.Id;
        }

        if (result.Errors.Any(e => e.Code is nameof(IdentityErrorDescriber.DuplicateEmail) or nameof(IdentityErrorDescriber.DuplicateUserName)))
        {
            return Errors.Registration.EmailTaken;
        }

        return new Error(ProblemCodes.ValidationFailed, "Some fields need your attention.", ErrorType.Validation)
        {
            Fields = new Dictionary<string, string[]>
            {
                [result.Errors.All(e => e.Code.StartsWith("Password", StringComparison.Ordinal)) ? "password" : "adminEmail"] =
                    result.Errors.Select(e => e.Description).ToArray(),
            },
        };
    }

    public async Task<PortalUserSummary?> FindByEmailAsync(string email, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(email);
        return user is null ? null : ToSummary(user);
    }

    public async Task ConfirmEmailAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(userId.ToString())
            ?? throw new InvalidOperationException("The verified user does not exist in this company.");

        // Tracked entity: saved by the use case's commit.
        user.EmailConfirmed = true;
    }

    public async Task<PortalUserSummary?> CheckPasswordAsync(string email, string password, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            passwordHasher.VerifyHashedPassword(new PortalUser(), DummyHash.Value, password);
            return null;
        }

        return await userManager.CheckPasswordAsync(user, password) ? ToSummary(user) : null;
    }

    private static PortalUserSummary ToSummary(PortalUser user) =>
        new(user.Id, user.Email ?? string.Empty, user.FullName, user.Role, user.EmailConfirmed);
}
