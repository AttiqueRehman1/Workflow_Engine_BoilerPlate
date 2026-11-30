namespace Wfe.Application.Registration;

/// <summary>Is a company code free to register? Used by the wizard on blur.</summary>
public sealed record CheckCompanyCodeQuery(string CompanyCode);
