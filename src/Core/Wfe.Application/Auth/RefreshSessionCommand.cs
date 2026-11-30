using Wfe.Contracts.V1.Management.Auth;

namespace Wfe.Application.Auth;

/// <summary>Rotates the refresh token of an active session and issues a new access token.</summary>
public sealed record RefreshSessionCommand(RefreshSessionRequest Request);
