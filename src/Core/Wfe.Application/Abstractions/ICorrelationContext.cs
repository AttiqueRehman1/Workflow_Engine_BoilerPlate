namespace Wfe.Application.Abstractions;

/// <summary>The correlation id of the current request or job, used to link logs and audit rows.</summary>
public interface ICorrelationContext
{
    string? CorrelationId { get; }
}
