using Wfe.Application.Abstractions;
using Wfe.Application.Common;
using Wfe.Application.Registration;
using Wfe.Contracts.V1.Management.Company;

namespace Wfe.Application.Company;

public sealed class GetCompanyHandler(ITenantContext tenantContext, ITenantRepository tenants)
    : IQueryHandler<GetCompanyQuery, CompanyResponse>
{
    public async Task<Result<CompanyResponse>> HandleAsync(GetCompanyQuery query, CancellationToken cancellationToken)
    {
        if (!tenantContext.IsResolved)
        {
            return Errors.Tenant.Unresolved;
        }

        // Tenants are not tenant-filtered, so the lookup uses the resolved tenant id explicitly.
        var tenant = await tenants.FindAsync(tenantContext.TenantId, cancellationToken);
        if (tenant is null)
        {
            return Errors.Tenant.Unresolved;
        }

        return new CompanyResponse
        {
            Id = tenant.Id,
            Code = tenant.Code,
            Name = tenant.Name,
            Industry = tenant.Industry.ToContract(),
            Size = tenant.Size?.ToContract(),
            Country = tenant.Country,
            TimeZone = tenant.TimeZone,
            DefaultLanguage = tenant.DefaultLanguage.ToContract(),
            BrandColor = tenant.BrandColor,
            Status = tenant.Status.ToContract(),
            Environment = tenant.Environment.ToString(),
            SetupChecklist = SetupChecklist.Current(),
        };
    }
}
