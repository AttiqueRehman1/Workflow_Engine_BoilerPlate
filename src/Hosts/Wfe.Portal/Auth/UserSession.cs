using Wfe.Client.Manage;
using Wfe.UI.Components.Shared;

namespace Wfe.Portal.Auth;

/// <summary>
/// The signed-in user of one Blazor circuit (scoped). Keeps the access token in memory and the
/// refresh token in browser storage, refreshes shortly before the access token expires, and
/// tells the layout when the session ends. Holds UI state only: the API decides every permission.
/// </summary>
public sealed class UserSession(IAuthClient auth, ISessionStore store, TimeProvider time) : IDisposable
{
    /// <summary>Refresh when the access token has less than this left.</summary>
    public static readonly TimeSpan RefreshAhead = TimeSpan.FromSeconds(60);

    private readonly SemaphoreSlim _gate = new(1, 1);
    private SignInResponse? _tokens;
    private bool _persistent;
    private bool _restored;

    /// <summary>Raised when the user signs in, signs out or the session ends.</summary>
    public event EventHandler? Changed;

    public SignedInUser? User => _tokens?.User;

    public bool IsSignedIn => _tokens is not null;

    /// <summary>The browser's address and User-Agent, forwarded to the API for the sessions list.</summary>
    public string? ClientIpAddress { get; private set; }

    public string? ClientUserAgent { get; private set; }

    public void SetClient(string? ipAddress, string? userAgent)
    {
        ClientIpAddress = string.IsNullOrWhiteSpace(ipAddress) ? null : ipAddress;
        ClientUserAgent = string.IsNullOrWhiteSpace(userAgent) ? null : userAgent;
    }

    /// <summary>Signs in again from the refresh token kept in the browser, once per circuit.</summary>
    public async Task<bool> RestoreAsync(CancellationToken cancellationToken)
    {
        if (_restored)
        {
            return IsSignedIn;
        }

        await _gate.WaitAsync(cancellationToken);
        try
        {
            if (!_restored)
            {
                if (await store.LoadAsync() is { } stored)
                {
                    await RefreshCoreAsync(stored, cancellationToken);
                }

                _restored = true;
            }
        }
        finally
        {
            _gate.Release();
        }

        OnChanged();
        return IsSignedIn;
    }

    public async Task StartAsync(SignInResponse tokens, bool persistent)
    {
        ArgumentNullException.ThrowIfNull(tokens);

        _tokens = tokens;
        _persistent = persistent;
        _restored = true;
        await store.SaveAsync(new StoredSession(tokens.User.CompanyCode, tokens.RefreshToken, persistent));
        await store.SaveLastCompanyAsync(tokens.User.CompanyCode);
        OnChanged();
    }

    /// <summary>The access token, refreshed first when it is about to expire; null when signed out.</summary>
    public async Task<string?> GetAccessTokenAsync(CancellationToken cancellationToken)
    {
        if (_tokens is not { } current)
        {
            return null;
        }

        if (current.ExpiresAt - time.GetUtcNow() > RefreshAhead)
        {
            return current.AccessToken;
        }

        await _gate.WaitAsync(cancellationToken);
        try
        {
            if (_tokens is { } latest && latest.ExpiresAt - time.GetUtcNow() <= RefreshAhead)
            {
                await RefreshCoreAsync(new StoredSession(latest.User.CompanyCode, latest.RefreshToken, _persistent), cancellationToken);
            }
        }
        finally
        {
            _gate.Release();
        }

        if (_tokens is null)
        {
            OnChanged();
        }

        return _tokens?.AccessToken;
    }

    /// <summary>Ends the session on the server (best effort) and forgets it in the browser.</summary>
    public async Task SignOutAsync(CancellationToken cancellationToken)
    {
        if (_tokens is not null)
        {
            try
            {
                await auth.SignOutAsync(cancellationToken);
            }
            catch (Exception ex) when (ApiProblem.IsCallFailure(ex))
            {
                // The session expires on its own; the browser forgets it either way.
            }
        }

        await ForgetAsync();
    }

    /// <summary>The API rejected the access token (the session ended elsewhere).</summary>
    public async Task EndedAsync()
    {
        if (_tokens is null)
        {
            return;
        }

        await ForgetAsync();
    }

    public void Dispose() => _gate.Dispose();

    private async Task ForgetAsync()
    {
        _tokens = null;
        await store.ClearAsync();
        OnChanged();
    }

    /// <summary>
    /// Rotates the refresh token. When it was rejected, another tab of this browser may have
    /// rotated it a moment ago, so one more try uses the newer token from storage.
    /// </summary>
    private async Task RefreshCoreAsync(StoredSession stored, CancellationToken cancellationToken)
    {
        for (var attempt = 0; attempt < 2; attempt++)
        {
            try
            {
                var tokens = await auth.RefreshAsync(
                    new RefreshSessionRequest(companyCode: stored.CompanyCode, refreshToken: stored.RefreshToken),
                    cancellationToken);
                _tokens = tokens;
                _persistent = stored.Persistent;
                await store.SaveAsync(new StoredSession(tokens.User.CompanyCode, tokens.RefreshToken, stored.Persistent));
                return;
            }
            catch (WfeApiException ex) when (ex.StatusCode is 400 or 401)
            {
                var newer = await store.LoadAsync();
                if (attempt == 0 && newer is not null && !string.Equals(newer.RefreshToken, stored.RefreshToken, StringComparison.Ordinal))
                {
                    stored = newer;
                    continue;
                }

                _tokens = null;
                await store.ClearAsync();
                return;
            }
            catch (Exception ex) when (ApiProblem.IsCallFailure(ex))
            {
                // The API is unreachable: keep what we have and try again on the next call.
                return;
            }
        }
    }

    private void OnChanged() => Changed?.Invoke(this, EventArgs.Empty);
}
