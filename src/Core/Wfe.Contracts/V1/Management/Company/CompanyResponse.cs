using Wfe.Contracts.V1.Management.Registration;

namespace Wfe.Contracts.V1.Management.Company;

/// <summary>The caller's company profile and its setup checklist.</summary>
public sealed record CompanyResponse
{
    public required Guid Id { get; init; }

    public required string Code { get; init; }

    public required string Name { get; init; }

    public required Industry Industry { get; init; }

    public CompanySize? Size { get; init; }

    public required string Country { get; init; }

    public required string TimeZone { get; init; }

    public required WorkspaceLanguage DefaultLanguage { get; init; }

    public required string BrandColor { get; init; }

    public required CompanyStatus Status { get; init; }

    /// <summary><c>Sandbox</c> or <c>Live</c>.</summary>
    public required string Environment { get; init; }

    public required IReadOnlyList<SetupStepResponse> SetupChecklist { get; init; }
}
