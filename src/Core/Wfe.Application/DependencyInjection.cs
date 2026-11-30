using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Wfe.Application.Abstractions;
using Wfe.Application.AuditLogs;
using Wfe.Application.Auth;
using Wfe.Application.Common;
using Wfe.Application.Company;
using Wfe.Application.Registration;
using Wfe.Contracts.Common;
using Wfe.Contracts.V1.Management.AuditLogs;
using Wfe.Contracts.V1.Management.Auth;
using Wfe.Contracts.V1.Management.Company;
using Wfe.Contracts.V1.Management.Registration;

namespace Wfe.Application;

public static class DependencyInjection
{
    /// <summary>Registers the tenant context, validators and every use-case handler.</summary>
    public static IServiceCollection AddWfeApplication(this IServiceCollection services)
    {
        services.AddScoped<TenantContext>();
        services.AddScoped<ITenantContext>(sp => sp.GetRequiredService<TenantContext>());

        services.AddSingleton<IValidator<RegisterCompanyCommand>, RegisterCompanyValidator>();
        services.AddSingleton<IValidator<VerifyEmailCommand>, VerifyEmailValidator>();
        services.AddSingleton<IValidator<ResendVerificationCommand>, ResendVerificationValidator>();
        services.AddSingleton<IValidator<SignInCommand>, SignInValidator>();
        services.AddSingleton<IValidator<RefreshSessionCommand>, RefreshSessionValidator>();
        services.AddSingleton<IValidator<RequestPasswordResetCommand>, RequestPasswordResetValidator>();
        services.AddSingleton<IValidator<ResetPasswordCommand>, ResetPasswordValidator>();

        services.AddScoped<VerificationEmailIssuer>();
        services.AddScoped<SessionTokenIssuer>();

        services.AddScoped<IQueryHandler<ListAuditLogsQuery, PagedResponse<AuditLogEntryResponse>>, ListAuditLogsHandler>();
        services.AddScoped<ICommandHandler<RegisterCompanyCommand, RegisterCompanyResponse>, RegisterCompanyHandler>();
        services.AddScoped<ICommandHandler<VerifyEmailCommand, VerifyEmailResponse>, VerifyEmailHandler>();
        services.AddScoped<ICommandHandler<ResendVerificationCommand, bool>, ResendVerificationHandler>();
        services.AddScoped<IQueryHandler<CheckCompanyCodeQuery, CompanyCodeAvailabilityResponse>, CheckCompanyCodeHandler>();
        services.AddScoped<ICommandHandler<SignInCommand, SignInResponse>, SignInHandler>();
        services.AddScoped<ICommandHandler<RefreshSessionCommand, SignInResponse>, RefreshSessionHandler>();
        services.AddScoped<ICommandHandler<SignOutCommand, bool>, SignOutHandler>();
        services.AddScoped<IQueryHandler<ListSessionsQuery, PagedResponse<SessionResponse>>, ListSessionsHandler>();
        services.AddScoped<ICommandHandler<EndSessionCommand, bool>, EndSessionHandler>();
        services.AddScoped<ICommandHandler<RequestPasswordResetCommand, bool>, RequestPasswordResetHandler>();
        services.AddScoped<ICommandHandler<ResetPasswordCommand, bool>, ResetPasswordHandler>();
        services.AddScoped<IQueryHandler<GetCompanyQuery, CompanyResponse>, GetCompanyHandler>();

        return services;
    }
}
