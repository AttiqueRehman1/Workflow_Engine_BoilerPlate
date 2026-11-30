using Wfe.Domain.Common;

namespace Wfe.Domain.Tenants;

/// <summary>
/// The company's unique, URL-safe code used at sign-in (<c>flowengine.app/acme-insurance</c>):
/// 3 to 24 lowercase letters, digits and single dashes, starting and ending with a letter or digit.
/// </summary>
public sealed record CompanyCode
{
    public const int MinLength = 3;
    public const int MaxLength = 24;

    private static readonly HashSet<string> Reserved =
        ["admin", "api", "app", "www", "embed", "platform", "register", "signin", "support", "system"];

    private CompanyCode(string value)
    {
        Value = value;
    }

    public string Value { get; }

    public static bool IsValid(string? value) =>
        value is { Length: >= MinLength and <= MaxLength }
        && char.IsAsciiLetterOrDigit(value[0])
        && char.IsAsciiLetterOrDigit(value[^1])
        && value.All(c => char.IsAsciiLetterLower(c) || char.IsAsciiDigit(c) || c == '-')
        && !value.Contains("--", StringComparison.Ordinal)
        && !Reserved.Contains(value);

    public static CompanyCode From(string value)
    {
        var normalized = value?.Trim().ToLowerInvariant() ?? string.Empty;
        if (!IsValid(normalized))
        {
            throw new DomainException("tenant.code-invalid", "The company code is not valid.");
        }

        return new CompanyCode(normalized);
    }

    public override string ToString() => Value;
}
