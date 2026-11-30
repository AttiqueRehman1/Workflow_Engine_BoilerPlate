using Wfe.Contracts.V1.Management.Auth;

namespace Wfe.Application.Auth;

/// <summary>Sets a new password with an emailed reset link and ends every session of the user.</summary>
public sealed record ResetPasswordCommand(ResetPasswordRequest Request);
