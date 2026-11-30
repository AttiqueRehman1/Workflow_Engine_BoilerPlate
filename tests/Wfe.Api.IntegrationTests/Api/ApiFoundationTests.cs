using System.Net;
using System.Text.Json;
using Wfe.Api.IntegrationTests.Infrastructure;
using Wfe.Contracts.Common;

namespace Wfe.Api.IntegrationTests.Api;

/// <summary>Authentication, tenant resolution, the error format, correlation and OpenAPI.</summary>
public sealed class ApiFoundationTests(PostgresDatabaseFixture database) : IAsyncLifetime
{
    private static readonly Uri AuditLogs = new("/api/v1/manage/audit-logs", UriKind.Relative);
    private readonly ApiFactory _factory = new(database);

    public ValueTask InitializeAsync() => ValueTask.CompletedTask;

    public async ValueTask DisposeAsync() => await _factory.DisposeAsync();

    [Fact]
    public async Task ManageEndpoint_WithoutToken_Returns401WithCode()
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await _factory.CreateClient().GetAsync(AuditLogs, ct);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        (await ProblemJson.ReadCodeAsync(response, ct)).ShouldBe(ProblemCodes.Unauthenticated);
    }

    [Fact]
    public async Task ManageEndpoint_TokenSignedWithOtherKey_Returns401()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new("Bearer",
            TestTokens.Create(Guid.CreateVersion7(), "intruder", Convert.ToBase64String(new byte[48])));

        var response = await client.GetAsync(AuditLogs, ct);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ManageEndpoint_TokenWithoutTenant_Returns401TenantUnresolved()
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await _factory.CreateClientFor(tenantId: null).GetAsync(AuditLogs, ct);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        (await ProblemJson.ReadCodeAsync(response, ct)).ShouldBe(ProblemCodes.TenantUnresolved);
    }

    [Fact]
    public async Task ListAuditLogs_PageSizeAbove200_Returns400PagingInvalid()
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await _factory.CreateClientFor(Guid.CreateVersion7())
            .GetAsync(new Uri("/api/v1/manage/audit-logs?pageSize=201", UriKind.Relative), ct);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await ProblemJson.ReadCodeAsync(response, ct)).ShouldBe(ProblemCodes.PagingInvalid);
    }

    [Fact]
    public async Task UnknownRoute_Returns404ProblemWithCode()
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await _factory.CreateClientFor(Guid.CreateVersion7())
            .GetAsync(new Uri("/api/v1/manage/does-not-exist", UriKind.Relative), ct);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        (await ProblemJson.ReadCodeAsync(response, ct)).ShouldBe(ProblemCodes.NotFound);
    }

    [Fact]
    public async Task Request_WithCorrelationId_EchoesIt()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Correlation-Id", "test-corr-123");

        var response = await client.GetAsync(AuditLogs, ct);

        response.Headers.GetValues("X-Correlation-Id").ShouldHaveSingleItem().ShouldBe("test-corr-123");
    }

    [Fact]
    public async Task HealthLive_IsAnonymous()
    {
        var response = await _factory.CreateClient()
            .GetAsync(new Uri("/health/live", UriKind.Relative), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Theory]
    [InlineData("manage", "/api/v1/manage/audit-logs")]
    [InlineData("runtime", null)]
    [InlineData("platform", null)]
    public async Task OpenApiDocument_PerSurface_ContainsOnlyItsRoutes(string surface, string? expectedPath)
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await _factory.CreateClient().GetAsync(new Uri($"/openapi/{surface}.json", UriKind.Relative), ct);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
        var paths = document.RootElement.GetProperty("paths").EnumerateObject().Select(p => p.Name).ToList();
        paths.ShouldAllBe(p => p.StartsWith($"/api/v1/{surface}/", StringComparison.Ordinal));
        if (expectedPath is not null)
        {
            paths.ShouldContain(expectedPath);
        }
    }
}
