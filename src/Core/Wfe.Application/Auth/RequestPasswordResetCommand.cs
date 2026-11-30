using Wfe.Contracts.V1.Management.Auth;

namespace Wfe.Application.Auth;

/// <summary>Emails a one-time password-reset link to a user of an Active company.</summary>
public sealed record RequestPasswordResetCommand(ForgotPasswordRequest Request);
