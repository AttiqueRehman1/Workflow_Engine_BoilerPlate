namespace Wfe.Contracts.V1.Management.Registration;

/// <summary>Headcount band. Clients must tolerate values added later.</summary>
public enum CompanySize
{
    UpTo50,
    From51To200,
    From201To1000,
    Over1000,
}
