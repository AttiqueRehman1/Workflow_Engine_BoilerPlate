using Wfe.Contracts.V1.Management.Registration;

namespace Wfe.Application.Registration;

/// <summary>Activate a Pending company with the emailed link token or 6-digit code.</summary>
public sealed record VerifyEmailCommand(VerifyEmailRequest Request);
