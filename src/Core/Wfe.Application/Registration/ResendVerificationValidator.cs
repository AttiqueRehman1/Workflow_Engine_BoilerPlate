using FluentValidation;

namespace Wfe.Application.Registration;

public sealed class ResendVerificationValidator : AbstractValidator<ResendVerificationCommand>
{
    public ResendVerificationValidator()
    {
        RuleFor(c => c.Request).NotNull();

        When(c => c.Request is not null, () =>
        {
            RuleFor(c => c.Request.CompanyCode).ValidCompanyCode();
            RuleFor(c => c.Request.Email).ValidEmail();
        });
    }
}
