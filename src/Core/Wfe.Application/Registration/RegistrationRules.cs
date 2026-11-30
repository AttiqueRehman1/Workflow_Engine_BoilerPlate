using System.Globalization;
using FluentValidation;
using Wfe.Domain.Tenants;

namespace Wfe.Application.Registration;

/// <summary>Field rules shared by the registration, verification and sign-in validators.</summary>
public static class RegistrationRules
{
    public const int MaxEmailLength = 256;
    public const int MaxPersonNameLength = 200;
    public const int MaxJobTitleLength = 100;
    public const int MaxMobileLength = 32;
    public const int MinPasswordLength = 8;
    public const int VerificationCodeLength = 6;

    public static IRuleBuilderOptions<T, string> ValidCompanyCode<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().WithMessage("Enter a company code")
            .Must(c => CompanyCode.IsValid(c?.Trim().ToLowerInvariant()))
            .WithMessage($"Use {CompanyCode.MinLength} to {CompanyCode.MaxLength} lowercase letters, numbers and single dashes");

    public static IRuleBuilderOptions<T, string> ValidEmail<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().WithMessage("Enter a valid work email")
            .MaximumLength(MaxEmailLength).WithMessage("Enter a valid work email")
            .EmailAddress().WithMessage("Enter a valid work email");

    public static bool IsCountry(string? code)
    {
        if (code is not { Length: 2 } || !code.All(char.IsAsciiLetter))
        {
            return false;
        }

        try
        {
            _ = new RegionInfo(code);
            return true;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }

    public static bool IsIanaTimeZone(string? id) =>
        !string.IsNullOrWhiteSpace(id)
        && id.Contains('/', StringComparison.Ordinal)
        && TimeZoneInfo.TryFindSystemTimeZoneById(id, out _);

    public static bool IsStrongPassword(string? password) =>
        password is { Length: >= MinPasswordLength }
        && password.Any(char.IsUpper)
        && password.Any(char.IsDigit)
        && password.Any(c => !char.IsLetterOrDigit(c));

    /// <summary>The verification email language: Arabic when asked for, otherwise English.</summary>
    public static string EmailLanguage(string? requested) =>
        string.Equals(requested, "ar", StringComparison.OrdinalIgnoreCase) ? "ar" : "en";
}
