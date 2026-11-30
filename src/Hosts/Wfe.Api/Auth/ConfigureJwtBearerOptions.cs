using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Wfe.Contracts.Common;
using Wfe.Infrastructure.Identity;

namespace Wfe.Api.Auth;

/// <summary>Binds JWT validation to <see cref="AuthOptions"/> and returns ProblemDetails on 401/403.</summary>
internal sealed class ConfigureJwtBearerOptions(IOptions<AuthOptions> authOptions) : IConfigureNamedOptions<JwtBearerOptions>
{
    public void Configure(string? name, JwtBearerOptions options)
    {
        if (name != JwtBearerDefaults.AuthenticationScheme)
        {
            return;
        }

        Configure(options);
    }

    public void Configure(JwtBearerOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        var auth = authOptions.Value;

        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = auth.Issuer,
            ValidateAudience = true,
            ValidAudience = auth.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(auth.SigningKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30),
            NameClaimType = WfeClaimTypes.Name,
            RoleClaimType = WfeClaimTypes.Role,
        };

        options.Events = new JwtBearerEvents
        {
            OnChallenge = async context =>
            {
                context.HandleResponse();
                await ProblemResponses.WriteAsync(
                    context.HttpContext,
                    StatusCodes.Status401Unauthorized,
                    ProblemCodes.Unauthenticated,
                    "Sign in to continue.");
            },
            OnForbidden = context => ProblemResponses.WriteAsync(
                context.HttpContext,
                StatusCodes.Status403Forbidden,
                ProblemCodes.Forbidden,
                "You don't have permission to do this."),
        };
    }
}
