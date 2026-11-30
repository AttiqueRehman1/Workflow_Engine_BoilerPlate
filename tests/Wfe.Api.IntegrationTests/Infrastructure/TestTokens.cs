using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Wfe.Api.IntegrationTests.Infrastructure;

/// <summary>
/// Access tokens shaped like the ones ASP.NET Core Identity will issue in feature 3:
/// <c>sub</c>, <c>name</c> and <c>tenant_id</c>, signed with the test key.
/// </summary>
internal static class TestTokens
{
    public static string Create(Guid? tenantId, string userId, string? signingKey = null)
    {
        var claims = new List<Claim> { new("sub", userId), new("name", $"Test {userId}") };
        if (tenantId is not null)
        {
            claims.Add(new Claim("tenant_id", tenantId.Value.ToString()));
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey ?? ApiFactory.SigningKey));
        return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = ApiFactory.Issuer,
            Audience = ApiFactory.Audience,
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(10),
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256),
        });
    }
}
