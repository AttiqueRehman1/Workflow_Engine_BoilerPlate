using Model = Wfe.Domain.Tenants;
using V1 = Wfe.Contracts.V1.Management.Registration;

namespace Wfe.Application.Registration;

/// <summary>Hand-written mapping between contract and domain enums. Names match one to one.</summary>
public static class RegistrationMapping
{
    public static Model.Industry ToDomain(this V1.Industry value) => Enum.Parse<Model.Industry>(value.ToString());

    public static Model.CompanySize ToDomain(this V1.CompanySize value) => Enum.Parse<Model.CompanySize>(value.ToString());

    public static Model.WorkspaceLanguage ToDomain(this V1.WorkspaceLanguage value) => Enum.Parse<Model.WorkspaceLanguage>(value.ToString());

    public static V1.Industry ToContract(this Model.Industry value) => Enum.Parse<V1.Industry>(value.ToString());

    public static V1.CompanySize ToContract(this Model.CompanySize value) => Enum.Parse<V1.CompanySize>(value.ToString());

    public static V1.WorkspaceLanguage ToContract(this Model.WorkspaceLanguage value) => Enum.Parse<V1.WorkspaceLanguage>(value.ToString());

    public static V1.CompanyStatus ToContract(this Model.TenantStatus value) => Enum.Parse<V1.CompanyStatus>(value.ToString());
}
