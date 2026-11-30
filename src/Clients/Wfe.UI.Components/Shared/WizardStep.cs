namespace Wfe.UI.Components.Shared;

/// <summary>One step of a <see cref="WizardStepper"/>: a title and a short description under it.</summary>
public sealed record WizardStep(string Title, string? Description = null);
