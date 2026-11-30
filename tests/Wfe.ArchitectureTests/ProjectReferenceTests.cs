namespace Wfe.ArchitectureTests;

public sealed class ProjectReferenceTests
{
    public static TheoryData<string> Assemblies => new(WfeAssemblies.All);

    [Theory]
    [MemberData(nameof(Assemblies))]
    public void Assembly_ReferencesOnlyAllowedWfeProjects(string assemblyName)
    {
        var allowed = WfeAssemblies.AllowedReferences[assemblyName];

        var forbidden = WfeAssemblies.Load(assemblyName)
            .GetReferencedAssemblies()
            .Select(r => r.Name!)
            .Where(n => n.StartsWith("Wfe.", StringComparison.Ordinal) && !allowed.Contains(n))
            .ToList();

        forbidden.ShouldBeEmpty($"{assemblyName} may reference only: {string.Join(", ", allowed)}");
    }

    [Fact]
    public void ReferenceTable_CoversEveryProductionAssembly()
    {
        WfeAssemblies.AllowedReferences.Keys.Order().ShouldBe(WfeAssemblies.All.Order());
    }

    [Theory]
    [InlineData("Wfe.Domain")]
    [InlineData("Wfe.Contracts")]
    public void PureAssembly_HasNoPackageReferences(string assemblyName)
    {
        var external = WfeAssemblies.Load(assemblyName)
            .GetReferencedAssemblies()
            .Select(r => r.Name!)
            .Where(n => !n.StartsWith("System", StringComparison.Ordinal) && n is not "netstandard" and not "mscorlib")
            .ToList();

        external.ShouldBeEmpty($"{assemblyName} must depend on the .NET base library only");
    }
}
