using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Wfe.Application.Abstractions;
using Wfe.Application.Common;
using Wfe.Domain.Auditing;

namespace Wfe.Api.IntegrationTests.Infrastructure;

/// <summary>
/// Hosts Wfe.Api against the test database with a test-only signing key. Tests can override
/// services (clock, bot check, email sender) and settings (rate limits, environment).
/// </summary>
public sealed class ApiFactory(
    PostgresDatabaseFixture database,
    Action<IServiceCollection>? services = null,
    IReadOnlyDictionary<string, string>? settings = null,
    string environment = "Development",
    string? connectionString = null) : WebApplicationFactory<ApiAssembly>
{
    public const string Issuer = "wfe-tests";
    public const string Audience = "wfe-api-tests";
    public const string PortalBaseUrl = "https://portal.test/";

    /// <summary>Generated per run; never stored.</summary>
    public static readonly string SigningKey = Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(48));

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(environment);
        builder.UseSetting("Database:ConnectionString", connectionString ?? database.ConnectionString);
        builder.UseSetting("Auth:Issuer", Issuer);
        builder.UseSetting("Auth:Audience", Audience);
        builder.UseSetting("Auth:SigningKey", SigningKey);
        builder.UseSetting("Portal:BaseUrl", PortalBaseUrl);
        builder.UseSetting("RateLimits:Anonymous:PermitLimit", "10000");

        foreach (var (key, value) in settings ?? new Dictionary<string, string>())
        {
            builder.UseSetting(key, value);
        }

        if (services is not null)
        {
            builder.ConfigureTestServices(services);
        }
    }

    public HttpClient CreateClientFor(Guid? tenantId, string userId = "user-1")
    {
        var client = CreateClient();
        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", TestTokens.Create(tenantId, userId));
        return client;
    }

    /// <summary>Writes one audit entry for <paramref name="tenantId"/> through the real writer and unit of work.</summary>
    public async Task<Guid> SeedAuditEntryAsync(Guid tenantId, string targetId, CancellationToken cancellationToken)
    {
        await using var scope = Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<TenantContext>().Set(tenantId);
        scope.ServiceProvider.GetRequiredService<IAuditLog>()
            .Record(new AuditChange("test.created", "TestItem", targetId, null, $"{{\"id\":\"{targetId}\"}}"));
        await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().CommitAsync(cancellationToken);
        return tenantId;
    }
}
