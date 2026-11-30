using Wfe.Application.Abstractions;
using Wfe.Application.Common;
using Wfe.Contracts.Common;
using Wfe.Contracts.V1.Management.AuditLogs;

namespace Wfe.Application.Tests.Fakes;

internal sealed class FakeAuditLogQueries : IAuditLogQueries
{
    public PageRequest? LastPage { get; private set; }

    public int Calls { get; private set; }

    public Task<PagedResponse<AuditLogEntryResponse>> ListAsync(PageRequest page, CancellationToken cancellationToken)
    {
        LastPage = page;
        Calls++;
        return Task.FromResult(new PagedResponse<AuditLogEntryResponse>
        {
            Items = [],
            Page = page.Page,
            PageSize = page.PageSize,
            Total = 0,
        });
    }
}
