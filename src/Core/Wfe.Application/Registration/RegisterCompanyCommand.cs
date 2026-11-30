using Wfe.Contracts.V1.Management.Registration;

namespace Wfe.Application.Registration;

/// <summary>Register a company and its Company Admin, then email a verification link and code.</summary>
public sealed record RegisterCompanyCommand(RegisterCompanyRequest Request);
