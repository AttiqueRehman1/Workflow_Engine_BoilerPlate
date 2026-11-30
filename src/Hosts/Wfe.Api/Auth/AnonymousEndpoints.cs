namespace Wfe.Api.Auth;

/// <summary>
/// The only controller actions that may be anonymous (ADR-017, ADR-018), as <c>Controller.Action</c>.
/// Each is rate limited per IP. An architecture test fails on any other anonymous action.
/// Adding one needs a new ADR.
/// </summary>
public static class AnonymousEndpoints
{
    public static IReadOnlySet<string> All { get; } = new HashSet<string>(StringComparer.Ordinal)
    {
        "RegistrationController.RegisterAsync",
        "RegistrationController.VerifyEmailAsync",
        "RegistrationController.ResendVerificationAsync",
        "RegistrationController.CheckCompanyCodeAsync",
        "AuthController.SignInAsync",
        "AuthController.RefreshAsync",
        "AuthController.RequestPasswordResetAsync",
        "AuthController.ResetPasswordAsync",
    };
}
