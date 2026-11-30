using FluentValidation;

namespace Wfe.Application.Registration;

public sealed class VerifyEmailValidator : AbstractValidator<VerifyEmailCommand>
{
    public const int MaxTokenLength = 200;

    public VerifyEmailValidator()
    {
        RuleFor(c => c.Request).NotNull();

        When(c => c.Request is not null, () =>
        {
            RuleFor(c => c.Request.CompanyCode).ValidCompanyCode();
            RuleFor(c => c.Request)
                .Must(r => string.IsNullOrEmpty(r.Token) != string.IsNullOrEmpty(r.Code))
                .OverridePropertyName("code")
                .WithMessage("Enter the 6-digit code from the email");
            RuleFor(c => c.Request.Code!)
                .Must(code => code.Length == RegistrationRules.VerificationCodeLength && code.All(char.IsAsciiDigit))
                .When(c => !string.IsNullOrEmpty(c.Request.Code))
                .WithMessage("Enter the 6-digit code from the email");
            RuleFor(c => c.Request.Token!).MaximumLength(MaxTokenLength).When(c => c.Request.Token is not null);
        });
    }
}
