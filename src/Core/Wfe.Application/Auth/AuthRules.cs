namespace Wfe.Application.Auth;

/// <summary>Sign-in, session and password-reset limits (feature 3, ADR-018).</summary>
public static class AuthRules
{
    /// <summary>Wrong passwords in a row before the account locks.</summary>
    public const int MaxFailedSignInAttempts = 5;

    public const int MaxTokenLength = 256;

    public const string RefreshTokenPurpose = "refresh-token";

    public const string PasswordResetTokenPurpose = "password-reset-token";

    public static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);

    /// <summary>Idle lifetime with "keep me signed in".</summary>
    public static readonly TimeSpan PersistentSessionLifetime = TimeSpan.FromDays(30);

    /// <summary>Idle lifetime without "keep me signed in".</summary>
    public static readonly TimeSpan BrowserSessionLifetime = TimeSpan.FromHours(12);

    /// <summary>No session lives longer than this, however often it is refreshed.</summary>
    public static readonly TimeSpan MaxSessionAge = TimeSpan.FromDays(90);

    /// <summary>
    /// An old refresh token presented this soon after a rotation is another tab of the same
    /// browser that lost the race, not a stolen token, so the session is kept.
    /// </summary>
    public static readonly TimeSpan RefreshReuseGrace = TimeSpan.FromSeconds(30);

    public static readonly TimeSpan PasswordResetLifetime = TimeSpan.FromMinutes(30);

    public static readonly TimeSpan PasswordResetCooldown = TimeSpan.FromSeconds(60);

    public static TimeSpan SessionLifetime(bool persistent) =>
        persistent ? PersistentSessionLifetime : BrowserSessionLifetime;
}
