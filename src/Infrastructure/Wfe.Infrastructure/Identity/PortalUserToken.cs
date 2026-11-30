using Microsoft.AspNetCore.Identity;
using Wfe.Domain.Common;

namespace Wfe.Infrastructure.Identity;

/// <summary>Identity user token, tenant-owned like its user.</summary>
public sealed class PortalUserToken : IdentityUserToken<Guid>, ITenantOwned
{
    public Guid TenantId { get; private set; }
}
