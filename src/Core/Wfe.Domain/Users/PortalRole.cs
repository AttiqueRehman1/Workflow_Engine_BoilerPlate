namespace Wfe.Domain.Users;

/// <summary>Portal roles (feature 4 adds invitations and role changes). Appended only.</summary>
public enum PortalRole
{
    CompanyAdmin = 0,
    Designer = 1,
    Reviewer = 2,
    Operator = 3,
    Viewer = 4,
}
