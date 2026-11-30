using Wfe.Application.Abstractions;

namespace Wfe.Api.IntegrationTests.Infrastructure;

/// <summary>A clock the test moves by hand (no sleeping).</summary>
public sealed class TestClock : IClock
{
    private long _ticks = DateTimeOffset.UtcNow.UtcTicks;

    public DateTimeOffset UtcNow => new(Interlocked.Read(ref _ticks), TimeSpan.Zero);

    public void Advance(TimeSpan by) => Interlocked.Add(ref _ticks, by.Ticks);
}
