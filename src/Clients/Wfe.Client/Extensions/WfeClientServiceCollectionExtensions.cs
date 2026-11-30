using Microsoft.Extensions.DependencyInjection;
using Wfe.Client.Manage;

namespace Wfe.Client.Extensions;

public static class WfeClientServiceCollectionExtensions
{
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
}
