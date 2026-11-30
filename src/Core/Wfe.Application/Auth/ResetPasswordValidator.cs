using FluentValidation;
using Wfe.Application.Registration;

namespace Wfe.Application.Auth;

public sealed class ResetPasswordValidator : AbstractValidator<ResetPasswordCommand>
{
    public const int MaxPasswordLength = 256;

    public ResetPasswordValidator()
    {
        RuleFor(c => c.Request).NotNull();

        When(c => c.Request is not null, () =>
        {
            RuleFor(c => c.Request.CompanyCode).ValidCompanyCode();
            RuleFor(c => c.Request.Token).NotEmpty().WithMessage("Open the link from the email")
                .MaximumLength(AuthRules.MaxTokenLength).WithMessage("Open the link from the email");
            RuleFor(c => c.Request.NewPassword)
                .Must(RegistrationRules.IsStrongPassword)
                .WithMessage($"Use at least {RegistrationRules.MinPasswordLength} characters with a capital letter, a number and a symbol")
                .MaximumLength(MaxPasswordLength)
                .WithMessage($"Use at most {MaxPasswordLength} characters");
        });
    }
}
