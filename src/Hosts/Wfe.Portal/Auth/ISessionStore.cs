namespace Wfe.Portal.Auth;

/// <summary>
/// Browser storage for the refresh token (ADR-018). No cookies are used, so sign-in also works
/// inside a cross-site iframe where third-party cookies are blocked. A seam for bUnit tests.
/// </summary>
public interface ISessionStore
{
    Task<StoredSession?> LoadAsync();

    /// <summary>Persistent sessions survive closing the browser (local storage); others last for the tab (session storage).</summary>
    Task SaveAsync(StoredSession session);

    Task ClearAsync();

    /// <summary>The company code used last, to prefill the sign-in form. Not a secret.</summary>
    Task<string?> LoadLastCompanyAsync();

    Task SaveLastCompanyAsync(string companyCode);
}
