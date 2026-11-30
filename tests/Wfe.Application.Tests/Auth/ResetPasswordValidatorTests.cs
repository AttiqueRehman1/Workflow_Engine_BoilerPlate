using Wfe.Application.Auth;
using Wfe.Contracts.V1.Management.Auth;

namespace Wfe.Application.Tests.Auth;

public sealed class ResetPasswordValidatorTests
{
    private readonly ResetPasswordValidator _validator = new();

    [Theory]
    [InlineData("short1!A")]
    [InlineData("Str0ng!Passw0rd")]
    public void Validate_StrongPassword_IsValid(string password)
    {
        var result = _validator.Validate(Command(password));

        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData("alllowercase1!")]
    [InlineData("NoDigits!!")]
    [InlineData("NoSymbol123")]
    [InlineData("Sh0rt!")]
    public void Validate_WeakPassword_FailsOnNewPassword(string password)
    {
        var result = _validator.Validate(Command(password));

        result.Errors.ShouldContain(e => e.PropertyName == "Request.NewPassword");
    }

    [Fact]
    public void Validate_MissingToken_FailsOnToken()
    {
        var result = _validator.Validate(new ResetPasswordCommand(new ResetPasswordRequest { CompanyCode = "acme", Token = "", NewPassword = "Str0ng!Passw0rd" }));

        result.Errors.ShouldContain(e => e.PropertyName == "Request.Token");
    }

    private static ResetPasswordCommand Command(string password) =>
        new(new ResetPasswordRequest { CompanyCode = "acme", Token = "token", NewPassword = password });
}
