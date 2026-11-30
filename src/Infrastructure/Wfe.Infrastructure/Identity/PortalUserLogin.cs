using Microsoft.AspNetCore.Identity;
using Wfe.Domain.Common;

namespace Wfe.Infrastructure.Identity;

/// <summary>External login link (used by SSO in feature 36), tenant-owned like its user.</summary>
public sealed class PortalUserLogin : IdentityUserLogin<Guid>, ITenantOwned
{
    public Guid TenantId { get; private set; }
}
