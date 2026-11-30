namespace Wfe.Portal.Auth;

/// <summary>What the browser keeps between visits: the company and the current refresh token, encrypted by Data Protection.</summary>
public sealed record StoredSession(string CompanyCode, string RefreshToken, bool Persistent);
