using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using Wfe.Api.Auth;
using Wfe.Api.Correlation;
using Wfe.Api.Errors;
using Wfe.Api.RateLimiting;
using Wfe.Application.Abstractions;
using Wfe.Infrastructure.BotCheck;
using Wfe.Infrastructure.Identity;
using Wfe.Infrastructure.Links;

namespace Wfe.Api.Hosting;

internal static class ApiServiceCollectionExtensions
{
    private const string CorsPolicyName = "portals";

    /// <summary>Registers controllers, auth, policies, ProblemDetails, CORS and one OpenAPI document per surface.</summary>
    public static IServiceCollection AddWfeApi(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, HttpCurrentUser>();
        services.AddScoped<ICorrelationContext, HttpCorrelationContext>();

        services.AddControllers()
            .AddJsonOptions(o =>
            {
                o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                o.JsonSerializerOptions.NumberHandling = JsonNumberHandling.Strict;
                o.JsonSerializerOptions.MaxDepth = 32;
            });
        services.ConfigureHttpJsonOptions(o =>
        {
            o.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
            o.SerializerOptions.NumberHandling = JsonNumberHandling.Strict;
            o.SerializerOptions.MaxDepth = 32;
        });

        services.AddProblemDetails(o => o.CustomizeProblemDetails = ProblemDetailsDefaults.Apply);
        services.AddExceptionHandler<UnhandledExceptionHandler>();

        AddAuth(services, configuration);
        AddCors(services, configuration);
        AddOpenApiDocuments(services);

        return services;
    }

    private static void AddAuth(IServiceCollection services, IConfiguration configuration)
    {
        // Bound by AddWfeInfrastructure; the Api signs and validates tokens and builds email links,
        // so it fails fast at startup when they are missing.
        services.AddOptions<AuthOptions>().ValidateOnStart();
        services.AddOptions<PortalOptions>().ValidateOnStart();

        // The build-time OpenAPI generator starts the host as Production but never serves requests.
        if (!OpenApiBuildTime.IsRunning)
        {
            services.AddOptions<BotCheckOptions>().ValidateOnStart();
        }

        services.AddSingleton<IConfigureOptions<JwtBearerOptions>, ConfigureJwtBearerOptions>();
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();

        services.AddAuthorizationBuilder()
            // Every endpoint is closed unless it names a policy or is one of AnonymousEndpoints.
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
            .AddPolicy(Policies.CompanyMember, policy => policy
                .RequireAuthenticatedUser()
                .RequireClaim(WfeClaimTypes.TenantId))
            .AddPolicy(Policies.ViewAuditLog, policy => policy
                .RequireAuthenticatedUser()
                .RequireClaim(WfeClaimTypes.TenantId));

        services.AddWfeRateLimiting(configuration);
    }

    private static void AddCors(IServiceCollection services, IConfiguration configuration)
    {
        var origins = configuration.GetSection(WfeCorsOptions.SectionName).Get<WfeCorsOptions>()?.AllowedOrigins ?? [];

        services.AddCors(o => o.AddPolicy(CorsPolicyName, policy =>
        {
            // Explicit origins only. Never "*" (multi-tenancy-and-security.md).
            policy.WithOrigins([.. origins])
                .WithHeaders("Authorization", "Content-Type", "Idempotency-Key", CorrelationIdMiddleware.HeaderName)
                .WithExposedHeaders(CorrelationIdMiddleware.HeaderName)
                .AllowAnyMethod();
        }));
    }

    private static void AddOpenApiDocuments(IServiceCollection services)
    {
        foreach (var surface in ApiSurfaces.All)
        {
            services.AddOpenApi(surface, o =>
            {
                o.OpenApiVersion = OpenApiSpecVersion.OpenApi3_0;
                o.ShouldInclude = description => description.GroupName == surface;
                o.AddDocumentTransformer<NullableReferenceTransformer>();
                o.AddDocumentTransformer((document, _, _) =>
                {
                    document.Info = new OpenApiInfo
                    {
                        Title = $"Wfe {surface} API",
                        Version = "v1",
                        Description = $"Headless Workflow Engine, /api/v1/{surface} surface.",
                    };
                    return Task.CompletedTask;
                });
            });
        }
    }

    public static string PortalCorsPolicy => CorsPolicyName;
}
