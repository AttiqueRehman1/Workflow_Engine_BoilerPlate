namespace Wfe.Contracts.V1.Management.Registration;

/// <summary>Verifies the admin email with either the link token or the 6-digit code.</summary>
public sealed record VerifyEmailRequest
{
    public required string CompanyCode { get; init; }

    /// <summary>The token from the emailed link.</summary>
    public string? Token { get; init; }

    /// <summary>The 6-digit code from the email.</summary>
    public string? Code { get; init; }
}
