namespace Wfe.Contracts.V1.Management.Registration;

/// <summary>Sends a new verification email. The response never says whether the email matched.</summary>
public sealed record ResendVerificationRequest
{
    public required string CompanyCode { get; init; }

    public required string Email { get; init; }

    public string? EmailLanguage { get; init; }

    public string? BotCheckToken { get; init; }
}
