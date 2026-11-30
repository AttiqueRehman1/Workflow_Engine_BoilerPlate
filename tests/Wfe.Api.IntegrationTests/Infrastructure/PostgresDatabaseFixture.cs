using Microsoft.EntityFrameworkCore;
using Npgsql;
using Respawn;
using Testcontainers.PostgreSql;
using Wfe.Application.Common;
using Wfe.Infrastructure.Persistence;

[assembly: AssemblyFixture(typeof(Wfe.Api.IntegrationTests.Infrastructure.PostgresDatabaseFixture))]

namespace Wfe.Api.IntegrationTests.Infrastructure;

/// <summary>
/// One PostgreSQL database for the test run, migrated with the real migrations and emptied
/// once with Respawn. Tests isolate their data with fresh tenant ids, so they can run in
/// parallel without resetting each other's rows.
/// <para>
/// Default: a Testcontainers PostgreSQL 17 container (Docker required). Without Docker, set
/// <c>WFE_TEST_DATABASE</c> to a connection string for a dedicated test database whose name
/// ends in <c>_test</c>; its <c>wfe</c> tables are emptied at start.
/// </para>
/// </summary>
public sealed class PostgresDatabaseFixture : IAsyncLifetime
{
    public const string ConnectionVariable = "WFE_TEST_DATABASE";

    private PostgreSqlContainer? _container;

    public string ConnectionString { get; private set; } = string.Empty;

    public async ValueTask InitializeAsync()
    {
        var configured = Environment.GetEnvironmentVariable(ConnectionVariable);
        if (!string.IsNullOrWhiteSpace(configured))
        {
            var database = new NpgsqlConnectionStringBuilder(configured).Database ?? string.Empty;
            if (!database.EndsWith("_test", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    $"{ConnectionVariable} must point at a database whose name ends in _test; its data is deleted.");
            }

            ConnectionString = configured;
        }
        else
        {
            _container = new PostgreSqlBuilder("postgres:17-alpine").Build();
            await _container.StartAsync();
            ConnectionString = _container.GetConnectionString();
        }

        await MigrateAsync();
        await ResetAsync();
    }

    public async ValueTask DisposeAsync()
    {
        if (_container is not null)
        {
            await _container.DisposeAsync();
        }
    }

    /// <summary>
    /// A separate, migrated database on the same server, for tests whose actions span all tenants
    /// (for example outbox delivery) and must not touch rows of tests running in parallel.
    /// </summary>
    public async Task<string> CreateIsolatedDatabaseAsync()
    {
        var builder = new NpgsqlConnectionStringBuilder(ConnectionString);
        var name = $"wfe_iso_{Guid.CreateVersion7():N}";

        await using (var connection = new NpgsqlConnection(ConnectionString))
        {
            await connection.OpenAsync();
            await using var command = connection.CreateCommand();
            command.CommandText = $"CREATE DATABASE \"{name}\"";
            await command.ExecuteNonQueryAsync();
        }

        builder.Database = name;
        var isolated = builder.ConnectionString;
        await MigrateAsync(isolated);
        return isolated;
    }

    private Task MigrateAsync() => MigrateAsync(ConnectionString);

    private static async Task MigrateAsync(string connectionString)
    {
        var options = new DbContextOptionsBuilder<WfeDbContext>()
            .UseNpgsql(connectionString, o => o.MigrationsHistoryTable(WfeDbContext.MigrationsHistoryTable, WfeDbContext.Schema))
            .Options;
        await using var context = new WfeDbContext(options, new TenantContext());
        await context.Database.MigrateAsync();
    }

    private async Task ResetAsync()
    {
        await using var connection = new NpgsqlConnection(ConnectionString);
        await connection.OpenAsync();
        var respawner = await Respawner.CreateAsync(connection, new RespawnerOptions
        {
            DbAdapter = DbAdapter.Postgres,
            SchemasToInclude = [WfeDbContext.Schema],
            TablesToIgnore = [new Respawn.Graph.Table(WfeDbContext.Schema, WfeDbContext.MigrationsHistoryTable)],
        });
        await respawner.ResetAsync(connection);
    }
}
