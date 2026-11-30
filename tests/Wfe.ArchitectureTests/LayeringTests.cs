using Microsoft.AspNetCore.Mvc;
using NetArchTest.Rules;

namespace Wfe.ArchitectureTests;

public sealed class LayeringTests
{
    [Theory]
    [InlineData("Wfe.Application", "Microsoft.EntityFrameworkCore")]
    [InlineData("Wfe.Application", "Microsoft.AspNetCore")]
    [InlineData("Wfe.Application", "Hangfire")]
    [InlineData("Wfe.Application", "System.Net.Http")]
    [InlineData("Wfe.Engine", "Microsoft.EntityFrameworkCore")]
    [InlineData("Wfe.Engine", "System.Net.Http")]
    [InlineData("Wfe.Engine", "System.IO")]
    [InlineData("Wfe.Engine", "Microsoft.Extensions.Logging")]
    [InlineData("Wfe.Domain", "System.Text.Json")]
    [InlineData("Wfe.Domain", "System.Net.Http")]
    public void CoreAssembly_DoesNotDependOn(string assemblyName, string forbiddenNamespace)
    {
        var result = Types.InAssembly(WfeAssemblies.Load(assemblyName))
            .ShouldNot()
            .HaveDependencyOn(forbiddenNamespace)
            .GetResult();

        (result.FailingTypeNames ?? []).ShouldBeEmpty($"{assemblyName} must not depend on {forbiddenNamespace}");
    }

    [Theory]
    [InlineData("Microsoft.EntityFrameworkCore")]
    [InlineData("Wfe.Infrastructure")]
    public void Controllers_DoNotDependOnPersistence(string forbiddenNamespace)
    {
        var result = Types.InAssembly(WfeAssemblies.Load("Wfe.Api"))
            .That()
            .Inherit(typeof(ControllerBase))
            .ShouldNot()
            .HaveDependencyOn(forbiddenNamespace)
            .GetResult();

        (result.FailingTypeNames ?? []).ShouldBeEmpty("Controllers bind, call a handler and map the result only");
    }

    [Fact]
    public void Controllers_AreSealed()
    {
        var result = Types.InAssembly(WfeAssemblies.Load("Wfe.Api"))
            .That()
            .Inherit(typeof(ControllerBase))
            .Should()
            .BeSealed()
            .GetResult();

        (result.FailingTypeNames ?? []).ShouldBeEmpty();
    }
}
