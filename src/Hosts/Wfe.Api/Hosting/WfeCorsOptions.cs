namespace Wfe.Api.Hosting;

/// <summary>Configuration section <c>Cors</c>: the portal origins allowed to call the API.</summary>
public sealed class WfeCorsOptions
{
    public const string SectionName = "Cors";

    public IReadOnlyList<string> AllowedOrigins { get; set; } = [];
}
