using FluentValidation;
using Wfe.Domain.Tenants;

namespace Wfe.Application.Registration;

public sealed class RegisterCompanyValidator : AbstractValidator<RegisterCompanyCommand>
{
    public RegisterCompanyValidator()
    {
        RuleFor(c => c.Request).NotNull();

        When(c => c.Request is not null, () =>
        {
            RuleFor(c => c.Request.CompanyName).NotEmpty().WithMessage("Enter the company name")
                .MaximumLength(Tenant.MaxNameLength).WithMessage($"Use at most {Tenant.MaxNameLength} characters");
            RuleFor(c => c.Request.Industry).IsInEnum().WithMessage("Choose an industry");
            RuleFor(c => c.Request.CompanySize).IsInEnum().WithMessage("Choose a company size");
            RuleFor(c => c.Request.Country).Must(RegistrationRules.IsCountry).WithMessage("Choose a country");
            RuleFor(c => c.Request.TimeZone).Must(RegistrationRules.IsIanaTimeZone).WithMessage("Choose a time zone");
            RuleFor(c => c.Request.DefaultLanguage).IsInEnum().WithMessage("Choose a language");
            RuleFor(c => c.Request.CompanyCode).ValidCompanyCode();
            RuleFor(c => c.Request.BrandColor!).Must(BrandColor.IsValid).When(c => c.Request.BrandColor is not null)
                .WithMessage("Enter a colour as #RRGGBB");

            RuleFor(c => c.Request.AdminFullName).NotEmpty().WithMessage("Enter your full name")
                .MaximumLength(RegistrationRules.MaxPersonNameLength).WithMessage($"Use at most {RegistrationRules.MaxPersonNameLength} characters");
            RuleFor(c => c.Request.AdminJobTitle).MaximumLength(RegistrationRules.MaxJobTitleLength)
                .WithMessage($"Use at most {RegistrationRules.MaxJobTitleLength} characters");
            RuleFor(c => c.Request.AdminEmail).ValidEmail();
            RuleFor(c => c.Request.AdminMobile).MaximumLength(RegistrationRules.MaxMobileLength)
                .WithMessage("Enter a valid mobile number");
            RuleFor(c => c.Request.Password).Must(RegistrationRules.IsStrongPassword)
                .WithMessage($"Use at least {RegistrationRules.MinPasswordLength} characters with a capital letter, a number and a symbol");
            RuleFor(c => c.Request.AcceptTerms).Equal(true).WithMessage("Accept the terms to continue");
        });
    }
}
