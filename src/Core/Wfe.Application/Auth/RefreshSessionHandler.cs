using FluentValidation;
using Wfe.Application.Abstractions;
using Wfe.Application.Common;
using Wfe.Contracts.V1.Management.Auth;
using Wfe.Domain.Users;

namespace Wfe.Application.Auth;

/// <summary>
/// Exchanges a refresh token for new tokens and rotates it (ADR-014, ADR-018). Every failure gives
/// the same error. An old token presented again ends the whole session, because it may be stolen,
/// unless the session rotated within the last 30 seconds (another tab of the same browser that
/// lost the race; it reads the newer token from storage and tries again).
/// </summary>
public sealed class RefreshSessionHandler(
    IValidator<RefreshSessionCommand> validator,
    ITenantRepository tenants,
    IPortalUserAccounts accounts,
    IPortalSessionRepository sessions,
    SessionTokenIssuer tokens,
    TenantContext tenantContext,
    IUnitOfWork unitOfWork,
    IClock clock) : ICommandHandler<RefreshSessionCommand, SignInResponse>
{
    public async Task<Result<SignInResponse>> HandleAsync(RefreshSessionCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (await validator.ValidateToErrorAsync(command, cancellationToken) is { } invalid)
        {
            return invalid;
        }

        var request = command.Request;
        var tenant = await tenants.FindByCodeAsync(request.CompanyCode.Trim().ToLowerInvariant(), cancellationToken);
        if (tenant is not { CanSignIn: true })
        {
            return Errors.Auth.InvalidRefreshToken;
        }

        // Refresh is anonymous (the access token may have expired): the company code scopes the lookup.
        tenantContext.Set(tenant.Id);

        var now = clock.UtcNow;
        var hash = tokens.HashRefreshToken(request.RefreshToken);
        var session = await sessions.FindByRefreshTokenHashAsync(hash, cancellationToken);
        if (session is null)
        {
            return Errors.Auth.InvalidRefreshToken;
        }

        if (!string.Equals(session.RefreshTokenHash, hash, StringComparison.Ordinal))
        {
            if (!session.RotatedWithin(AuthRules.RefreshReuseGrace, now))
            {
                session.End(SessionEndReason.TokenReuse, now);
                await unitOfWork.CommitIfUnchangedAsync(cancellationToken);
            }

            return Errors.Auth.InvalidRefreshToken;
        }

        if (!session.IsActive(now))
        {
            return Errors.Auth.InvalidRefreshToken;
        }

        var user = await accounts.FindByIdAsync(session.PortalUserId, cancellationToken);
        if (user is null)
        {
            return Errors.Auth.InvalidRefreshToken;
        }

        var refreshToken = tokens.CreateRefreshToken();
        session.Rotate(refreshToken.Hash, now, AuthRules.SessionLifetime(session.IsPersistent));

        // A concurrent refresh of the same token won: this token is now the previous one.
        if (!await unitOfWork.CommitIfUnchangedAsync(cancellationToken))
        {
            return Errors.Auth.InvalidRefreshToken;
        }

        return tokens.Respond(tenant, user, session, refreshToken.Token);
    }
}
