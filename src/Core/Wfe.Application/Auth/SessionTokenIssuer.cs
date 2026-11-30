using Wfe.Application.Abstractions;
using Wfe.Contracts.V1.Management.Auth;
using Wfe.Domain.Tenants;
using Wfe.Domain.Users;

namespace Wfe.Application.Auth;

/// <summary>
/// Creates refresh tokens (returned once, stored only as a hash) and the token response shared by
/// sign-in and refresh. It never commits.
/// </summary>
public sealed class SessionTokenIssuer(ISecretGenerator secrets, ISecretHasher hasher, IAccessTokenIssuer accessTokens)
{
    public const string TokenType = "Bearer";

    public NewRefreshToken CreateRefreshToken()
    {
        var token = secrets.NewToken();
        return new NewRefreshToken(token, HashRefreshToken(token));
    }

    public string HashRefreshToken(string token) => hasher.Hash(token, AuthRules.RefreshTokenPurpose);

    public SignInResponse Respond(Tenant tenant, PortalUserSummary user, PortalSession session, string refreshToken)
    {
        ArgumentNullException.ThrowIfNull(tenant);
        ArgumentNullException.ThrowIfNull(user);
        ArgumentNullException.ThrowIfNull(session);

        var access = accessTokens.Issue(user, tenant.Id, session.Id);
        return new SignInResponse
        {
            AccessToken = access.Token,
            TokenType = TokenType,
            ExpiresAt = access.ExpiresAt,
            RefreshToken = refreshToken,
            RefreshTokenExpiresAt = session.ExpiresAt,
            SessionId = session.Id,
            User = user.ToSignedInUser(tenant),
        };
    }
}
