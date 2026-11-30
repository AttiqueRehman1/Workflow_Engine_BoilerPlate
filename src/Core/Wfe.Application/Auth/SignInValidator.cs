using FluentValidation;
using Wfe.Application.Registration;

namespace Wfe.Application.Auth;

public sealed class SignInValidator : AbstractValidator<SignInCommand>
{
    public const int MaxPasswordLength = 256;

    public SignInValidator()
    {
        RuleFor(c => c.Request).NotNull();

        When(c => c.Request is not null, () =>
        {
            RuleFor(c => c.Request.CompanyCode).ValidCompanyCode();
            RuleFor(c => c.Request.Email).ValidEmail();
            RuleFor(c => c.Request.Password).NotEmpty().WithMessage("Enter your password")
                .MaximumLength(MaxPasswordLength).WithMessage("Enter your password");
        });
    }
}
