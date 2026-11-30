using Microsoft.AspNetCore.WebUtilities;

namespace Wfe.UI.Components.Layout;

/// <summary>
/// Embed mode (<c>?embed=true</c>) hides the shell inside a host app's iframe (design doc 14).
/// It only changes the layout; it never relaxes authentication.
/// </summary>
public static class EmbedMode
{
    public const string QueryKey = "embed";

    public static bool IsEmbed(string uri)
    {
        ArgumentNullException.ThrowIfNull(uri);

        var query = new Uri(uri, UriKind.Absolute).Query;
        return QueryHelpers.ParseQuery(query).TryGetValue(QueryKey, out var value)
            && string.Equals(value.ToString(), "true", StringComparison.OrdinalIgnoreCase);
    }
}
