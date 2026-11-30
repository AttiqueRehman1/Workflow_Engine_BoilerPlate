using Wfe.Application.Abstractions;
using Wfe.Infrastructure.Identity;

namespace Wfe.Api.Auth;

/// <summary>The caller taken from the validated access token.</summary>
internal sealed class HttpCurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public string? UserId => httpContextAccessor.HttpContext?.User.FindFirst(WfeClaimTypes.Subject)?.Value;

    public string? DisplayName => httpContextAccessor.HttpContext?.User.FindFirst(WfeClaimTypes.Name)?.Value;
}
