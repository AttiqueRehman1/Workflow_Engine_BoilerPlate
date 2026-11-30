using Wfe.Contracts.V1.Management.Users;

namespace Wfe.Contracts.V1.Management.Auth;

/// <summary>Who signed in, for the portal header. The API still checks every permission.</summary>
public sealed record SignedInUser
{
    public required Guid Id { get; init; }

    public required string FullName { get; init; }

    public required string Email { get; init; }

    public required PortalRole Role { get; init; }

    public required string CompanyCode { get; init; }

    public required string CompanyName { get; init; }
}
