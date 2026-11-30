using Wfe.Api.Auth;
using Wfe.Api.Hosting;
using Wfe.Application.Abstractions;
using Wfe.Application.Common;
using Wfe.Contracts.Common;
using Wfe.Infrastructure.Identity;

namespace Wfe.Api.Tenancy;

/// <summary>
/// Sets the scoped tenant context from the authenticated caller's <c>tenant_id</c> claim.
/// Runs after authentication and before authorization. A signed-in caller on the runtime
/// or manage surface without a tenant is rejected with 401. A token that carries a portal
/// session (<c>sid</c>) works only while that session is active, so signing out, ending a
/// session or resetting the password stops it at once (ADR-018). API-key callers are resolved
/// here as well once feature 5 adds them.
/// </summary>
internal sealed class TenantResolutionMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext httpContext, TenantContext tenantContext)
    {
        var path = httpContext.Request.Path;
        var isTenantSurface = path.StartsWithSegments(ApiSurfaces.ManagePrefix, StringComparison.OrdinalIgnoreCase)
            || path.StartsWithSegments(ApiSurfaces.RuntimePrefix, StringComparison.OrdinalIgnoreCase);

        if (isTenantSurface && httpContext.User.Identity?.IsAuthenticated == true)
        {
            var claim = httpContext.User.FindFirst(WfeClaimTypes.TenantId)?.Value;
            if (!Guid.TryParse(claim, out var tenantId) || tenantId == Guid.Empty)
            {
                await ProblemResponses.WriteAsync(
                    httpContext,
                    StatusCodes.Status401Unauthorized,
                    ProblemCodes.TenantUnresolved,
                    "The request is not linked to a company.");
                return;
            }

            tenantContext.Set(tenantId);

            if (httpContext.User.FindFirst(WfeClaimTypes.SessionId)?.Value is { } sessionClaim
                && !await IsSessionActiveAsync(httpContext, sessionClaim))
            {
                await ProblemResponses.WriteAsync(
                    httpContext,
                    StatusCodes.Status401Unauthorized,
                    ProblemCodes.SessionEnded,
                    "Your session has ended. Sign in again.");
                return;
            }
        }

        await next(httpContext);
    }

    private static async Task<bool> IsSessionActiveAsync(HttpContext httpContext, string sessionClaim)
    {
        if (!Guid.TryParse(sessionClaim, out var sessionId)
            || !Guid.TryParse(httpContext.User.FindFirst(WfeClaimTypes.Subject)?.Value, out var userId))
        {
            return false;
        }

        var services = httpContext.RequestServices;
        var sessions = services.GetRequiredService<IPortalSessionQueries>();
        var clock = services.GetRequiredService<IClock>();
        return await sessions.IsActiveAsync(sessionId, userId, clock.UtcNow, httpContext.RequestAborted);
    }
}
