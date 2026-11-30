using System.Text.Json;
using FluentValidation;
using Wfe.Application.Abstractions;
using Wfe.Application.Common;
using Wfe.Contracts.V1.Management.Registration;
using Wfe.Domain.Auditing;
using Wfe.Domain.Tenants;

namespace Wfe.Application.Registration;

/// <summary>
/// Consumes a usable verification that matches the link token or code, activates the company
/// and confirms the admin email in one transaction. Unknown companies, wrong secrets and expired
/// verifications all return the same error. Five wrong codes revoke the verification.
/// </summary>
public sealed class VerifyEmailHandler(
    IValidator<VerifyEmailCommand> validator,
    ITenantRepository tenants,
    IEmailVerificationRepository verifications,
    IPortalUserAccounts accounts,
    ISecretHasher hasher,
    TenantContext tenantContext,
    IAuditLog auditLog,
    IUnitOfWork unitOfWork,
    IClock clock) : ICommandHandler<VerifyEmailCommand, VerifyEmailResponse>
{
    public async Task<Result<VerifyEmailResponse>> HandleAsync(VerifyEmailCommand command, CancellationToken cancellationToken)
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
            return Errors.Registration.VerificationInvalid;
        }

        // Verification is anonymous: the company named in the link scopes every query below.
        tenantContext.Set(tenant.Id);

        if (tenant.Status == TenantStatus.Active)
        {
            // A second click on the same link: the company is already active.
            return Response(tenant);
        }

        var now = clock.UtcNow;
        var usable = await verifications.ListUsableAsync(now, cancellationToken);
        var match = request.Token is { Length: > 0 } token
            ? usable.FirstOrDefault(v => hasher.Matches(token, VerificationEmailIssuer.TokenPurpose, v.TokenHash))
            : MatchCode(usable, request.Code!, now);

        if (match is null)
        {
            // Saves the failed-attempt count of a wrong code.
            await unitOfWork.CommitAsync(cancellationToken);
            return Errors.Registration.VerificationInvalid;
        }

        var before = JsonSerializer.Serialize(new { Status = tenant.Status.ToString() });
        match.Consume(now);
        tenant.Activate(now);
        await accounts.ConfirmEmailAsync(match.PortalUserId, cancellationToken);
        auditLog.Record(new AuditChange(
            "company.activated",
            nameof(Tenant),
            tenant.Id.ToString(),
            before,
            JsonSerializer.Serialize(new { Status = tenant.Status.ToString(), VerifiedEmail = match.Email })));

        await unitOfWork.CommitAsync(cancellationToken);
        return Response(tenant);
    }

    /// <summary>Codes are checked against the newest usable verification only; a miss counts as a failed attempt.</summary>
    private EmailVerification? MatchCode(IReadOnlyList<EmailVerification> usable, string code, DateTimeOffset now)
    {
        if (usable.Count == 0)
        {
            return null;
        }

        var latest = usable[0];
        if (hasher.Matches(code, VerificationEmailIssuer.CodePurpose(latest.Id), latest.CodeHash))
        {
            return latest;
        }

        latest.RecordFailedAttempt(now);
        return null;
    }

    private static VerifyEmailResponse Response(Tenant tenant) => new()
    {
        CompanyCode = tenant.Code,
        Status = tenant.Status.ToContract(),
    };
}
