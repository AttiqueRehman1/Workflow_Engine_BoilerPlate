namespace Wfe.Contracts.V1.Management.Registration;

public sealed record CompanyCodeAvailabilityResponse
{
    public required string CompanyCode { get; init; }

    /// <summary>False when the code is taken, reserved or not valid.</summary>
    public required bool Available { get; init; }
}
