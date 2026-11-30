namespace Wfe.Application.Auth;

/// <summary>Ends one of the caller's own sessions, for example a forgotten browser.</summary>
public sealed record EndSessionCommand(Guid SessionId);
