namespace Wfe.Contracts.V1.Management.Registration;

/// <summary>Registers a company (Pending, Sandbox) and its first user as Company Admin.</summary>
public sealed record RegisterCompanyRequest
{
    public required string CompanyName { get; init; }

    public required Industry Industry { get; init; }

    public CompanySize? CompanySize { get; init; }

    /// <summary>ISO 3166-1 alpha-2 country code, for example <c>SA</c>.</summary>
    public required string Country { get; init; }

    /// <summary>IANA time zone id, for example <c>Asia/Riyadh</c>.</summary>
    public required string TimeZone { get; init; }

    public WorkspaceLanguage DefaultLanguage { get; init; } = WorkspaceLanguage.ArabicAndEnglish;

    /// <summary>3 to 24 lowercase letters, digits and single dashes. Used at sign-in.</summary>
    public required string CompanyCode { get; init; }

    /// <summary><c>#RRGGBB</c>. Defaults to the product blue.</summary>
    public string? BrandColor { get; init; }

    public required string AdminFullName { get; init; }

    public string? AdminJobTitle { get; init; }

    public required string AdminEmail { get; init; }

    public string? AdminMobile { get; init; }

    /// <summary>At least 8 characters with a capital letter, a number and a symbol.</summary>
    public required string Password { get; init; }

    public required bool AcceptTerms { get; init; }

    /// <summary>Language of the verification email: <c>en</c> or <c>ar</c>.</summary>
    public string? EmailLanguage { get; init; }

    /// <summary>Token from the bot-check widget. Not needed where the bot check is disabled (development).</summary>
    public string? BotCheckToken { get; init; }
}
