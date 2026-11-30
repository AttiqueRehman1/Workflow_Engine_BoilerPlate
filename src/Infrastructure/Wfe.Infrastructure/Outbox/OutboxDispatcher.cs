using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Wfe.Application.Abstractions;
using Wfe.Application.Common;
using Wfe.Domain.Outbox;
using Wfe.Infrastructure.Persistence;

namespace Wfe.Infrastructure.Outbox;

/// <summary>
/// Delivers due outbox rows, one DI scope per row with that row's tenant set, and marks each
/// Sent, retries it later with backoff, or marks it Dead. Run by Wfe.Worker only.
/// Minimal version for feature 2 (emails, single worker). Feature 23 adds
/// <c>FOR UPDATE SKIP LOCKED</c> claiming, leases, per-instance ordering and webhook delivery.
/// </summary>
public sealed partial class OutboxDispatcher(
    IServiceScopeFactory scopeFactory,
    IOptions<OutboxOptions> options,
    ILogger<OutboxDispatcher> logger)
{
    /// <summary>Delivers one batch. Returns how many rows were processed.</summary>
    public async Task<int> DispatchDueAsync(CancellationToken cancellationToken)
    {
        var due = await LoadDueAsync(cancellationToken);
        foreach (var (id, tenantId) in due)
        {
            await DispatchOneAsync(id, tenantId, cancellationToken);
        }

        return due.Count;
    }

    private async Task<List<(Guid Id, Guid TenantId)>> LoadDueAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<WfeDbContext>();
        var now = scope.ServiceProvider.GetRequiredService<IClock>().UtcNow;

        // Worker dispatcher: reads due rows of every tenant (persistence.md allows this here).
        // Each row is then processed in its own scope with its tenant set.
        var rows = await dbContext.Set<OutboxEvent>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(e => e.Status == OutboxStatus.Pending && e.NextAttemptAt <= now)
            .OrderBy(e => e.CreatedAt)
            .Take(options.Value.BatchSize)
            .Select(e => new { e.Id, e.TenantId })
            .ToListAsync(cancellationToken);

        return rows.Select(r => (r.Id, r.TenantId)).ToList();
    }

    private async Task DispatchOneAsync(Guid id, Guid tenantId, CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var services = scope.ServiceProvider;
        services.GetRequiredService<TenantContext>().Set(tenantId);

        var dbContext = services.GetRequiredService<WfeDbContext>();
        var clock = services.GetRequiredService<IClock>();
        var row = await dbContext.Set<OutboxEvent>().SingleOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (row is not { Status: OutboxStatus.Pending })
        {
            return;
        }

        var handler = services.GetServices<IOutboxMessageHandler>().FirstOrDefault(h => h.Type == row.Type);
        try
        {
            if (handler is null)
            {
                throw new InvalidOperationException($"No outbox handler for type '{row.Type}'.");
            }

            await handler.DeliverAsync(row.Payload, cancellationToken);
            row.MarkSent(clock.UtcNow);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            var delay = TimeSpan.FromMinutes(Math.Min(Math.Pow(2, row.Attempts), 60));
            row.MarkFailed(clock.UtcNow, ex.Message, options.Value.MaxAttempts, delay);
            LogDeliveryFailed(logger, ex, row.Id, row.Type, row.Attempts);
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Outbox delivery failed for {OutboxId} ({Type}), attempt {Attempt}")]
    private static partial void LogDeliveryFailed(ILogger logger, Exception exception, Guid outboxId, string type, int attempt);
}
