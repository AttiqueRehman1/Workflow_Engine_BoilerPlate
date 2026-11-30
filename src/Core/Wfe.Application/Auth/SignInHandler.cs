using FluentValidation;
using Wfe.Application.Abstractions;
using Wfe.Application.Common;
using Wfe.Contracts.V1.Management.Auth;

namespace Wfe.Application.Auth;

/// <summary>
/// Signs a company user in. Wrong email and wrong password give the same error. An unverified
/// (Pending) or suspended company cannot sign in, even with the right password.
/// </summary>
public sealed class SignInHandler(
    IValidator<SignInCommand> validator,
    ITenantRepository tenants,
    IPortalUserAccounts accounts,
    IAccessTokenIssuer tokenIssuer,
    TenantContext tenantContext) : ICommandHandler<SignInCommand, SignInResponse>
{
    public async Task<Result<SignInResponse>> HandleAsync(SignInCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (await validator.ValidateToErrorAsync(command, cancellationToken) is { } invalid)
        {
            return invalid;
        }

        var request = command.Request;
        var tenant = await tenants.FindByCodeAsync(request.CompanyCode.Trim().ToLowerInvariant(), cancellationToken);
        if (tenant is null)
        {
            return Errors.Auth.CompanyNotFound;
        }

        // Sign-in is anonymous: the company code scopes the user lookup.
        tenantContext.Set(tenant.Id);

        var user = await accounts.CheckPasswordAsync(request.Email.Trim(), request.Password, cancellationToken);
        if (user is null)
        {
            return Errors.Auth.InvalidCredentials;
        }

        if (!tenant.CanSignIn)
        {
            return Errors.Auth.CompanyNotVerified;
        }

        var token = tokenIssuer.Issue(user, tenant.Id);
        return new SignInResponse { AccessToken = token.Token, TokenType = "Bearer", ExpiresAt = token.ExpiresAt };
    }
}
