namespace Wfe.Contracts.V1.Management.AuditLogs;

/// <summary>One recorded management action.</summary>
public sealed record AuditLogEntryResponse
{
    public required Guid Id { get; init; }

    public required DateTimeOffset OccurredAt { get; init; }

    /// <summary>Dotted action name, for example <c>entity-type.created</c>.</summary>
    public required string Action { get; init; }

    public required string TargetType { get; init; }

    public required string TargetId { get; init; }

    public string? ActorId { get; init; }

    public string? ActorName { get; init; }

    /// <summary>JSON of the state before the change; null for creations.</summary>
    public string? Before { get; init; }

    /// <summary>JSON of the state after the change; null for deletions.</summary>
    public string? After { get; init; }

    public string? CorrelationId { get; init; }
}
