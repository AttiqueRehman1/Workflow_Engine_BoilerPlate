using Wfe.Application.Abstractions;

namespace Wfe.Api.IntegrationTests.Infrastructure;

/// <summary>A bot check that fails every request.</summary>
public sealed class RejectingBotCheck : IBotCheck
{
    public Task<bool> VerifyAsync(string? token, string action, CancellationToken cancellationToken) => Task.FromResult(false);
}
