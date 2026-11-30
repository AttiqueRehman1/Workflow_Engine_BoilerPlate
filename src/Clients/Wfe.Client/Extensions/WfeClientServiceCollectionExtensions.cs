using Microsoft.Extensions.DependencyInjection;
using Wfe.Client.Manage;

namespace Wfe.Client.Extensions;

public static class WfeClientServiceCollectionExtensions
{
    /// <summary>The named HttpClient whose pooled handler the circuit clients share.</summary>
    public const string CircuitHttpClientName = "wfe-api";

    /// <summary>
    /// Registers the generated <c>/api/v1/manage</c> clients as typed HttpClients. Pass
    /// <paramref name="configure"/> to add an auth handler to each: a bearer-token handler for
    /// portals and embed pages, an API-key handler for host apps.
    /// </summary>
    public static IServiceCollection AddWfeManageClients(this IServiceCollection services, Uri baseUrl, Action<IHttpClientBuilder>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(baseUrl);

        IHttpClientBuilder[] builders =
        [
            services.AddHttpClient<IAuditLogsClient, AuditLogsClient>(http => http.BaseAddress = baseUrl),
            services.AddHttpClient<IAuthClient, AuthClient>(http => http.BaseAddress = baseUrl),
            services.AddHttpClient<ICompanyClient, CompanyClient>(http => http.BaseAddress = baseUrl),
            services.AddHttpClient<IRegistrationClient, RegistrationClient>(http => http.BaseAddress = baseUrl),
        ];

        foreach (var builder in builders)
        {
            configure?.Invoke(builder);
        }

        return services;
    }

    /// <summary>
    /// Registers the generated <c>/api/v1/manage</c> clients for Blazor Server. Each client is built
    /// in the scope that resolves it (the user's circuit) and sends requests through the handler
    /// <paramref name="createHandler"/> returns in that same scope, so the handler can read circuit
    /// state such as the signed-in user's token. Handlers added with IHttpClientFactory run in
    /// their own DI scope and cannot see circuit services.
    /// </summary>
    public static IServiceCollection AddWfeManageClientsForCircuits(
        this IServiceCollection services,
        Uri baseUrl,
        Func<IServiceProvider, DelegatingHandler> createHandler)
    {
        ArgumentNullException.ThrowIfNull(baseUrl);
        ArgumentNullException.ThrowIfNull(createHandler);

        services.AddHttpClient(CircuitHttpClientName);
        services.AddTransient<IAuditLogsClient>(sp => new AuditLogsClient(CreateCircuitHttpClient(sp, baseUrl, createHandler)));
        services.AddTransient<IAuthClient>(sp => new AuthClient(CreateCircuitHttpClient(sp, baseUrl, createHandler)));
        services.AddTransient<ICompanyClient>(sp => new CompanyClient(CreateCircuitHttpClient(sp, baseUrl, createHandler)));
        services.AddTransient<IRegistrationClient>(sp => new RegistrationClient(CreateCircuitHttpClient(sp, baseUrl, createHandler)));
        return services;
    }

    private static HttpClient CreateCircuitHttpClient(IServiceProvider services, Uri baseUrl, Func<IServiceProvider, DelegatingHandler> createHandler)
    {
        var handler = createHandler(services);
        handler.InnerHandler = services.GetRequiredService<IHttpMessageHandlerFactory>().CreateHandler(CircuitHttpClientName);

        // The factory owns the inner handler's lifetime, so the client must not dispose it.
        return new HttpClient(handler, disposeHandler: false) { BaseAddress = baseUrl };
    }
}
