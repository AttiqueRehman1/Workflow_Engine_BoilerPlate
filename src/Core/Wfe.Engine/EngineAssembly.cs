using System.Reflection;

namespace Wfe.Engine;

/// <summary>
/// Anchor for the engine assembly. The runtime interpreter arrives with the designer and
/// runtime features (build plan 10 and 15); architecture tests already guard its purity.
/// </summary>
public static class EngineAssembly
{
    public static Assembly Reference => typeof(EngineAssembly).Assembly;
}
