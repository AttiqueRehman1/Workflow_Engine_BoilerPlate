namespace Wfe.Domain.Users;

/// <summary>Why a portal session ended before it expired. Appended only.</summary>
public enum SessionEndReason
{
    /// <summary>The user signed out of this session.</summary>
    SignedOut = 0,

    /// <summary>The user ended the session from the sessions list.</summary>
    EndedByUser = 1,

    /// <summary>The password was reset, which ends every session of the user.</summary>
    PasswordReset = 2,

    /// <summary>An old refresh token was presented again, so the token may be stolen.</summary>
    TokenReuse = 3,
}
