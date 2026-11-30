namespace Wfe.Contracts.V1.Management.Auth;

/// <summary>Email and password sign-in for a company user.</summary>
public sealed record SignInRequest
{
    public required string CompanyCode { get; init; }

    public required string Email { get; init; }

    public required string Password { get; init; }

    /// <summary>"Keep me signed in": a longer session lifetime. Defaults to true.</summary>
    public bool? RememberMe { get; init; }
}
