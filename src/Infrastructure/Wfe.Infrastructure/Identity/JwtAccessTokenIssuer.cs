using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Wfe.Application.Abstractions;

namespace Wfe.Infrastructure.Identity;

/// <summary>
/// Signs short-lived HMAC-SHA256 access tokens with <c>sub</c>, <c>name</c>, <c>email</c>,
/// <c>tenant_id</c>, <c>role</c> and <c>sid</c> (the portal session, checked on every request).
/// </summary>
internal sealed class JwtAccessTokenIssuer(IOptions<AuthOptions> options, IClock clock) : IAccessTokenIssuer
{
    public IssuedAccessToken Issue(PortalUserSummary user, Guid tenantId, Guid sessionId)
    {
        ArgumentNullException.ThrowIfNull(user);

        var auth = options.Value;
        var now = clock.UtcNow;
        var expiresAt = now.AddMinutes(auth.AccessTokenMinutes);

        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = auth.Issuer,
            Audience = auth.Audience,
            IssuedAt = now.UtcDateTime,
            NotBefore = now.UtcDateTime,
            Expires = expiresAt.UtcDateTime,
            Subject = new ClaimsIdentity(
            [
                new Claim(WfeClaimTypes.Subject, user.Id.ToString()),
                new Claim(WfeClaimTypes.Name, user.FullName),
                new Claim(WfeClaimTypes.Email, user.Email),
                new Claim(WfeClaimTypes.TenantId, tenantId.ToString()),
                new Claim(WfeClaimTypes.Role, user.Role.ToString()),
                new Claim(WfeClaimTypes.SessionId, sessionId.ToString()),
            ]),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(auth.SigningKey)),
                SecurityAlgorithms.HmacSha256),
        });

        return new IssuedAccessToken(token, expiresAt);
    }
}
