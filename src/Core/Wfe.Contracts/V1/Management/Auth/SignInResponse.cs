namespace Wfe.Contracts.V1.Management.Auth;

public sealed record SignInResponse
{
    /// <summary>Send as <c>Authorization: Bearer &lt;token&gt;</c>.</summary>
    public required string AccessToken { get; init; }

    public required string TokenType { get; init; }

    public required DateTimeOffset ExpiresAt { get; init; }
}
