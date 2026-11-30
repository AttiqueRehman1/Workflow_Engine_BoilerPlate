namespace Wfe.Domain.Tenants;

/// <summary>Headcount band, optional at registration. Appended only.</summary>
public enum CompanySize
{
    UpTo50 = 0,
    From51To200 = 1,
    From201To1000 = 2,
    Over1000 = 3,
}
