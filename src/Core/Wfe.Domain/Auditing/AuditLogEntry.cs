using Wfe.Domain.Common;

namespace Wfe.Domain.Auditing;

/// <summary>
/// One management action (configuration change) with its before and after state.
/// Append-only: written once, never updated or deleted.
/// </summary>
public sealed class AuditLogEntry : ITenantOwned, IAppendOnly
{
    public const int MaxActionLength = 100;
    public const int MaxTargetTypeLength = 100;
    public const int MaxTargetIdLength = 200;
    public const int MaxActorLength = 200;
    public const int MaxCorrelationIdLength = 100;

    private AuditLogEntry()
    {
        Action = string.Empty;
        TargetType = string.Empty;
        TargetId = string.Empty;
    }

    private AuditLogEntry(Guid id, DateTimeOffset occurredAt, AuditChange change, AuditActor actor)
    {
        Id = id;
        OccurredAt = occurredAt;
        Action = change.Action;
        TargetType = change.TargetType;
        TargetId = change.TargetId;
        Before = change.Before;
        After = change.After;
        ActorId = Truncate(actor.ActorId, MaxActorLength);
        ActorName = Truncate(actor.ActorName, MaxActorLength);
        CorrelationId = Truncate(actor.CorrelationId, MaxCorrelationIdLength);
    }

    public Guid Id { get; private set; }

    /// <summary>Set by persistence from the current tenant context on insert.</summary>
    public Guid TenantId { get; private set; }

    public DateTimeOffset OccurredAt { get; private set; }

    /// <summary>Dotted action name, for example <c>entity-type.created</c>.</summary>
    public string Action { get; private set; }

    /// <summary>The kind of configuration item changed, for example <c>EntityType</c>.</summary>
    public string TargetType { get; private set; }

    public string TargetId { get; private set; }

    public string? ActorId { get; private set; }

    public string? ActorName { get; private set; }

    /// <summary>JSON of the state before the change; null for creations.</summary>
    public string? Before { get; private set; }

    /// <summary>JSON of the state after the change; null for deletions.</summary>
    public string? After { get; private set; }

    public string? CorrelationId { get; private set; }

    public static AuditLogEntry Record(Guid id, DateTimeOffset occurredAt, AuditChange change, AuditActor actor)
    {
        ArgumentNullException.ThrowIfNull(change);
        ArgumentNullException.ThrowIfNull(actor);

        if (id == Guid.Empty)
        {
            throw new DomainException("audit.id-required", "An audit entry needs an id.");
        }

        return new AuditLogEntry(id, occurredAt.ToUniversalTime(), change, actor);
    }

    private static string? Truncate(string? value, int maxLength) =>
        value is null || value.Length <= maxLength ? value : value[..maxLength];
}
