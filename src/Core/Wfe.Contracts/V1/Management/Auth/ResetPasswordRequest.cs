namespace Wfe.Contracts.V1.Management.Auth;

/// <summary>Sets a new password with the token from the emailed reset link.</summary>
public sealed record ResetPasswordRequest
{
    public required string CompanyCode { get; init; }

    public required string Token { get; init; }

    public required string NewPassword { get; init; }
}
