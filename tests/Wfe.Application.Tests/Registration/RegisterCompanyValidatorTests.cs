using Wfe.Application.Common;
using Wfe.Application.Registration;
using Wfe.Contracts.V1.Management.Registration;

namespace Wfe.Application.Tests.Registration;

public sealed class RegisterCompanyValidatorTests
{
    private static RegisterCompanyRequest Valid() => new()
    {
        CompanyName = "Acme Insurance",
        Industry = Industry.Insurance,
        Country = "SA",
        TimeZone = "Asia/Riyadh",
        CompanyCode = "acme-insurance",
        AdminFullName = "Sara Admin",
        AdminEmail = "sara@acme.example",
        Password = "Str0ng!Passw0rd",
        AcceptTerms = true,
    };

    private static async Task<IReadOnlyCollection<string>> FieldsAsync(RegisterCompanyRequest request)
    {
        var error = await new RegisterCompanyValidator().ValidateToErrorAsync(new RegisterCompanyCommand(request), TestContext.Current.CancellationToken);
        return error?.Fields?.Keys.ToList() ?? [];
    }

    [Fact]
    public async Task Validate_ValidRequest_HasNoErrors()
    {
        (await FieldsAsync(Valid())).ShouldBeEmpty();
    }

    [Theory]
    [InlineData("short1!")]
    [InlineData("nouppercase1!")]
    [InlineData("NoNumber!!")]
    [InlineData("NoSymbol123")]
    public async Task Validate_WeakPassword_FlagsPassword(string password)
    {
        (await FieldsAsync(Valid() with { Password = password })).ShouldBe(["password"]);
    }

    [Fact]
    public async Task Validate_TermsNotAccepted_FlagsAcceptTerms()
    {
        (await FieldsAsync(Valid() with { AcceptTerms = false })).ShouldBe(["acceptTerms"]);
    }

    [Theory]
    [InlineData("Riyadh")]
    [InlineData("Not/AZone")]
    public async Task Validate_UnknownTimeZone_FlagsTimeZone(string timeZone)
    {
        (await FieldsAsync(Valid() with { TimeZone = timeZone })).ShouldBe(["timeZone"]);
    }
}
