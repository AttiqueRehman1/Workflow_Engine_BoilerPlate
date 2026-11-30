using System.Text.Json;
using FluentValidation;
using Wfe.Application.Abstractions;
using Wfe.Application.Common;
using Wfe.Contracts.V1.Management.Registration;
using Wfe.Domain.Auditing;
using Wfe.Domain.Tenants;
using Wfe.Domain.Users;

namespace Wfe.Application.Registration;

/// <summary>
/// Creates the company (Pending, Sandbox) and its Company Admin, writes the audit row and
/// queues the verification email, all in one transaction.
/// </summary>
public sealed class RegisterCompanyHandler(
    IValidator<RegisterCompanyCommand> validator,
    IBotCheck botCheck,
    ITenantRepository tenants,
    IPortalUserAccounts accounts,
    VerificationEmailIssuer verificationIssuer,
    TenantContext tenantContext,
    IAuditLog auditLog,
    IUnitOfWork unitOfWork,
    IIdGenerator ids,
    IClock clock) : ICommandHandler<RegisterCompanyCommand, RegisterCompanyResponse>
{
    public const string BotCheckAction = "register";

    public async Task<Result<RegisterCompanyResponse>> HandleAsync(RegisterCompanyCommand command, CancellationToken cancellationToken)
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

        var code = CompanyCode.From(request.CompanyCode);
        if (await tenants.CodeExistsAsync(code.Value, cancellationToken))
        {
            return Errors.Registration.CompanyCodeTaken;
        }

        var tenant = Tenant.Register(ids.NewId(), code, ToProfile(request), clock.UtcNow);
        tenants.Add(tenant);

        // Registration is anonymous: the new company becomes this request's tenant.
        tenantContext.Set(tenant.Id);

        var language = RegistrationRules.EmailLanguage(request.EmailLanguage);
        var admin = new NewPortalUser(
            request.AdminFullName.Trim(),
            request.AdminJobTitle?.Trim(),
            request.AdminEmail.Trim(),
            request.AdminMobile?.Trim(),
            PortalRole.CompanyAdmin,
            language);
        var created = await accounts.CreateAsync(admin, request.Password, cancellationToken);
        if (created.IsFailure)
        {
            return created.Error!;
        }

        var adminSummary = new PortalUserSummary(created.Value, admin.Email, admin.FullName, admin.Role, EmailConfirmed: false);
        var verification = verificationIssuer.Issue(tenant, adminSummary, language);

        auditLog.Record(new AuditChange("company.registered", nameof(Tenant), tenant.Id.ToString(), null, AuditJson(tenant, adminSummary)));

        var duplicate = await unitOfWork.TryCommitAsync(cancellationToken);
        if (duplicate is not null)
        {
            return duplicate == UniqueKeys.TenantCode ? Errors.Registration.CompanyCodeTaken : Errors.Registration.EmailTaken;
        }

        return new RegisterCompanyResponse
        {
            CompanyId = tenant.Id,
            CompanyCode = tenant.Code,
            Status = tenant.Status.ToContract(),
            VerificationExpiresAt = verification.ExpiresAt,
        };
    }

    private static TenantProfile ToProfile(RegisterCompanyRequest request) => new(
        request.CompanyName,
        request.Industry.ToDomain(),
        request.CompanySize?.ToDomain(),
        request.Country.Trim(),
        request.TimeZone.Trim(),
        request.DefaultLanguage.ToDomain(),
        request.BrandColor is null ? BrandColor.Default : BrandColor.From(request.BrandColor));

    /// <summary>Audit snapshot. Never includes the password, token or code.</summary>
    private static string AuditJson(Tenant tenant, PortalUserSummary admin) => JsonSerializer.Serialize(new
    {
        tenant.Code,
        tenant.Name,
        Industry = tenant.Industry.ToString(),
        Size = tenant.Size?.ToString(),
        tenant.Country,
        tenant.TimeZone,
        DefaultLanguage = tenant.DefaultLanguage.ToString(),
        tenant.BrandColor,
        Status = tenant.Status.ToString(),
        Environment = tenant.Environment.ToString(),
        AdminUserId = admin.Id,
        AdminEmail = admin.Email,
    });
}
