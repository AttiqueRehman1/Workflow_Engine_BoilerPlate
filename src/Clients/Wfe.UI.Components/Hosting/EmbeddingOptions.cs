namespace Wfe.UI.Components.Hosting;

/// <summary>
/// Configuration section <c>Embedding</c>: origins allowed to frame this portal, written into
/// the <c>frame-ancestors</c> CSP. Per-company origins from Embed settings replace this list
/// for <c>/embed/*</c> pages in feature 25. Never <c>*</c>.
/// </summary>
public sealed class EmbeddingOptions
{
    public const string SectionName = "Embedding";

    public IReadOnlyList<string> AllowedFrameAncestors { get; set; } = [];
}
