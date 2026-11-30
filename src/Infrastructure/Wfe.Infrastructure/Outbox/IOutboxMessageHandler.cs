namespace Wfe.Infrastructure.Outbox;

/// <summary>Delivers one outbox type. Throws when delivery fails so the dispatcher can retry.</summary>
internal interface IOutboxMessageHandler
{
    string Type { get; }

    Task DeliverAsync(string payload, CancellationToken cancellationToken);
}
