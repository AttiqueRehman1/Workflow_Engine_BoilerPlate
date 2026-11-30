namespace Wfe.Api.Auth;

/// <summary>Authorization policy names. Every endpoint names one explicitly, or is in <see cref="AnonymousEndpoints"/>.</summary>
public static class Policies
{
    /// <summary>Any signed-in user of a company (a token with <c>tenant_id</c>).</summary>
    public const string CompanyMember = "manage.company.member";

    /// <summary>
    /// A signed-in company user. Feature 4 (portal roles) narrows audit access to the
    /// Company Admin role; until then any user of the tenant may read its audit log.
    /// </summary>
    public const string ViewAuditLog = "manage.audit.view";
}
