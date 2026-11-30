using Wfe.Domain.Common;

namespace Wfe.Domain.Outbox;

/// <summary>
/// An outbound effect (email now; webhooks and events from feature 23) written in the same
/// transaction as the state change and delivered later by Wfe.Worker (ADR-005).
/// </summary>
public sealed class OutboxEvent : ITenantOwned
{
    public const int MaxTypeLength = 100;
    public const int MaxErrorLength = 1000;
    public const string ScrubbedPayload = "{}";

    private OutboxEvent()
    {
        Type = string.Empty;
        Payload = ScrubbedPayload;
    }

    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    /// <summary>Dotted type, for example <c>email.company-verification</c>.</summary>
    public string Type { get; private set; }

    /// <summary>JSON payload. Rows carrying secrets are scrubbed once sent.</summary>
    public string Payload { get; private set; }

    public bool ContainsSecrets { get; private set; }

    public OutboxStatus Status { get; private set; }

    public int Attempts { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset NextAttemptAt { get; private set; }

    public DateTimeOffset? ProcessedAt { get; private set; }

    public string? LastError { get; private set; }

    public static OutboxEvent Create(Guid id, string type, string payload, bool containsSecrets, DateTimeOffset now)
    {
        if (id == Guid.Empty)
        {
            throw new DomainException("outbox.id-required", "An outbox event needs an id.");
        }

        if (string.IsNullOrWhiteSpace(type) || type.Length > MaxTypeLength)
        {
            throw new DomainException("outbox.type-invalid", $"The outbox type must be 1 to {MaxTypeLength} characters.");
        }

        var utcNow = now.ToUniversalTime();
        return new OutboxEvent
        {
            Id = id,
            Type = type,
            Payload = string.IsNullOrWhiteSpace(payload) ? ScrubbedPayload : payload,
            ContainsSecrets = containsSecrets,
            Status = OutboxStatus.Pending,
            CreatedAt = utcNow,
            NextAttemptAt = utcNow,
        };
    }

    public void MarkSent(DateTimeOffset now)
    {
        if (Status != OutboxStatus.Pending)
        {
            return;
        }

        Status = OutboxStatus.Sent;
        ProcessedAt = now.ToUniversalTime();
        Attempts++;
        LastError = null;
        if (ContainsSecrets)
        {
            Payload = ScrubbedPayload;
        }
    }

    /// <summary>Records a failed attempt and schedules the next one, or marks the row Dead.</summary>
    public void MarkFailed(DateTimeOffset now, string error, int maxAttempts, TimeSpan retryDelay)
    {
        if (Status != OutboxStatus.Pending)
        {
            return;
        }

        Attempts++;
        LastError = error is { Length: > MaxErrorLength } ? error[..MaxErrorLength] : error;
        var utcNow = now.ToUniversalTime();

        if (Attempts >= maxAttempts)
        {
            Status = OutboxStatus.Dead;
            ProcessedAt = utcNow;
            if (ContainsSecrets)
            {
                Payload = ScrubbedPayload;
            }

            return;
        }

        NextAttemptAt = utcNow + retryDelay;
    }
}
