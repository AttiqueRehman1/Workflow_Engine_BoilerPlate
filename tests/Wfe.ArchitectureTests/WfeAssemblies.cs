using System.Reflection;

namespace Wfe.ArchitectureTests;

/// <summary>Every production assembly, loaded by name so the reference table stays the single list.</summary>
internal static class WfeAssemblies
{
    public static readonly string[] All =
    [
        "Wfe.Domain", "Wfe.Engine", "Wfe.Contracts", "Wfe.Application", "Wfe.Infrastructure",
        "Wfe.Api", "Wfe.Worker", "Wfe.Admin", "Wfe.Portal", "Wfe.Client", "Wfe.UI.Components",
    ];

    /// <summary>The allowed reference table from docs/architecture/solution-structure.md.</summary>
    public static readonly IReadOnlyDictionary<string, string[]> AllowedReferences = new Dictionary<string, string[]>
    {
        ["Wfe.Domain"] = [],
        ["Wfe.Engine"] = ["Wfe.Domain"],
        ["Wfe.Contracts"] = [],
        ["Wfe.Application"] = ["Wfe.Domain", "Wfe.Engine", "Wfe.Contracts"],
        ["Wfe.Infrastructure"] = ["Wfe.Application", "Wfe.Domain", "Wfe.Engine", "Wfe.Contracts"],
        ["Wfe.Api"] = ["Wfe.Application", "Wfe.Infrastructure", "Wfe.Contracts", "Wfe.Domain", "Wfe.Engine"],
        ["Wfe.Worker"] = ["Wfe.Application", "Wfe.Infrastructure", "Wfe.Contracts", "Wfe.Domain", "Wfe.Engine"],
        ["Wfe.Client"] = ["Wfe.Contracts"],
        ["Wfe.UI.Components"] = ["Wfe.Client", "Wfe.Contracts"],
        ["Wfe.Admin"] = ["Wfe.UI.Components", "Wfe.Client", "Wfe.Contracts"],
        ["Wfe.Portal"] = ["Wfe.UI.Components", "Wfe.Client", "Wfe.Contracts"],
    };

    public static Assembly Load(string name) => Assembly.Load(new AssemblyName(name));
}
