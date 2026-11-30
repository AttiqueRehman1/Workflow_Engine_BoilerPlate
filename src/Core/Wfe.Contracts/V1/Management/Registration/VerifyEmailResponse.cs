namespace Wfe.Contracts.V1.Management.Registration;

public sealed record VerifyEmailResponse
{
    public required string CompanyCode { get; init; }

    public required CompanyStatus Status { get; init; }
}
