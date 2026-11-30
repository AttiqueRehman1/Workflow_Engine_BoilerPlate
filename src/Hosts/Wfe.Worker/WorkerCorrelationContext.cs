using Wfe.Application.Abstractions;

namespace Wfe.Worker;

/// <summary>Jobs carry the correlation id of the request that scheduled them once jobs exist (feature 22).</summary>
internal sealed class WorkerCorrelationContext : ICorrelationContext
{
    public string? CorrelationId => null;
}
