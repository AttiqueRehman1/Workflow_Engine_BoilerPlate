using System.Text.Json;
using FluentValidation;
using Wfe.Application.Abstractions;
using Wfe.Application.Common;
using Wfe.Domain.Auditing;
using Wfe.Domain.Users;

namespace Wfe.Application.Auth;

/// <summary>
/// Consumes a usable reset link, sets the new password, clears the lockout and ends every
/// session of the user, in one transaction. Unknown companies, wrong tokens and used or expired
/// links all return the same error.
/// </summary>
public sealed class ResetPasswordHandler(
    IValidator<ResetPasswordCommand> validator,
    ITenantRepository tenants,
    IPasswordResetRepository resets,
    IPortalSessionRepository sessions,
    IPortalUserAccounts accounts,
    ISecretHasher hasher,
    TenantContext tenantContext,
    IAuditLog auditLog,
    IUnitOfWork unitOfWork,
    IClock clock) : ICommandHandler<ResetPasswordCommand, bool>
{
    public async Task<Result<bool>> HandleAsync(ResetPasswordCommand command, CancellationToken cancellationToken)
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
            return Errors.Auth.ResetLinkInvalid;
        }

        // Reset is anonymous: the company named in the link scopes every query below.
        tenantContext.Set(tenant.Id);

        var now = clock.UtcNow;
        var reset = await resets.FindUsableByTokenHashAsync(
            hasher.Hash(request.Token, AuthRules.PasswordResetTokenPurpose),
            now,
            cancellationToken);
        if (reset is null)
        {
            return Errors.Auth.ResetLinkInvalid;
        }

        var changed = await accounts.SetPasswordAsync(reset.PortalUserId, request.NewPassword, cancellationToken);
        if (changed.IsFailure)
        {
            return changed.Error!;
        }

        reset.Consume(now);
        var ended = await sessions.ListActiveForUserAsync(reset.PortalUserId, now, cancellationToken);
        foreach (var session in ended)
        {
            session.End(SessionEndReason.PasswordReset, now);
        }

        auditLog.Record(new AuditChange(
            "user.password-reset",
            "PortalUser",
            reset.PortalUserId.ToString(),
            null,
            JsonSerializer.Serialize(new { PasswordChanged = true, SessionsEnded = ended.Count })));

        // Two clicks on the same link at once: only one of them may use it.
        if (!await unitOfWork.CommitIfUnchangedAsync(cancellationToken))
        {
            return Errors.Auth.ResetLinkInvalid;
        }

        return true;
    }
}
