namespace Wfe.Contracts.V1.Management.Auth;

/// <summary>One active session of the signed-in user.</summary>
public sealed record SessionResponse
{
    public required Guid Id { get; init; }

    /// <summary>True for the session that made this request.</summary>
    public required bool IsCurrent { get; init; }

    /// <summary>True when signed in with "keep me signed in".</summary>
    public required bool IsPersistent { get; init; }

    /// <summary>The browser's User-Agent at sign-in, when known.</summary>
    public string? UserAgent { get; init; }

    public string? IpAddress { get; init; }

    public required DateTimeOffset CreatedAt { get; init; }

    public required DateTimeOffset LastActiveAt { get; init; }

    public required DateTimeOffset ExpiresAt { get; init; }
}
