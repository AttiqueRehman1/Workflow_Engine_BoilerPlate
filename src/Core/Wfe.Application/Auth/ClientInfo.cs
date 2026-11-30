namespace Wfe.Application.Auth;

/// <summary>The device a session is started from, shown in the sessions list. Informational only.</summary>
public sealed record ClientInfo(string? UserAgent, string? IpAddress)
{
    public static ClientInfo Unknown { get; } = new(null, null);
}
