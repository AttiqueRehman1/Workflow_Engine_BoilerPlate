using System.Reflection;

namespace Wfe.Api.Hosting;

/// <summary>
/// Detects the build-time OpenAPI document generator (Microsoft.Extensions.ApiDescription.Server),
/// which starts the host only to read endpoint metadata and never serves requests.
/// </summary>
internal static class OpenApiBuildTime
{
    public static bool IsRunning =>
        string.Equals(Assembly.GetEntryAssembly()?.GetName().Name, "GetDocument.Insider", StringComparison.Ordinal);

    /// <summary>
    /// Placeholder values so startup validation passes during document generation only.
    /// They are not secrets: this process never opens a connection or accepts a token.
    /// </summary>
    public static void AddPlaceholderConfiguration(IConfigurationBuilder configuration)
    {
        configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Database:ConnectionString"] = "Host=openapi-build-time;Database=none",
            ["Auth:SigningKey"] = "openapi-build-time-placeholder-not-a-secret",
            ["Portal:BaseUrl"] = "https://portal.invalid/",
        });
    }
}
