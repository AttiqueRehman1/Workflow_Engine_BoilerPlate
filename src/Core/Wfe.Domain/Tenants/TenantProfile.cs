namespace Wfe.Domain.Tenants;

/// <summary>Descriptive company details collected at registration (wizard steps 1 and 3).</summary>
/// <param name="Country">ISO 3166-1 alpha-2 code, for example <c>SA</c>.</param>
/// <param name="TimeZone">IANA time zone id, for example <c>Asia/Riyadh</c>.</param>
public sealed record TenantProfile(
    string Name,
    Industry Industry,
    CompanySize? Size,
    string Country,
    string TimeZone,
    WorkspaceLanguage DefaultLanguage,
    BrandColor BrandColor);
