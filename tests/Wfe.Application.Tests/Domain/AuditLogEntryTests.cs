using Wfe.Domain.Auditing;
using Wfe.Domain.Common;

namespace Wfe.Application.Tests.Domain;

public sealed class AuditLogEntryTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 29, 10, 0, 0, TimeSpan.FromHours(3));
    private static readonly AuditActor Actor = new("user-1", "Admin", "corr-1");

    [Fact]
    public void Record_ValidChange_StoresUtcTimeAndChange()
    {
        var change = new AuditChange("entity-type.created", "EntityType", "endorsement", null, "{\"key\":\"endorsement\"}");

        var entry = AuditLogEntry.Record(Guid.CreateVersion7(), Now, change, Actor);

        entry.OccurredAt.Offset.ShouldBe(TimeSpan.Zero);
        entry.OccurredAt.ShouldBe(Now);
        entry.Action.ShouldBe("entity-type.created");
        entry.ActorId.ShouldBe("user-1");
    }

    [Fact]
    public void Record_EmptyId_ThrowsDomainException()
    {
        var change = new AuditChange("a.b", "T", "1", null, "{}");

        var ex = Should.Throw<DomainException>(() => AuditLogEntry.Record(Guid.Empty, Now, change, Actor));

        ex.Code.ShouldBe("audit.id-required");
    }

    [Fact]
    public void AuditChange_NoBeforeOrAfter_ThrowsDomainException()
    {
        var ex = Should.Throw<DomainException>(() => new AuditChange("a.b", "T", "1", null, null));

        ex.Code.ShouldBe("audit.state-required");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void AuditChange_BlankAction_ThrowsDomainException(string action)
    {
        var ex = Should.Throw<DomainException>(() => new AuditChange(action, "T", "1", null, "{}"));

        ex.Code.ShouldBe("audit.action-invalid");
    }

    [Fact]
    public void Record_LongActorName_IsTruncated()
    {
        var change = new AuditChange("a.b", "T", "1", null, "{}");
        var actor = new AuditActor("u", new string('x', 500), null);

        var entry = AuditLogEntry.Record(Guid.CreateVersion7(), Now, change, actor);

        entry.ActorName!.Length.ShouldBe(AuditLogEntry.MaxActorLength);
    }
}
