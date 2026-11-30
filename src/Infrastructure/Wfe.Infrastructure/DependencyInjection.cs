using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Wfe.Application.Abstractions;
using Wfe.Application.Auth;
using Wfe.Application.Registration;
using Wfe.Infrastructure.Auditing;
using Wfe.Infrastructure.BotCheck;
using Wfe.Infrastructure.Email;
using Wfe.Infrastructure.Identity;
using Wfe.Infrastructure.Ids;
using Wfe.Infrastructure.Links;
using Wfe.Infrastructure.Outbox;
using Wfe.Infrastructure.Persistence;
using Wfe.Infrastructure.Persistence.Interceptors;
using Wfe.Infrastructure.Persistence.Repositories;
using Wfe.Infrastructure.Security;
using Wfe.Infrastructure.Time;

namespace Wfe.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Registers persistence, identity, auditing, outbox, email, bot check, clock and ids.
    /// Hosts call this; they never create infrastructure classes themselves. Options that only
    /// one host needs (token signing, portal links) are validated at startup by that host.
    /// </summary>
    public static IServiceCollection AddWfeInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        AddOptions(services, configuration);

        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IClock, SystemClock>();
        services.AddSingleton<IIdGenerator, UuidV7IdGenerator>();
        services.AddSingleton<ISecretGenerator, RandomSecretGenerator>();
        services.AddSingleton<ISecretHasher, Sha256SecretHasher>();
        services.AddSingleton<IBotCheck, PassThroughBotCheck>();
        services.AddSingleton<IPortalLinks, PortalLinks>();
        services.AddSingleton<IAccessTokenIssuer, JwtAccessTokenIssuer>();

        AddPersistence(services);
        AddIdentity(services);

        services.AddScoped<IAuditLog, AuditLogWriter>();
        services.AddScoped<IAuditLogQueries, AuditLogQueries>();
        services.AddScoped<ITenantRepository, TenantRepository>();
        services.AddScoped<IEmailVerificationRepository, EmailVerificationRepository>();
        services.AddScoped<IPortalSessionRepository, PortalSessionRepository>();
        services.AddScoped<IPortalSessionQueries, PortalSessionQueries>();
        services.AddScoped<IPasswordResetRepository, PasswordResetRepository>();

        services.AddScoped<IOutbox, OutboxWriter>();
        services.AddScoped<IOutboxMessageHandler, VerificationEmailOutboxHandler>();
        services.AddScoped<IOutboxMessageHandler, PasswordResetEmailOutboxHandler>();
        services.AddSingleton<IEmailSender, PickupDirectoryEmailSender>();
        services.AddSingleton<OutboxDispatcher>();

        services.AddHealthChecks().AddDbContextCheck<WfeDbContext>("database", tags: ["ready"]);

        return services;
    }

    /// <summary>Applies pending migrations. Used only by the explicit <c>--migrate</c> host mode.</summary>
    public static async Task MigrateWfeDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken)
    {
        await using var scope = services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<WfeDbContext>();
        await dbContext.Database.MigrateAsync(cancellationToken);
    }

    private static void AddOptions(IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<DatabaseOptions>()
            .Bind(configuration.GetSection(DatabaseOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddOptions<AuthOptions>().Bind(configuration.GetSection(AuthOptions.SectionName)).ValidateDataAnnotations();
        services.AddOptions<PortalOptions>().Bind(configuration.GetSection(PortalOptions.SectionName)).ValidateDataAnnotations();
        services.AddOptions<EmailOptions>()
            .Bind(configuration.GetSection(EmailOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddOptions<OutboxOptions>()
            .Bind(configuration.GetSection(OutboxOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddOptions<BotCheckOptions>().Bind(configuration.GetSection(BotCheckOptions.SectionName));
        services.AddSingleton<IValidateOptions<BotCheckOptions>, BotCheckOptionsValidator>();
    }

    private static void AddPersistence(IServiceCollection services)
    {
        services.AddScoped<ITenantConnectionResolver, SharedDatabaseConnectionResolver>();
        services.AddScoped<TenantStampInterceptor>();
        services.AddSingleton<AppendOnlyGuardInterceptor>();

        services.AddDbContext<WfeDbContext>((sp, options) =>
        {
            var connectionString = sp.GetRequiredService<ITenantConnectionResolver>().GetConnectionString();
            options.UseNpgsql(connectionString, npgsql =>
                npgsql.MigrationsHistoryTable(WfeDbContext.MigrationsHistoryTable, WfeDbContext.Schema));
            options.AddInterceptors(
                sp.GetRequiredService<TenantStampInterceptor>(),
                sp.GetRequiredService<AppendOnlyGuardInterceptor>());
        });
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<WfeDbContext>());
    }

    private static void AddIdentity(IServiceCollection services)
    {
        services.AddIdentityCore<PortalUser>(o =>
            {
                o.User.RequireUniqueEmail = true;
                o.Password.RequiredLength = RegistrationRules.MinPasswordLength;
                o.Password.RequireUppercase = true;
                o.Password.RequireDigit = true;
                o.Password.RequireNonAlphanumeric = true;
                o.Password.RequireLowercase = false;
                o.Password.RequiredUniqueChars = 1;
                o.Lockout.AllowedForNewUsers = true;
                o.Lockout.MaxFailedAccessAttempts = AuthRules.MaxFailedSignInAttempts;
                o.Lockout.DefaultLockoutTimeSpan = AuthRules.LockoutDuration;
            })
            .AddUserStore<PortalUserStore>();

        services.AddScoped<IPortalUserAccounts, PortalUserAccounts>();
    }
}
