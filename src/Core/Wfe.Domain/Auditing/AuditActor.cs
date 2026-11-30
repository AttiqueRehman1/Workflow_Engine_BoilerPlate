namespace Wfe.Domain.Auditing;

/// <summary>Who made a change, and the request correlation id it belongs to.</summary>
public sealed record AuditActor(string? ActorId, string? ActorName, string? CorrelationId);
