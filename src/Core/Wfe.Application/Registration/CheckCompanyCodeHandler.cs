using Wfe.Application.Abstractions;
using Wfe.Application.Common;
using Wfe.Contracts.V1.Management.Registration;
using Wfe.Domain.Tenants;

namespace Wfe.Application.Registration;

public sealed class CheckCompanyCodeHandler(ITenantRepository tenants)
    : IQueryHandler<CheckCompanyCodeQuery, CompanyCodeAvailabilityResponse>
{
    public async Task<Result<CompanyCodeAvailabilityResponse>> HandleAsync(CheckCompanyCodeQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);

        var code = query.CompanyCode?.Trim().ToLowerInvariant() ?? string.Empty;
        var available = CompanyCode.IsValid(code) && !await tenants.CodeExistsAsync(code, cancellationToken);

        return new CompanyCodeAvailabilityResponse { CompanyCode = code, Available = available };
    }
}
