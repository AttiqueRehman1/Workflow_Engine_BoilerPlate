namespace Wfe.Client.Extensions;

/// <summary>Where the Wfe API is reachable from the calling app.</summary>
public sealed class WfeClientOptions
{
    public const string SectionName = "WfeApi";

    public Uri? BaseUrl { get; set; }
}
