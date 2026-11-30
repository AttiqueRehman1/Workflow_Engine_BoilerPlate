using FluentValidation;
using Wfe.Application.Registration;

namespace Wfe.Application.Auth;

public sealed class RefreshSessionValidator : AbstractValidator<RefreshSessionCommand>
{
    public RefreshSessionValidator()
    {
        RuleFor(c => c.Request).NotNull();

        When(c => c.Request is not null, () =>
        {
            RuleFor(c => c.Request.CompanyCode).ValidCompanyCode();
            RuleFor(c => c.Request.RefreshToken).NotEmpty().WithMessage("Send the refresh token")
                .MaximumLength(AuthRules.MaxTokenLength).WithMessage("Send the refresh token");
        });
    }
}
