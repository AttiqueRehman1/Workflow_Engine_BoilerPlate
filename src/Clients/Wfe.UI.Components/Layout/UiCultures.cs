namespace Wfe.UI.Components.Layout;

/// <summary>The UI languages (English and Arabic) and the culture switch endpoint.</summary>
public static class UiCultures
{
    public const string English = "en";
    public const string Arabic = "ar";
    public const string SwitchPath = "/culture/set";

    public static IReadOnlyList<string> Supported { get; } = [English, Arabic];

    public static string SwitchUrl(string culture, string returnUrl) =>
        $"{SwitchPath}?culture={Uri.EscapeDataString(culture)}&returnUrl={Uri.EscapeDataString(returnUrl)}";
}
