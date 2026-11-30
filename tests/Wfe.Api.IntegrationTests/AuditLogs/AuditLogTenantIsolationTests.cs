using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Wfe.Api.IntegrationTests.Infrastructure;
using Wfe.Application.Common;
using Wfe.Contracts.Common;
using Wfe.Contracts.V1.Management.AuditLogs;
using Wfe.Domain.Auditing;
using Wfe.Infrastructure.Persistence;

namespace Wfe.Api.IntegrationTests.AuditLogs;

/// <summary>Feature 1 "Done when": one company cannot read another company's data.</summary>
public sealed class AuditLogTenantIsolationTests(PostgresDatabaseFixture database) : IAsyncLifetime
{
    private readonly ApiFactory _factory = new(database);

    public ValueTask InitializeAsync() => ValueTask.CompletedTask;

    public async ValueTask DisposeAsync() => await _factory.DisposeAsync();

    [Fact]
    public async Task ListAuditLogs_AsTenantA_ReturnsNoTenantBEntries()
    {
        var ct = TestContext.Current.CancellationToken;
        var tenantA = Guid.CreateVersion7();
        var tenantB = Guid.CreateVersion7();
        await _factory.SeedAuditEntryAsync(tenantA, "a-1", ct);
        await _factory.SeedAuditEntryAsync(tenantA, "a-2", ct);
        await _factory.SeedAuditEntryAsync(tenantB, "b-1", ct);

        var response = await _factory.CreateClientFor(tenantA).GetAsync(new Uri("/api/v1/manage/audit-logs", UriKind.Relative), ct);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var page = await response.Content.ReadFromJsonAsync<PagedResponse<AuditLogEntryResponse>>(ct);
        page!.Total.ShouldBe(2);
        page.Items.Select(i => i.TargetId).Order().ShouldBe(["a-1", "a-2"]);
    }

    [Fact]
    public async Task DbContextQuery_AsTenantB_SeesOnlyTenantBRows()
    {
        var ct = TestContext.Current.CancellationToken;
        var tenantA = Guid.CreateVersion7();
        var tenantB = Guid.CreateVersion7();
        await _factory.SeedAuditEntryAsync(tenantA, "a-1", ct);
        await _factory.SeedAuditEntryAsync(tenantB, "b-1", ct);

        await using var scope = _factory.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<TenantContext>().Set(tenantB);
        var context = scope.ServiceProvider.GetRequiredService<WfeDbContext>();

        var rows = await context.Set<AuditLogEntry>().Where(e => e.TenantId == tenantA || e.TenantId == tenantB).ToListAsync(ct);

        rows.ShouldHaveSingleItem().TenantId.ShouldBe(tenantB);
    }

    [Fact]
    public async Task DbContextQuery_WithoutTenant_ReturnsNothing()
    {
        var ct = TestContext.Current.CancellationToken;
        await _factory.SeedAuditEntryAsync(Guid.CreateVersion7(), "x-1", ct);

        await using var scope = _factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<WfeDbContext>();

        (await context.Set<AuditLogEntry>().CountAsync(ct)).ShouldBe(0);
    }

    [Fact]
    public async Task SaveChanges_WithoutTenant_IsRejected()
    {
        await using var scope = _factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<WfeDbContext>();
        context.Add(AuditLogEntry.Record(
            Guid.CreateVersion7(),
            DateTimeOffset.UnixEpoch,
            new AuditChange("test.created", "TestItem", "1", null, "{}"),
            new AuditActor(null, null, null)));

        await Should.ThrowAsync<InvalidOperationException>(() => context.SaveChangesAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task SaveChanges_ModifiedAuditEntry_IsRejectedAsAppendOnly()
    {
        var ct = TestContext.Current.CancellationToken;
        var tenant = Guid.CreateVersion7();
        await _factory.SeedAuditEntryAsync(tenant, "a-1", ct);

        await using var scope = _factory.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<TenantContext>().Set(tenant);
        var context = scope.ServiceProvider.GetRequiredService<WfeDbContext>();
        var entry = await context.Set<AuditLogEntry>().SingleAsync(ct);
        context.Remove(entry);

        var ex = await Should.ThrowAsync<InvalidOperationException>(() => context.SaveChangesAsync(ct));
        ex.Message.ShouldContain("append-only");
    }
}
