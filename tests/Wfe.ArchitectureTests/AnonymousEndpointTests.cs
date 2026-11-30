using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Wfe.Api.Auth;

namespace Wfe.ArchitectureTests;

/// <summary>ADR-017: only the named endpoints are anonymous, and each is rate limited.</summary>
public sealed class AnonymousEndpointTests
{
    private static readonly Type[] Controllers = typeof(Policies).Assembly.GetTypes()
        .Where(t => t is { IsClass: true, IsAbstract: false } && typeof(ControllerBase).IsAssignableFrom(t))
        .ToArray();

    private static IEnumerable<MethodInfo> Actions(Type controller) =>
        controller.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)
            .Where(m => !m.IsSpecialName);

    [Fact]
    public void AnonymousActions_AreExactlyTheNamedList()
    {
        var anonymous = Controllers
            .SelectMany(c => Actions(c)
                .Where(a => a.IsDefined(typeof(AllowAnonymousAttribute), true) || c.IsDefined(typeof(AllowAnonymousAttribute), true))
                .Select(a => $"{c.Name}.{a.Name}"))
            .Order()
            .ToList();

        anonymous.ShouldBe(AnonymousEndpoints.All.Order().ToList());
    }

    [Fact]
    public void AnonymousActions_AreRateLimited()
    {
        var unlimited = Controllers
            .SelectMany(c => Actions(c)
                .Where(a => a.IsDefined(typeof(AllowAnonymousAttribute), true))
                .Where(a => !a.IsDefined(typeof(EnableRateLimitingAttribute), true) && !c.IsDefined(typeof(EnableRateLimitingAttribute), true))
                .Select(a => $"{c.Name}.{a.Name}"))
            .ToList();

        unlimited.ShouldBeEmpty();
    }

    [Fact]
    public void ProtectedActions_NameAPolicy()
    {
        var withoutPolicy = Controllers
            .SelectMany(c => Actions(c)
                .Where(a => !a.IsDefined(typeof(AllowAnonymousAttribute), true))
                .Where(a => !HasPolicy(a) && !HasPolicy(c))
                .Select(a => $"{c.Name}.{a.Name}"))
            .ToList();

        withoutPolicy.ShouldBeEmpty("Every protected endpoint has an explicit [Authorize(Policy = ...)]");
    }

    private static bool HasPolicy(MemberInfo member) =>
        member.GetCustomAttributes<AuthorizeAttribute>(true).Any(a => !string.IsNullOrEmpty(a.Policy));
}
