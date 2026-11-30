namespace Wfe.Contracts.V1.Management.Auth;

/// <summary>Email and password sign-in for a company user. Refresh tokens follow in feature 3.</summary>
public sealed record SignInRequest
{
    public required string CompanyCode { get; init; }

    public required string Email { get; init; }

    public required string Password { get; init; }
}
