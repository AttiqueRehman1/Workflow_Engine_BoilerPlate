namespace Wfe.Application.Abstractions;

/// <summary>Issues the short-lived access token for a signed-in portal user (ADR-014).</summary>
public interface IAccessTokenIssuer
{
    /// <param name="sessionId">Carried as the <c>sid</c> claim, so ending the session stops the token at once (ADR-018).</param>
    IssuedAccessToken Issue(PortalUserSummary user, Guid tenantId, Guid sessionId);
}
