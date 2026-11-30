using Wfe.Application.Abstractions;
using Wfe.Application.Common;
using Wfe.Contracts.Common;
using Wfe.Contracts.V1.Management.Auth;

namespace Wfe.Application.Auth;

/// <summary>Lists only the caller's own active sessions, inside the caller's company.</summary>
public sealed class ListSessionsHandler(
    ITenantContext tenantContext,
    ICurrentUser currentUser,
    IPortalSessionQueries queries,
    IClock clock) : IQueryHandler<ListSessionsQuery, PagedResponse<SessionResponse>>
{
    public async Task<Result<PagedResponse<SessionResponse>>> HandleAsync(ListSessionsQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);

        if (!tenantContext.IsResolved)
        {
            return Errors.Tenant.Unresolved;
        }

        if (!Guid.TryParse(currentUser.UserId, out var userId))
        {
            return Errors.Auth.Unauthenticated;
        }

        var page = PageRequest.Create(query.Page, query.PageSize);
        if (page.IsFailure)
        {
            return page.Error!;
        }

        return await queries.ListActiveAsync(userId, currentUser.SessionId, clock.UtcNow, page.Value, cancellationToken);
    }
}
