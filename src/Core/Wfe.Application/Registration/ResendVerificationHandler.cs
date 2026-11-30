using FluentValidation;
using Wfe.Application.Abstractions;
using Wfe.Application.Common;
using Wfe.Domain.Tenants;

namespace Wfe.Application.Registration;

/// <summary>
/// Revokes earlier verifications and issues a new one, at most once a minute per user.
/// Always succeeds after validation and the bot check, so it never reveals whether the
/// company or email exists (ADR-017).
/// </summary>
public sealed class ResendVerificationHandler(
    IValidator<ResendVerificationCommand> validator,
    IBotCheck botCheck,
    ITenantRepository tenants,
    IEmailVerificationRepository verifications,
    IPortalUserAccounts accounts,
    VerificationEmailIssuer verificationIssuer,
    TenantContext tenantContext,
    IUnitOfWork unitOfWork,
    IClock clock) : ICommandHandler<ResendVerificationCommand, bool>
{
    public const string BotCheckAction = "resend-verification";
    public static readonly TimeSpan Cooldown = TimeSpan.FromSeconds(60);

    public async Task<Result<bool>> HandleAsync(ResendVerificationCommand command, CancellationToken cancellationToken)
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
        if (tenant is not { Status: TenantStatus.Pending })
        {
            return true;
        }

        tenantContext.Set(tenant.Id);

        var user = await accounts.FindByEmailAsync(request.Email.Trim(), cancellationToken);
        if (user is null || user.EmailConfirmed)
        {
            return true;
        }

        var now = clock.UtcNow;
        var lastIssuedAt = await verifications.LastIssuedAtAsync(user.Id, cancellationToken);
        if (lastIssuedAt is { } last && now - last < Cooldown)
        {
            return true;
        }

        foreach (var earlier in await verifications.ListUsableAsync(now, cancellationToken))
        {
            earlier.Revoke(now);
        }

        verificationIssuer.Issue(tenant, user, RegistrationRules.EmailLanguage(request.EmailLanguage));
        await unitOfWork.CommitAsync(cancellationToken);
        return true;
    }
}
