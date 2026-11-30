namespace Wfe.Contracts.V1.Management.Auth;

/// <summary>
/// The tokens of a session, returned by sign-in and by every refresh. Both tokens travel in
/// headers and bodies only, never in cookies, so they work inside cross-site iframes (ADR-014).
/// </summary>
public sealed record SignInResponse
{
    /// <summary>Send as <c>Authorization: Bearer &lt;token&gt;</c>.</summary>
    public required string AccessToken { get; init; }

    public required string TokenType { get; init; }

    /// <summary>When the access token expires. Refresh shortly before.</summary>
    public required DateTimeOffset ExpiresAt { get; init; }

    /// <summary>Single use: each refresh returns a new one and the old one stops working.</summary>
    public required string RefreshToken { get; init; }

    /// <summary>When the session ends unless it is refreshed before.</summary>
    public required DateTimeOffset RefreshTokenExpiresAt { get; init; }

    public required Guid SessionId { get; init; }

    public required SignedInUser User { get; init; }
}
