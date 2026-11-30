using Microsoft.Extensions.Options;

namespace Wfe.UI.Components.Hosting;

/// <summary>Each allowed frame ancestor must be a plain http(s) origin: no wildcard, path, query or credentials.</summary>
internal sealed class EmbeddingOptionsValidator : IValidateOptions<EmbeddingOptions>
{
    public ValidateOptionsResult Validate(string? name, EmbeddingOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var failures = options.AllowedFrameAncestors
            .Where(origin => !IsOrigin(origin))
            .Select(origin => $"'{origin}' is not a valid origin for frame-ancestors. Use scheme://host[:port] with no wildcard or path.")
            .ToList();

        return failures.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(failures);
    }

    internal static bool IsOrigin(string value) =>
        !string.IsNullOrWhiteSpace(value)
        && !value.Contains('*', StringComparison.Ordinal)
        && Uri.TryCreate(value, UriKind.Absolute, out var uri)
        && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp)
        && string.IsNullOrEmpty(uri.UserInfo)
        && uri.AbsolutePath == "/"
        && string.IsNullOrEmpty(uri.Query)
        && string.IsNullOrEmpty(uri.Fragment);
}
