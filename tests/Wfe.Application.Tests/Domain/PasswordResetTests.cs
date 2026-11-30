using Wfe.Domain.Common;
using Wfe.Domain.Users;

namespace Wfe.Application.Tests.Domain;

public sealed class PasswordResetTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 30, 9, 0, 0, TimeSpan.Zero);

    private static PasswordReset NewReset() =>
        PasswordReset.Issue(Guid.CreateVersion7(), Guid.CreateVersion7(), "tokenhash", Now, TimeSpan.FromMinutes(30));

    [Fact]
    public void Consume_Usable_CannotBeUsedAgain()
    {
        var reset = NewReset();

        reset.Consume(Now.AddMinutes(1));

        reset.IsUsable(Now.AddMinutes(2)).ShouldBeFalse();
        Should.Throw<DomainException>(() => reset.Consume(Now.AddMinutes(2))).Code.ShouldBe("password-reset.not-usable");
    }

    [Fact]
    public void IsUsable_AfterExpiry_IsFalse()
    {
        NewReset().IsUsable(Now.AddMinutes(30)).ShouldBeFalse();
    }

    [Fact]
    public void Revoke_Usable_StopsIt()
    {
        var reset = NewReset();

        reset.Revoke(Now);

        reset.IsUsable(Now).ShouldBeFalse();
        reset.RevokedAt.ShouldBe(Now);
    }

    [Fact]
    public void Issue_WithoutHash_Throws()
    {
        Should.Throw<DomainException>(() =>
            PasswordReset.Issue(Guid.CreateVersion7(), Guid.CreateVersion7(), " ", Now, TimeSpan.FromMinutes(30)));
    }
}
