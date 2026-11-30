using Microsoft.Extensions.Options;

namespace Wfe.Infrastructure.Persistence;

internal sealed class SharedDatabaseConnectionResolver(IOptions<DatabaseOptions> options) : ITenantConnectionResolver
{
    public string GetConnectionString() => options.Value.ConnectionString;
}
