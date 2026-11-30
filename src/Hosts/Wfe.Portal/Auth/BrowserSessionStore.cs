using System.Security.Cryptography;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.JSInterop;

namespace Wfe.Portal.Auth;

/// <summary>
/// <see cref="ISessionStore"/> over protected local and session storage. Values are encrypted with
/// ASP.NET Core Data Protection, so script on the page cannot read the refresh token. Storage is
/// reachable only from an interactive circuit; before that every read returns nothing.
/// </summary>
internal sealed class BrowserSessionStore(ProtectedLocalStorage local, ProtectedSessionStorage tab) : ISessionStore
{
    private const string SessionKey = "wfe.session";
    private const string CompanyKey = "wfe.company";

    public async Task<StoredSession?> LoadAsync()
    {
        try
        {
            var persistent = await local.GetAsync<StoredSession>(SessionKey);
            if (persistent is { Success: true, Value: { } kept })
            {
                return kept;
            }

            var forTab = await tab.GetAsync<StoredSession>(SessionKey);
            return forTab is { Success: true, Value: { } current } ? current : null;
        }
        catch (CryptographicException)
        {
            // Encrypted with a key ring this server no longer has: start over.
            await ClearAsync();
            return null;
        }
        catch (Exception ex) when (IsUnavailable(ex))
        {
            return null;
        }
    }

    public async Task SaveAsync(StoredSession session)
    {
        ArgumentNullException.ThrowIfNull(session);

        try
        {
            if (session.Persistent)
            {
                await local.SetAsync(SessionKey, session);
                await tab.DeleteAsync(SessionKey);
            }
            else
            {
                await tab.SetAsync(SessionKey, session);
                await local.DeleteAsync(SessionKey);
            }
        }
        catch (Exception ex) when (IsUnavailable(ex))
        {
            // The circuit is gone; the next visit signs in again.
        }
    }

    public async Task ClearAsync()
    {
        try
        {
            await local.DeleteAsync(SessionKey);
            await tab.DeleteAsync(SessionKey);
        }
        catch (Exception ex) when (IsUnavailable(ex))
        {
            // Nothing to clear without a browser.
        }
    }

    public async Task<string?> LoadLastCompanyAsync()
    {
        try
        {
            var result = await local.GetAsync<string>(CompanyKey);
            return result.Success ? result.Value : null;
        }
        catch (Exception ex) when (ex is CryptographicException || IsUnavailable(ex))
        {
            return null;
        }
    }

    public async Task SaveLastCompanyAsync(string companyCode)
    {
        try
        {
            await local.SetAsync(CompanyKey, companyCode);
        }
        catch (Exception ex) when (IsUnavailable(ex))
        {
            // Prefill is a convenience only.
        }
    }

    /// <summary>No browser to talk to: prerendering, a closed circuit, or storage blocked by the browser.</summary>
    private static bool IsUnavailable(Exception exception) =>
        exception is InvalidOperationException or JSDisconnectedException or JSException or TaskCanceledException;
}
