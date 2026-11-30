using Mono.Cecil;
using Mono.Cecil.Cil;

namespace Wfe.ArchitectureTests;

/// <summary>
/// No <c>DateTime.Now/UtcNow</c>, <c>DateTimeOffset.Now/UtcNow</c> or <c>Guid.NewGuid()</c>
/// outside Infrastructure. Time and ids come from <c>IClock</c> and <c>IIdGenerator</c>.
/// </summary>
public sealed class ForbiddenCallTests
{
    private static readonly HashSet<string> ForbiddenMembers =
    [
        "System.DateTime System.DateTime::get_Now()",
        "System.DateTime System.DateTime::get_UtcNow()",
        "System.DateTimeOffset System.DateTimeOffset::get_Now()",
        "System.DateTimeOffset System.DateTimeOffset::get_UtcNow()",
        "System.Guid System.Guid::NewGuid()",
        "System.Guid System.Guid::CreateVersion7()",
    ];

    public static TheoryData<string> AssembliesOutsideInfrastructure =>
        new(WfeAssemblies.All.Where(a => a != "Wfe.Infrastructure"));

    [Theory]
    [MemberData(nameof(AssembliesOutsideInfrastructure))]
    public void Assembly_DoesNotReadTheClockOrCreateIdsDirectly(string assemblyName)
    {
        var offenders = FindForbiddenCalls(WfeAssemblies.Load(assemblyName).Location);

        offenders.ShouldBeEmpty("Use IClock and IIdGenerator outside Infrastructure");
    }

    [Fact]
    public void FindForbiddenCalls_CanaryCallingUtcNow_IsDetected()
    {
        var offenders = FindForbiddenCalls(typeof(ForbiddenCallTests).Assembly.Location);

        offenders.ShouldContain(o => o.Contains(nameof(Canary), StringComparison.Ordinal));
    }

    private static List<string> FindForbiddenCalls(string assemblyPath)
    {
        using var module = ModuleDefinition.ReadModule(assemblyPath);

        return module.GetTypes()
            .SelectMany(t => t.Methods)
            .Where(m => m.HasBody)
            .SelectMany(m => m.Body.Instructions
                .Where(i => (i.OpCode == OpCodes.Call || i.OpCode == OpCodes.Callvirt)
                    && i.Operand is MethodReference called
                    && ForbiddenMembers.Contains(called.FullName))
                .Select(i => $"{m.DeclaringType.FullName}.{m.Name} calls {((MethodReference)i.Operand).Name}"))
            .Distinct()
            .ToList();
    }

    /// <summary>Deliberate violation that proves the scan works.</summary>
    private static DateTime Canary() => DateTime.UtcNow;
}
