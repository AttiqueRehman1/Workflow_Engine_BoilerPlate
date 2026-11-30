using Wfe.Application.AuditLogs;
using Wfe.Application.Common;
using Wfe.Application.Tests.Fakes;
using Wfe.Contracts.Common;

namespace Wfe.Application.Tests.AuditLogs;

public sealed class ListAuditLogsHandlerTests
{
    private readonly TenantContext _tenant = new();
    private readonly FakeAuditLogQueries _queries = new();

    [Fact]
    public async Task HandleAsync_TenantUnresolved_ReturnsTenantUnresolved()
    {
        var handler = new ListAuditLogsHandler(_tenant, _queries);

        var result = await handler.HandleAsync(new ListAuditLogsQuery(1, 50), TestContext.Current.CancellationToken);

        result.IsFailure.ShouldBeTrue();
        result.Error!.Code.ShouldBe(ProblemCodes.TenantUnresolved);
        _queries.Calls.ShouldBe(0);
    }

    [Theory]
    [InlineData(0, 50)]
    [InlineData(1, 0)]
    [InlineData(1, 201)]
    public async Task HandleAsync_InvalidPage_ReturnsPagingInvalid(int page, int pageSize)
    {
        _tenant.Set(Guid.CreateVersion7());
        var handler = new ListAuditLogsHandler(_tenant, _queries);

        var result = await handler.HandleAsync(new ListAuditLogsQuery(page, pageSize), TestContext.Current.CancellationToken);

        result.Error!.Code.ShouldBe(ProblemCodes.PagingInvalid);
        result.Error.Type.ShouldBe(ErrorType.Validation);
        _queries.Calls.ShouldBe(0);
    }

    [Fact]
    public async Task HandleAsync_ValidRequest_QueriesTheRequestedPage()
    {
        _tenant.Set(Guid.CreateVersion7());
        var handler = new ListAuditLogsHandler(_tenant, _queries);

        var result = await handler.HandleAsync(new ListAuditLogsQuery(3, 200), TestContext.Current.CancellationToken);

        result.IsSuccess.ShouldBeTrue();
        _queries.LastPage!.Skip.ShouldBe(400);
        result.Value.PageSize.ShouldBe(200);
    }
}
