using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.WebUtilities;
using Wfe.UI.Components.Layout;

namespace Wfe.Portal.Auth;

/// <summary>Sign-in redirects. Only local paths are ever followed, so a link cannot send the user to another site.</summary>
public static class SignInLinks
{
    public const string SignInPath = "/signin";
    public const string DashboardPath = "/dashboard";
    public const string ReturnQueryKey = "returnUrl";

    /// <summary>The sign-in page that returns to the current page afterwards, keeping embed mode.</summary>
    public static string SignInFor(NavigationManager navigation)
    {
        ArgumentNullException.ThrowIfNull(navigation);

        var current = "/" + navigation.ToBaseRelativePath(navigation.Uri);
        var query = new Dictionary<string, string?> { [ReturnQueryKey] = current };
        if (EmbedMode.IsEmbed(navigation.Uri))
        {
            query[EmbedMode.QueryKey] = "true";
        }

        return QueryHelpers.AddQueryString(SignInPath, query);
    }

    /// <summary>Where to go after signing in: the requested local page, else the dashboard (in embed mode when signing in embedded).</summary>
    public static string AfterSignIn(string? returnPath, bool embed)
    {
        if (IsLocal(returnPath))
        {
            return returnPath!;
        }

        return embed ? QueryHelpers.AddQueryString(DashboardPath, EmbedMode.QueryKey, "true") : DashboardPath;
    }

    /// <summary>A link to a public page that keeps embed mode.</summary>
    public static string Keep(string path, bool embed) =>
        embed ? QueryHelpers.AddQueryString(path, EmbedMode.QueryKey, "true") : path;

    public static bool IsLocal(string? path) =>
        !string.IsNullOrEmpty(path)
        && path[0] == '/'
        && (path.Length == 1 || (path[1] != '/' && path[1] != '\\'))
        && !path.StartsWith(SignInPath, StringComparison.OrdinalIgnoreCase);
}
