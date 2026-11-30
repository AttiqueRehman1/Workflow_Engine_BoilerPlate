namespace Wfe.Contracts.V1.Management.Company;

/// <summary>
/// One onboarding step. Keys: <c>create-module</c>, <c>add-trigger</c>, <c>define-entity</c>,
/// <c>design-workflow</c>, <c>generate-api-key</c>. New keys may be added.
/// </summary>
public sealed record SetupStepResponse
{
    public required string Key { get; init; }

    public required bool Done { get; init; }
}
