namespace Wfe.Application.Abstractions;

public enum PasswordCheckStatus
{
    /// <summary>Unknown email or wrong password.</summary>
    Failed = 0,

    Succeeded = 1,

    /// <summary>Too many failed attempts; the account is locked for a while.</summary>
    LockedOut = 2,
}
