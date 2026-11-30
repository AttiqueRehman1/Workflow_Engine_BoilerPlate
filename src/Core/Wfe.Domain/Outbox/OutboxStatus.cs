namespace Wfe.Domain.Outbox;

/// <summary>Delivery state of an outbox row. Appended only.</summary>
public enum OutboxStatus
{
    Pending = 0,
    Sent = 1,
    Dead = 2,
}
