namespace Wfe.Infrastructure.BotCheck;

/// <summary>
/// Configuration section <c>BotCheck</c> (ADR-017). <c>None</c> disables the check and is
/// allowed only in Development and Testing; other environments fail at startup until a
/// provider adapter is added and configured.
/// </summary>
public sealed class BotCheckOptions
{
    public const string SectionName = "BotCheck";
    public const string NoProvider = "None";

    public string Provider { get; set; } = NoProvider;
}
