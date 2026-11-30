using System.Text.Json;
using Wfe.Application.Abstractions;
using Wfe.Domain.Outbox;
using Wfe.Infrastructure.Persistence;

namespace Wfe.Infrastructure.Outbox;

/// <summary>Adds an outbox row to the current DbContext. It never calls SaveChanges.</summary>
internal sealed class OutboxWriter(WfeDbContext dbContext, IIdGenerator ids, IClock clock) : IOutbox
{
    internal static readonly JsonSerializerOptions PayloadJson = new(JsonSerializerDefaults.Web);

    public void Enqueue<TPayload>(string type, TPayload payload, bool containsSecrets)
        where TPayload : class
    {
        var json = JsonSerializer.Serialize(payload, PayloadJson);
        dbContext.Set<OutboxEvent>().Add(OutboxEvent.Create(ids.NewId(), type, json, containsSecrets, clock.UtcNow));
    }
}
