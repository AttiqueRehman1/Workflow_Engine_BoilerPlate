using Wfe.Domain.Outbox;

namespace Wfe.Application.Tests.Domain;

public sealed class OutboxEventTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 29, 9, 0, 0, TimeSpan.Zero);

    [Fact]
    public void MarkSent_WithSecrets_ScrubsPayload()
    {
        var row = OutboxEvent.Create(Guid.CreateVersion7(), "email.test", "{\"code\":\"123456\"}", containsSecrets: true, Now);

        row.MarkSent(Now.AddSeconds(5));

        row.Status.ShouldBe(OutboxStatus.Sent);
        row.Payload.ShouldBe(OutboxEvent.ScrubbedPayload);
    }

    [Fact]
    public void MarkFailed_BelowMaxAttempts_SchedulesRetry()
    {
        var row = OutboxEvent.Create(Guid.CreateVersion7(), "email.test", "{}", containsSecrets: false, Now);

        row.MarkFailed(Now, "smtp down", maxAttempts: 3, retryDelay: TimeSpan.FromMinutes(2));

        row.Status.ShouldBe(OutboxStatus.Pending);
        row.Attempts.ShouldBe(1);
        row.NextAttemptAt.ShouldBe(Now.AddMinutes(2));
    }

    [Fact]
    public void MarkFailed_AtMaxAttempts_IsDeadAndScrubbed()
    {
        var row = OutboxEvent.Create(Guid.CreateVersion7(), "email.test", "{\"code\":\"1\"}", containsSecrets: true, Now);

        row.MarkFailed(Now, "e1", maxAttempts: 2, retryDelay: TimeSpan.FromMinutes(1));
        row.MarkFailed(Now, "e2", maxAttempts: 2, retryDelay: TimeSpan.FromMinutes(1));

        row.Status.ShouldBe(OutboxStatus.Dead);
        row.Payload.ShouldBe(OutboxEvent.ScrubbedPayload);
        row.LastError.ShouldBe("e2");
    }
}
