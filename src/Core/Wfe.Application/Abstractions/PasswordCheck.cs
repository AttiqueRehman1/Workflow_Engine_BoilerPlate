namespace Wfe.Application.Abstractions;

/// <summary>The outcome of a password check. <see cref="User"/> is set only when it succeeded.</summary>
public sealed record PasswordCheck(PasswordCheckStatus Status, PortalUserSummary? User)
{
    public static PasswordCheck Failed { get; } = new(PasswordCheckStatus.Failed, null);

    public static PasswordCheck LockedOut { get; } = new(PasswordCheckStatus.LockedOut, null);

    public bool Succeeded => Status == PasswordCheckStatus.Succeeded && User is not null;

    public static PasswordCheck Success(PortalUserSummary user)
    {
        ArgumentNullException.ThrowIfNull(user);
        return new PasswordCheck(PasswordCheckStatus.Succeeded, user);
    }
}
