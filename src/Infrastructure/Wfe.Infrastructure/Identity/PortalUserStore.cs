using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Wfe.Infrastructure.Persistence;

namespace Wfe.Infrastructure.Identity;

/// <summary>
/// The Identity user store over <see cref="WfeDbContext"/>. It never saves on its own, so user
/// changes commit in the use case's single transaction (golden rule 4).
/// </summary>
internal sealed class PortalUserStore : UserOnlyStore<PortalUser, WfeDbContext, Guid, PortalUserClaim, PortalUserLogin, PortalUserToken>
{
    public PortalUserStore(WfeDbContext context, IdentityErrorDescriber? describer = null)
        : base(context, describer)
    {
        AutoSaveChanges = false;
    }
}
