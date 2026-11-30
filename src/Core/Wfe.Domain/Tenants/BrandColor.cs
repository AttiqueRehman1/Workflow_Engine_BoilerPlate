using Wfe.Domain.Common;

namespace Wfe.Domain.Tenants;

/// <summary>The company's brand colour as <c>#RRGGBB</c>. Status colours are never derived from it.</summary>
public sealed record BrandColor
{
    public const string DefaultValue = "#2F5BEA";

    private BrandColor(string value)
    {
        Value = value;
    }

    public string Value { get; }

    public static BrandColor Default { get; } = new(DefaultValue);

    public static bool IsValid(string? value) =>
        value is { Length: 7 } && value[0] == '#' && value.Skip(1).All(char.IsAsciiHexDigit);

    public static BrandColor From(string value)
    {
        if (!IsValid(value))
        {
            throw new DomainException("tenant.brand-color-invalid", "The brand colour must be #RRGGBB.");
        }

        return new BrandColor(value.ToUpperInvariant());
    }

    public override string ToString() => Value;
}
