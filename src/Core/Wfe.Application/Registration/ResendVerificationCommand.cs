using Wfe.Contracts.V1.Management.Registration;

namespace Wfe.Application.Registration;

/// <summary>Email a new verification link and code to the admin of a Pending company.</summary>
public sealed record ResendVerificationCommand(ResendVerificationRequest Request);
