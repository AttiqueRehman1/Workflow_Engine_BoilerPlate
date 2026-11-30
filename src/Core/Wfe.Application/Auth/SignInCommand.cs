using Wfe.Contracts.V1.Management.Auth;

namespace Wfe.Application.Auth;

/// <summary>Email and password sign-in. Starts a session with a rotating refresh token.</summary>
public sealed record SignInCommand(SignInRequest Request, ClientInfo Client);
