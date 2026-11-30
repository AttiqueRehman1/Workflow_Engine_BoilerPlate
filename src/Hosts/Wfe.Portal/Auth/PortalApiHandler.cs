using System.Net;
using System.Net.Http.Headers;

namespace Wfe.Portal.Auth;

/// <summary>
/// Created per circuit for every generated client call. Adds the signed-in user's access token
/// (ADR-014) except on the anonymous sign-in, refresh, password-reset and registration calls,
/// and forwards the browser's address and User-Agent so the API records the real device. A 401
/// on an authenticated call means the session ended elsewhere, so the circuit forgets it.
/// </summary>
internal sealed class PortalApiHandler(IServiceProvider circuitServices) : DelegatingHandler
{
    private const string ForwardedForHeader = "X-Forwarded-For";

    private static readonly string[] AnonymousPaths =
    [
        "/api/v1/manage/auth/sign-in",
        "/api/v1/manage/auth/refresh",
        "/api/v1/manage/auth/password/",
        "/api/v1/manage/registration",
    ];

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        // Resolved on use: the session itself depends on a client that uses this handler.
        var session = circuitServices.GetRequiredService<UserSession>();

        if (session.ClientIpAddress is { } ip)
        {
            request.Headers.Remove(ForwardedForHeader);
            request.Headers.TryAddWithoutValidation(ForwardedForHeader, ip);
        }

        if (session.ClientUserAgent is { } userAgent)
        {
            request.Headers.UserAgent.Clear();
            request.Headers.TryAddWithoutValidation("User-Agent", userAgent);
        }

        var authenticated = false;
        if (!IsAnonymous(request.RequestUri) && await session.GetAccessTokenAsync(cancellationToken) is { } token)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            authenticated = true;
        }

        var response = await base.SendAsync(request, cancellationToken);
        if (authenticated && response.StatusCode == HttpStatusCode.Unauthorized)
        {
            await session.EndedAsync();
        }

        return response;
    }

    private static bool IsAnonymous(Uri? uri)
    {
        var path = uri?.IsAbsoluteUri == true ? uri.AbsolutePath : "/" + uri?.OriginalString.TrimStart('/');
        return AnonymousPaths.Any(p => path.StartsWith(p, StringComparison.OrdinalIgnoreCase));
    }
}
