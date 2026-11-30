using Wfe.Contracts.V1.Management.Auth;

namespace Wfe.Application.Auth;

/// <summary>Email and password sign-in. Feature 3 adds refresh tokens, lockout and sessions.</summary>
public sealed record SignInCommand(SignInRequest Request);
