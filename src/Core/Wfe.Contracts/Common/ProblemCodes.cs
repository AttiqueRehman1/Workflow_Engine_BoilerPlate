namespace Wfe.Contracts.Common;

/// <summary>
/// Error codes returned in the ProblemDetails <c>code</c> field. Codes are part of the
/// public contract: add new ones, never rename or remove them.
/// </summary>
public static class ProblemCodes
{
    public const string Unexpected = "general.unexpected";
    public const string ValidationFailed = "general.validation-failed";
    public const string NotFound = "general.not-found";
    public const string Conflict = "general.conflict";
    public const string Unauthenticated = "auth.unauthenticated";
    public const string Forbidden = "auth.forbidden";
    public const string TenantUnresolved = "tenant.unresolved";
    public const string PagingInvalid = "paging.invalid";
    public const string RateLimitExceeded = "rate-limit.exceeded";
    public const string BotCheckFailed = "bot-check.failed";

    public const string CompanyCodeTaken = "registration.company-code-taken";
    public const string EmailTaken = "registration.email-taken";
    public const string VerificationInvalid = "registration.verification-invalid";

    public const string InvalidCredentials = "auth.invalid-credentials";
    public const string CompanyNotVerified = "auth.company-not-verified";
    public const string CompanyNotFound = "auth.company-not-found";
    public const string InvalidRefreshToken = "auth.invalid-refresh-token";
    public const string SessionEnded = "auth.session-ended";
    public const string SessionNotFound = "auth.session-not-found";
    public const string ResetLinkInvalid = "auth.reset-link-invalid";
}
