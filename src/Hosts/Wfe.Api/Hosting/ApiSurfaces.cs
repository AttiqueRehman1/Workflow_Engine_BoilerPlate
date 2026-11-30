namespace Wfe.Api.Hosting;

/// <summary>The three API surfaces (ADR-008). Each has its own route prefix and OpenAPI document.</summary>
public static class ApiSurfaces
{
    public const string Runtime = "runtime";
    public const string Manage = "manage";
    public const string Platform = "platform";

    public const string RuntimePrefix = "/api/v1/runtime";
    public const string ManagePrefix = "/api/v1/manage";
    public const string PlatformPrefix = "/api/v1/platform";

    public static IReadOnlyList<string> All { get; } = [Runtime, Manage, Platform];
}
