using FluentValidation;
using Wfe.Application.Abstractions;
using Wfe.Application.Common;
using Wfe.Contracts.V1.Management.Auth;
using Wfe.Domain.Users;

namespace Wfe.Application.Auth;

/// <summary>
/// Signs a company user in and starts a session. Wrong email, wrong password and a locked-out
/// account all give the same error, so the response never reveals whether an email exists
/// (ADR-017). An unverified (Pending) or suspended company cannot sign in, even with the right
/// password. Five wrong passwords in a row lock the account for 15 minutes.
/// </summary>
public sealed class SignInHandler(
    IValidator<SignInCommand> validator,
    ITenantRepository tenants,
    IPortalUserAccounts accounts,
    IPortalSessionRepository sessions,
    SessionTokenIssuer tokens,
    TenantContext tenantContext,
    IUnitOfWork unitOfWork,
    IIdGenerator ids,
    IClock clock) : ICommandHandler<SignInCommand, SignInResponse>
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

        var check = await accounts.CheckPasswordAsync(request.Email.Trim(), request.Password, cancellationToken);
        if (!check.Succeeded)
        {
            // Saves the failed-attempt count. Losing one count to a concurrent attempt is harmless.
            await unitOfWork.CommitIfUnchangedAsync(cancellationToken);
            return Errors.Auth.InvalidCredentials;
        }

        if (!tenant.CanSignIn)
        {
            await unitOfWork.CommitIfUnchangedAsync(cancellationToken);
            return Errors.Auth.CompanyNotVerified;
        }

        var user = check.User!;
        var persistent = request.RememberMe ?? true;
        var refreshToken = tokens.CreateRefreshToken();
        var session = PortalSession.Start(
            ids.NewId(),
            user.Id,
            refreshToken.Hash,
            persistent,
            command.Client.UserAgent,
            command.Client.IpAddress,
            clock.UtcNow,
            AuthRules.SessionLifetime(persistent),
            AuthRules.MaxSessionAge);
        sessions.Add(session);

        if (!await unitOfWork.CommitIfUnchangedAsync(cancellationToken))
        {
            return Errors.Concurrency.Conflict;
        }

        return tokens.Respond(tenant, user, session, refreshToken.Token);
    }
}
