using Wfe.Domain.Common;
using Wfe.Domain.Tenants;

namespace Wfe.Application.Tests.Domain;

public sealed class TenantTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 29, 9, 0, 0, TimeSpan.Zero);

    private static Tenant NewTenant() => Tenant.Register(
        Guid.CreateVersion7(),
        CompanyCode.From("acme-insurance"),
        new TenantProfile("Acme Insurance", Industry.Insurance, null, "sa", "Asia/Riyadh", WorkspaceLanguage.ArabicAndEnglish, BrandColor.Default),
        Now);

    [Fact]
    public void Register_NewCompany_IsPendingSandboxAndCannotSignIn()
    {
        var tenant = NewTenant();

        tenant.Status.ShouldBe(TenantStatus.Pending);
        tenant.Environment.ShouldBe(TenantEnvironment.Sandbox);
        tenant.Country.ShouldBe("SA");
        tenant.CanSignIn.ShouldBeFalse();
    }

    [Fact]
    public void Activate_Pending_BecomesActive()
    {
        var tenant = NewTenant();

        tenant.Activate(Now.AddMinutes(5));

        tenant.Status.ShouldBe(TenantStatus.Active);
        tenant.ActivatedAt.ShouldBe(Now.AddMinutes(5));
        tenant.CanSignIn.ShouldBeTrue();
    }

    [Fact]
    public void Activate_Twice_KeepsFirstActivationTime()
    {
        var tenant = NewTenant();
        tenant.Activate(Now);

        tenant.Activate(Now.AddDays(1));

        tenant.ActivatedAt.ShouldBe(Now);
    }

    [Theory]
    [InlineData("ab")]
    [InlineData("-acme")]
    [InlineData("acme-")]
    [InlineData("ac--me")]
    [InlineData("Acme Co")]
    [InlineData("admin")]
    [InlineData("a-very-long-company-code-x")]
    public void CompanyCode_Invalid_IsRejected(string code)
    {
        CompanyCode.IsValid(code).ShouldBeFalse();
        Should.Throw<DomainException>(() => CompanyCode.From(code));
    }

    [Theory]
    [InlineData("acme")]
    [InlineData("acme-insurance-2")]
    public void CompanyCode_Valid_IsAccepted(string code)
    {
        CompanyCode.From(code).Value.ShouldBe(code);
    }

    [Theory]
    [InlineData("#2f5bea", "#2F5BEA")]
    [InlineData("#00AA11", "#00AA11")]
    public void BrandColor_Valid_IsNormalizedToUppercase(string input, string expected)
    {
        BrandColor.From(input).Value.ShouldBe(expected);
    }

    [Theory]
    [InlineData("2F5BEA")]
    [InlineData("#2F5BE")]
    [InlineData("#GGGGGG")]
    public void BrandColor_Invalid_IsRejected(string input)
    {
        Should.Throw<DomainException>(() => BrandColor.From(input));
    }
}
