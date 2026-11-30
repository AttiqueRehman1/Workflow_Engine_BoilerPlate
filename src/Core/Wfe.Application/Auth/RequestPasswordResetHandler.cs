using FluentValidation;
using Wfe.Application.Abstractions;
using Wfe.Application.Common;
using Wfe.Application.Registration;
using Wfe.Domain.Users;

namespace Wfe.Application.Auth;

/// <summary>
/// Revokes earlier reset links and emails a new one, at most once a minute per user. Always
/// succeeds after validation and the bot check, so it never reveals whether the company or email
/// exists (ADR-017). The link works once and expires after 30 minutes.
/// </summary>
public sealed class RequestPasswordResetHandler(
    IValidator<RequestPasswordResetCommand> validator,
    IBotCheck botCheck,
    ITenantRepository tenants,
    IPortalUserAccounts accounts,
    IPasswordResetRepository resets,
    ISecretGenerator secrets,
    ISecretHasher hasher,
    IOutbox outbox,
    IPortalLinks links,
    TenantContext tenantContext,
    IUnitOfWork unitOfWork,
    IIdGenerator ids,
    IClock clock) : ICommandHandler<RequestPasswordResetCommand, bool>
{
    public const string BotCheckAction = "password-reset";
    public const string OutboxType = "email.password-reset";

    public async Task<Result<bool>> HandleAsync(RequestPasswordResetCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (await validator.ValidateToErrorAsync(command, cancellationToken) is { } invalid)
        {
            return invalid;
        }

        var request = command.Request;
        if (!await botCheck.VerifyAsync(request.BotCheckToken, BotCheckAction, cancellationToken))
        {
            return Errors.Security.BotCheckFailed;
        }

        var tenant = await tenants.FindByCodeAsync(request.CompanyCode.Trim().ToLowerInvariant(), cancellationToken);
        if (tenant is not { CanSignIn: true })
        {
            return true;
        }

        tenantContext.Set(tenant.Id);

        var user = await accounts.FindByEmailAsync(request.Email.Trim(), cancellationToken);
        if (user is null)
        {
            return true;
        }

        var now = clock.UtcNow;
        if (await resets.LastIssuedAtAsync(user.Id, cancellationToken) is { } last && now - last < AuthRules.PasswordResetCooldown)
        {
            return true;
        }

        foreach (var earlier in await resets.ListUsableForUserAsync(user.Id, now, cancellationToken))
        {
            earlier.Revoke(now);
        }

        var token = secrets.NewToken();
        var reset = PasswordReset.Issue(
            ids.NewId(),
            user.Id,
            hasher.Hash(token, AuthRules.PasswordResetTokenPurpose),
            now,
            AuthRules.PasswordResetLifetime);
        resets.Add(reset);

        outbox.Enqueue(
            OutboxType,
            new PasswordResetEmailMessage(
                user.Email,
                user.FullName,
                tenant.Name,
                tenant.Code,
                links.PasswordReset(tenant.Code, token),
                RegistrationRules.EmailLanguage(request.EmailLanguage),
                reset.ExpiresAt),
            containsSecrets: true);

        await unitOfWork.CommitAsync(cancellationToken);
        return true;
    }
}
