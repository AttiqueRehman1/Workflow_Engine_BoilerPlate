using Wfe.Domain.Common;
using Wfe.Domain.Users;

namespace Wfe.Application.Tests.Domain;

public sealed class PortalSessionTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 30, 9, 0, 0, TimeSpan.Zero);
    private static readonly TimeSpan Lifetime = TimeSpan.FromHours(12);
    private static readonly TimeSpan MaxAge = TimeSpan.FromDays(90);

    private static PortalSession NewSession(TimeSpan? lifetime = null, TimeSpan? maxAge = null) =>
        PortalSession.Start(Guid.CreateVersion7(), Guid.CreateVersion7(), "hash-1", false, "Mozilla/5.0", "10.0.0.1", Now, lifetime ?? Lifetime, maxAge ?? MaxAge);

    [Fact]
    public void Start_IsActiveUntilItsIdleLifetimeEnds()
    {
        var session = NewSession();

        session.IsActive(Now.AddHours(11)).ShouldBeTrue();
        session.IsActive(Now.AddHours(12)).ShouldBeFalse();
        session.LastActiveAt.ShouldBe(Now);
    }

    [Fact]
    public void Rotate_KeepsThePreviousHashAndExtendsTheIdleExpiry()
    {
        var session = NewSession();

        session.Rotate("hash-2", Now.AddHours(10), Lifetime);

        session.RefreshTokenHash.ShouldBe("hash-2");
        session.PreviousRefreshTokenHash.ShouldBe("hash-1");
        session.ExpiresAt.ShouldBe(Now.AddHours(22));
        session.LastActiveAt.ShouldBe(Now.AddHours(10));
    }

    [Fact]
    public void Rotate_NeverExtendsPastTheAbsoluteAge()
    {
        var session = NewSession(TimeSpan.FromHours(10), TimeSpan.FromHours(12));

        session.Rotate("hash-2", Now.AddHours(9), TimeSpan.FromHours(10));

        session.ExpiresAt.ShouldBe(Now.AddHours(12));
    }

    [Fact]
    public void Rotate_EndedSession_Throws()
    {
        var session = NewSession();
        session.End(SessionEndReason.SignedOut, Now);

        Should.Throw<DomainException>(() => session.Rotate("hash-2", Now.AddMinutes(1), Lifetime)).Code.ShouldBe("session.not-active");
    }

    [Fact]
    public void Rotate_SameHash_Throws()
    {
        Should.Throw<DomainException>(() => NewSession().Rotate("hash-1", Now, Lifetime));
    }

    [Fact]
    public void End_Twice_KeepsTheFirstReason()
    {
        var session = NewSession();

        session.End(SessionEndReason.EndedByUser, Now);
        session.End(SessionEndReason.PasswordReset, Now.AddMinutes(5));

        session.IsActive(Now).ShouldBeFalse();
        session.EndReason.ShouldBe(SessionEndReason.EndedByUser);
        session.EndedAt.ShouldBe(Now);
    }

    [Fact]
    public void RotatedWithin_OnlyRightAfterARotation()
    {
        var session = NewSession();
        var before = session.RotatedWithin(TimeSpan.FromSeconds(30), Now);

        session.Rotate("hash-2", Now, Lifetime);

        before.ShouldBeFalse();
        session.RotatedWithin(TimeSpan.FromSeconds(30), Now.AddSeconds(29)).ShouldBeTrue();
        session.RotatedWithin(TimeSpan.FromSeconds(30), Now.AddSeconds(30)).ShouldBeFalse();
    }

    [Fact]
    public void Start_LongUserAgent_IsTruncated()
    {
        var session = PortalSession.Start(
            Guid.CreateVersion7(), Guid.CreateVersion7(), "hash", true, new string('x', 400), " ", Now, Lifetime, MaxAge);

        session.UserAgent!.Length.ShouldBe(PortalSession.MaxUserAgentLength);
        session.IpAddress.ShouldBeNull();
    }

    [Fact]
    public void Start_LifetimeLongerThanMaxAge_Throws()
    {
        Should.Throw<DomainException>(() => NewSession(TimeSpan.FromDays(2), TimeSpan.FromDays(1)));
    }
}
