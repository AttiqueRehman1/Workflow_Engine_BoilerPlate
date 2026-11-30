namespace Wfe.UI.Components.Shared;

/// <summary>One breadcrumb step. A null <see cref="Href"/> renders plain text (the current page or a group).</summary>
public sealed record Breadcrumb(string Text, string? Href = null);
