using System.Globalization;

namespace Wfe.Portal.Components.Pages.Registration;

/// <summary>Choice lists for the registration wizard.</summary>
public static class RegistrationOptions
{
    /// <summary>Preset brand colours (design doc 09 step 3). Data, not styling: they are the company's choices.</summary>
    public static IReadOnlyList<string> BrandPresets { get; } = ["#2F5BEA", "#0E7C66", "#6D28D9", "#B45309", "#9F1239", "#1F2937"];

    /// <summary>
    /// Countries by ISO 3166-1 alpha-2 code. With ICU, <see cref="RegionInfo.DisplayName"/> is the
    /// country's own native name (Germany shows as "Deutschland"), so English uses the English
    /// name, and Arabic uses the Arabic name where .NET has an Arabic culture for the country.
    /// </summary>
    public static IReadOnlyList<Choice> Countries()
    {
        var specific = CultureInfo.GetCultures(CultureTypes.SpecificCultures);
        var arabicNames = specific
            .Where(c => c.TwoLetterISOLanguageName == "ar")
            .Select(TryRegion)
            .OfType<RegionInfo>()
            .DistinctBy(r => r.TwoLetterISORegionName)
            .ToDictionary(r => r.TwoLetterISORegionName, r => r.NativeName, StringComparer.Ordinal);
        var arabic = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar";

        return specific
            .Select(TryRegion)
            .OfType<RegionInfo>()
            .Where(r => r.TwoLetterISORegionName.Length == 2 && r.TwoLetterISORegionName.All(char.IsAsciiLetterUpper))
            .DistinctBy(r => r.TwoLetterISORegionName)
            .Select(r => new Choice(
                r.TwoLetterISORegionName,
                arabic && arabicNames.TryGetValue(r.TwoLetterISORegionName, out var name) ? name : r.EnglishName))
            .OrderBy(c => c.Label, StringComparer.Create(CultureInfo.CurrentUICulture, ignoreCase: true))
            .ToList();
    }

    /// <summary>IANA time zones with their current UTC offset, ordered by offset.</summary>
    public static IReadOnlyList<Choice> TimeZones() =>
        TimeZoneInfo.GetSystemTimeZones()
            .Select(z => (Zone: z, Iana: z.HasIanaId ? z.Id : TimeZoneInfo.TryConvertWindowsIdToIanaId(z.Id, out var iana) ? iana : null))
            .Where(x => x.Iana is not null && x.Iana.Contains('/', StringComparison.Ordinal))
            .DistinctBy(x => x.Iana)
            .OrderBy(x => x.Zone.BaseUtcOffset)
            .ThenBy(x => x.Iana, StringComparer.Ordinal)
            .Select(x => new Choice(x.Iana!, $"(UTC{Offset(x.Zone.BaseUtcOffset)}) {x.Iana}"))
            .ToList();

    private static string Offset(TimeSpan offset) =>
        (offset < TimeSpan.Zero ? "-" : "+") + offset.ToString(@"hh\:mm", CultureInfo.InvariantCulture);

    private static RegionInfo? TryRegion(CultureInfo culture)
    {
        try
        {
            return new RegionInfo(culture.Name);
        }
        catch (ArgumentException)
        {
            return null;
        }
    }
}
