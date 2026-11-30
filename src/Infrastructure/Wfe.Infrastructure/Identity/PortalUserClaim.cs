using Microsoft.AspNetCore.Identity;
using Wfe.Domain.Common;

namespace Wfe.Infrastructure.Identity;

/// <summary>Identity user claim, tenant-owned like its user.</summary>
public sealed class PortalUserClaim : IdentityUserClaim<Guid>, ITenantOwned
{
    public Guid TenantId { get; private set; }
}
