using System.Net.Mail;
using System.Text;
using Wfe.Client.Manage;
using Wfe.UI.Components.Shared;

namespace Wfe.Portal.Components.Pages.Registration;

/// <summary>
/// Values of the registration wizard and the per-step checks that guide the user. The API
/// validates again and is the authority (portals-and-embedding.md rule 4).
/// </summary>
public sealed class RegistrationForm
{
    public const int CodeMaxLength = 24;

    public string CompanyName { get; set; } = string.Empty;

    public Industry? Industry { get; set; }

    public CompanySize? CompanySize { get; set; }

    public string? Country { get; set; }

    public string? TimeZone { get; set; }

    public WorkspaceLanguage DefaultLanguage { get; set; } = WorkspaceLanguage.ArabicAndEnglish;

    public string CompanyCode { get; set; } = string.Empty;

    /// <summary>True once the user typed a code; until then it follows the company name.</summary>
    public bool CompanyCodeEdited { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string? JobTitle { get; set; }

    public string Email { get; set; } = string.Empty;

    public string? Mobile { get; set; }

    public string Password { get; set; } = string.Empty;

    public string ConfirmPassword { get; set; } = string.Empty;

    public string BrandColor { get; set; } = "#2F5BEA";

    public bool AcceptTerms { get; set; }

    /// <summary>Field name to resource key of the message, for the current step.</summary>
    public Dictionary<string, string> Validate(int step)
    {
        var errors = new Dictionary<string, string>(StringComparer.Ordinal);
        switch (step)
        {
            case 0:
                Require(errors, "companyName", CompanyName);
                if (Industry is null)
                {
                    errors["industry"] = "Validation_Required";
                }

                Require(errors, "country", Country);
                Require(errors, "timeZone", TimeZone);
                if (!IsCompanyCode(CompanyCode))
                {
                    errors["companyCode"] = "Validation_CompanyCode";
                }

                break;
            case 1:
                Require(errors, "adminFullName", FullName);
                if (!IsEmail(Email))
                {
                    errors["adminEmail"] = "Validation_Email";
                }

                if (!PasswordStrength.IsStrong(Password))
                {
                    errors["password"] = "Validation_Password";
                }
                else if (Password != ConfirmPassword)
                {
                    errors["confirmPassword"] = "Validation_PasswordMatch";
                }

                break;
            case 2:
                if (!IsHexColor(BrandColor))
                {
                    errors["brandColor"] = "Validation_BrandColor";
                }

                break;
            case 3:
                if (!AcceptTerms)
                {
                    errors["acceptTerms"] = "Validation_Terms";
                }

                break;
        }

        return errors;
    }

    /// <summary>Lowercase ASCII letters and digits, other runs become one dash, at most 24 characters.</summary>
    public static string SuggestCode(string name)
    {
        var builder = new StringBuilder();
        foreach (var c in name.Trim().ToLowerInvariant())
        {
            if (char.IsAsciiLetterOrDigit(c))
            {
                builder.Append(c);
            }
            else if (builder.Length > 0 && builder[^1] != '-')
            {
                builder.Append('-');
            }
        }

        var code = builder.ToString();
        code = code.Length > CodeMaxLength ? code[..CodeMaxLength] : code;
        return code.Trim('-');
    }

    public static bool IsCompanyCode(string? code) =>
        code is { Length: >= 3 and <= CodeMaxLength }
        && char.IsAsciiLetterOrDigit(code[0])
        && char.IsAsciiLetterOrDigit(code[^1])
        && code.All(c => char.IsAsciiLetterLower(c) || char.IsAsciiDigit(c) || c == '-')
        && !code.Contains("--", StringComparison.Ordinal);

    public static bool IsHexColor(string? value) =>
        value is { Length: 7 } && value[0] == '#' && value.Skip(1).All(char.IsAsciiHexDigit);

    private static bool IsEmail(string value) => MailAddress.TryCreate(value.Trim(), out var address) && address.Address == value.Trim();

    private static void Require(Dictionary<string, string> errors, string field, string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            errors[field] = "Validation_Required";
        }
    }
}
