namespace Wfe.Contracts.V1.Management.Auth;

/// <summary>Asks for a password-reset email. The response never says whether the email matched.</summary>
public sealed record ForgotPasswordRequest
{
    public required string CompanyCode { get; init; }

    public required string Email { get; init; }

    /// <summary><c>en</c> or <c>ar</c>. Defaults to English.</summary>
    public string? EmailLanguage { get; init; }

    public string? BotCheckToken { get; init; }
}
