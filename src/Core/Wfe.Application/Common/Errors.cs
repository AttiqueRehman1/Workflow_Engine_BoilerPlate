using Wfe.Contracts.Common;

namespace Wfe.Application.Common;

/// <summary>The catalog of expected failures. Codes come from <see cref="ProblemCodes"/>.</summary>
public static class Errors
{
    public static Error Validation(IReadOnlyDictionary<string, string[]> fields) => new(
        ProblemCodes.ValidationFailed,
        "Some fields need your attention.",
        ErrorType.Validation)
    {
        Fields = fields,
    };

    public static class Paging
    {
        public static Error Invalid(int maxPageSize) => new(
            ProblemCodes.PagingInvalid,
            $"Page must be 1 or more and page size must be 1 to {maxPageSize}.",
            ErrorType.Validation)
        {
            Fields = new Dictionary<string, string[]>
            {
                ["page"] = ["Page must be 1 or more."],
                ["pageSize"] = [$"Page size must be 1 to {maxPageSize}."],
            },
        };
    }

    public static class Tenant
    {
        public static readonly Error Unresolved = new(
            ProblemCodes.TenantUnresolved,
            "The request is not linked to a company.",
            ErrorType.Unauthenticated);
    }

    public static class Security
    {
        public static readonly Error BotCheckFailed = new(
            ProblemCodes.BotCheckFailed,
            "We couldn't confirm you're a person. Try again.",
            ErrorType.Forbidden);
    }

    public static class Registration
    {
        public static readonly Error CompanyCodeTaken = new(
            ProblemCodes.CompanyCodeTaken,
            "This company code is already taken. Choose another one.",
            ErrorType.Conflict)
        {
            Fields = new Dictionary<string, string[]> { ["companyCode"] = ["This company code is already taken."] },
        };

        public static readonly Error EmailTaken = new(
            ProblemCodes.EmailTaken,
            "This email is already registered. Sign in instead, or use another email.",
            ErrorType.Conflict)
        {
            Fields = new Dictionary<string, string[]> { ["adminEmail"] = ["This email is already registered."] },
        };

        public static readonly Error VerificationInvalid = new(
            ProblemCodes.VerificationInvalid,
            "This link or code is not valid or has expired. Request a new code.",
            ErrorType.Validation);
    }

    public static class Auth
    {
        public static readonly Error InvalidCredentials = new(
            ProblemCodes.InvalidCredentials,
            "Email or password is incorrect.",
            ErrorType.Unauthenticated);

        public static readonly Error CompanyNotVerified = new(
            ProblemCodes.CompanyNotVerified,
            "Verify your company email before signing in.",
            ErrorType.Forbidden);

        public static readonly Error CompanyNotFound = new(
            ProblemCodes.CompanyNotFound,
            "We couldn't find this company code.",
            ErrorType.NotFound)
        {
            Fields = new Dictionary<string, string[]> { ["companyCode"] = ["We couldn't find this company code."] },
        };
    }
}
