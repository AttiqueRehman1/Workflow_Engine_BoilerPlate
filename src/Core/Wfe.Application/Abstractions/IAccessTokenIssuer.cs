namespace Wfe.Application.Abstractions;

/// <summary>Issues the short-lived access token for a signed-in portal user (ADR-014).</summary>
public interface IAccessTokenIssuer
{
    IssuedAccessToken Issue(PortalUserSummary user, Guid tenantId);
}
