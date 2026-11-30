namespace Wfe.Contracts.V1.Management.Registration;

/// <summary>Company lifecycle. Clients must tolerate values added later.</summary>
public enum CompanyStatus
{
    Pending,
    Active,
    Suspended,
}
