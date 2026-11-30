using Wfe.Application.Abstractions;

namespace Wfe.Infrastructure.BotCheck;

/// <summary>Accepts every request. Startup validation allows it only in Development and Testing.</summary>
internal sealed class PassThroughBotCheck : IBotCheck
{
    public Task<bool> VerifyAsync(string? token, string action, CancellationToken cancellationToken) => Task.FromResult(true);
}
