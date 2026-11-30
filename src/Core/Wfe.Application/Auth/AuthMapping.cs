using Wfe.Application.Abstractions;
using Wfe.Contracts.V1.Management.Auth;
using Wfe.Domain.Tenants;
using ContractRole = Wfe.Contracts.V1.Management.Users.PortalRole;
using DomainRole = Wfe.Domain.Users.PortalRole;

namespace Wfe.Application.Auth;

internal static class AuthMapping
{
    public static ContractRole ToContract(this DomainRole role) => role switch
    {
        DomainRole.CompanyAdmin => ContractRole.CompanyAdmin,
        DomainRole.Designer => ContractRole.Designer,
        DomainRole.Reviewer => ContractRole.Reviewer,
        DomainRole.Operator => ContractRole.Operator,
        DomainRole.Viewer => ContractRole.Viewer,
        _ => throw new ArgumentOutOfRangeException(nameof(role), role, "Unknown portal role."),
    };

    public static SignedInUser ToSignedInUser(this PortalUserSummary user, Tenant tenant) => new()
    {
        Id = user.Id,
        FullName = user.FullName,
        Email = user.Email,
        Role = user.Role.ToContract(),
        CompanyCode = tenant.Code,
        CompanyName = tenant.Name,
    };
}
