using Wfe.Application.Common;

namespace Wfe.Application.Tests.Common;

public sealed class TenantContextTests
{
    [Fact]
    public void IsResolved_BeforeSet_IsFalse()
    {
        var context = new TenantContext();

        context.IsResolved.ShouldBeFalse();
        context.TenantId.ShouldBe(Guid.Empty);
    }

    [Fact]
    public void Set_EmptyId_Throws()
    {
        Should.Throw<ArgumentException>(() => new TenantContext().Set(Guid.Empty));
    }

    [Fact]
    public void Set_SecondDifferentTenant_Throws()
    {
        var context = new TenantContext();
        context.Set(Guid.CreateVersion7());

        Should.Throw<InvalidOperationException>(() => context.Set(Guid.CreateVersion7()));
    }

    [Fact]
    public void Set_SameTenantTwice_KeepsTenant()
    {
        var context = new TenantContext();
        var tenantId = Guid.CreateVersion7();

        context.Set(tenantId);
        context.Set(tenantId);

        context.TenantId.ShouldBe(tenantId);
    }
}
