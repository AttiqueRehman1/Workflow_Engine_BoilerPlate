using Wfe.Contracts.V1.Management.Company;

namespace Wfe.Application.Company;

/// <summary>
/// The five onboarding steps (design decision D7), in order. Each step reports Done once its
/// feature exists and the company has done it: modules and triggers (feature 7), entities (6),
/// workflows (10) and API keys (5). None of those features exist yet, so every step is open.
/// </summary>
public static class SetupChecklist
{
    public static IReadOnlyList<string> StepKeys { get; } =
        ["create-module", "add-trigger", "define-entity", "design-workflow", "generate-api-key"];

    public static IReadOnlyList<SetupStepResponse> Current() =>
        StepKeys.Select(key => new SetupStepResponse { Key = key, Done = false }).ToList();
}
