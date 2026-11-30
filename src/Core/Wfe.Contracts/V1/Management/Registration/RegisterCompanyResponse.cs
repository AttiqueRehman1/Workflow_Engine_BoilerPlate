namespace Wfe.Contracts.V1.Management.Registration;

public sealed record RegisterCompanyResponse
{
    public required Guid CompanyId { get; init; }

    public required string CompanyCode { get; init; }

    public required CompanyStatus Status { get; init; }

    /// <summary>When the emailed link and code stop working.</summary>
    public required DateTimeOffset VerificationExpiresAt { get; init; }
}
