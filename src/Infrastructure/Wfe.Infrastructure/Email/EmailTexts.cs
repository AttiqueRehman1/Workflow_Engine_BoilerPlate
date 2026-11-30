using System.Globalization;
using System.Resources;

namespace Wfe.Infrastructure.Email;

/// <summary>English (neutral) and Arabic email strings from <c>EmailTexts.resx</c> and <c>EmailTexts.ar.resx</c>.</summary>
internal static class EmailTexts
{
    private static readonly ResourceManager Resources =
        new("Wfe.Infrastructure.Email.EmailTexts", typeof(EmailTexts).Assembly);

    public static string Get(string key, string language)
    {
        var culture = CultureInfo.GetCultureInfo(language == "ar" ? "ar" : "en");
        return Resources.GetString(key, culture) ?? throw new InvalidOperationException($"Missing email text '{key}'.");
    }

    public static string Format(string key, string language, params object[] args) =>
        string.Format(CultureInfo.GetCultureInfo(language == "ar" ? "ar" : "en"), Get(key, language), args);
}
