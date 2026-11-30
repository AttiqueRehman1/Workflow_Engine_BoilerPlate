using Wfe.Application.Common;

namespace Wfe.Application.Tests.Common;

public sealed class PageRequestTests
{
    [Fact]
    public void Create_MaxPageSize_Succeeds()
    {
        var result = PageRequest.Create(1, PageRequest.MaxPageSize);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Skip.ShouldBe(0);
    }

    [Fact]
    public void Create_AboveMaxPageSize_ReturnsFieldErrors()
    {
        var result = PageRequest.Create(1, PageRequest.MaxPageSize + 1);

        result.Error!.Fields!.Keys.ShouldContain("pageSize");
    }

    [Fact]
    public void Value_OnFailedResult_Throws()
    {
        var result = PageRequest.Create(0, 10);

        Should.Throw<InvalidOperationException>(() => _ = result.Value);
    }
}
