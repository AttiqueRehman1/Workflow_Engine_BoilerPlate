using FluentValidation;
using Wfe.Application.Registration;

namespace Wfe.Application.Auth;

public sealed class RequestPasswordResetValidator : AbstractValidator<RequestPasswordResetCommand>
{
    public RequestPasswordResetValidator()
    {
        RuleFor(c => c.Request).NotNull();

        When(c => c.Request is not null, () =>
        {
            RuleFor(c => c.Request.CompanyCode).ValidCompanyCode();
            RuleFor(c => c.Request.Email).ValidEmail();
        });
    }
}
