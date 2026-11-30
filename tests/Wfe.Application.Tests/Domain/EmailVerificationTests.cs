using Wfe.Domain.Common;
using Wfe.Domain.Tenants;

namespace Wfe.Application.Tests.Domain;

public sealed class EmailVerificationTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 29, 9, 0, 0, TimeSpan.Zero);

    private static EmailVerification NewVerification() =>
        EmailVerification.Issue(Guid.CreateVersion7(), Guid.CreateVersion7(), "a@example.test", "tokenhash", "codehash", Now, TimeSpan.FromHours(24));

    [Fact]
    public void Consume_Usable_CannotBeUsedAgain()
    {
        var verification = NewVerification();

        verification.Consume(Now.AddMinutes(1));

        verification.IsUsable(Now.AddMinutes(2)).ShouldBeFalse();
        Should.Throw<DomainException>(() => verification.Consume(Now.AddMinutes(2)));
    }

    [Fact]
    public void IsUsable_AfterExpiry_IsFalse()
    {
        NewVerification().IsUsable(Now.AddHours(24)).ShouldBeFalse();
    }

    [Fact]
    public void RecordFailedAttempt_FifthTime_Revokes()
    {
        var verification = NewVerification();

        for (var i = 0; i < EmailVerification.MaxFailedAttempts - 1; i++)
        {
            verification.RecordFailedAttempt(Now);
        }

        verification.IsUsable(Now).ShouldBeTrue();
        verification.RecordFailedAttempt(Now);
        verification.IsUsable(Now).ShouldBeFalse();
        verification.RevokedAt.ShouldBe(Now);
    }

    [Fact]
    public void Issue_WithoutHashes_Throws()
    {
        Should.Throw<DomainException>(() =>
            EmailVerification.Issue(Guid.CreateVersion7(), Guid.CreateVersion7(), "a@example.test", "", "codehash", Now, TimeSpan.FromHours(1)));
    }
}
