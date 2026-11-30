using Microsoft.Extensions.Options;
using Wfe.Infrastructure.Outbox;

namespace Wfe.Worker;

/// <summary>
/// Polls the outbox and delivers due rows (ADR-005, ADR-006). Each batch runs to completion;
/// shutdown cancels between rows, so no row is left half-processed.
/// </summary>
internal sealed partial class OutboxDispatcherService(
    OutboxDispatcher dispatcher,
    IOptions<OutboxOptions> options,
    ILogger<OutboxDispatcherService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var idleDelay = TimeSpan.FromSeconds(options.Value.PollSeconds);

        while (!stoppingToken.IsCancellationRequested)
        {
            var processed = 0;
            try
            {
                processed = await dispatcher.DispatchDueAsync(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                LogBatchFailed(logger, ex);
            }

            if (processed < options.Value.BatchSize)
            {
                await Task.Delay(idleDelay, stoppingToken).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
            }
        }
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Outbox batch failed; retrying after the poll interval")]
    private static partial void LogBatchFailed(ILogger logger, Exception exception);
}
