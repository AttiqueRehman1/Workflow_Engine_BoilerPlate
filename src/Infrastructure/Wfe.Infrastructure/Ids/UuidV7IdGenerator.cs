using Wfe.Application.Abstractions;

namespace Wfe.Infrastructure.Ids;

/// <summary>Time-ordered UUIDv7 ids: sortable and index friendly (persistence.md).</summary>
internal sealed class UuidV7IdGenerator(TimeProvider timeProvider) : IIdGenerator
{
    public Guid NewId() => Guid.CreateVersion7(timeProvider.GetUtcNow());
}
