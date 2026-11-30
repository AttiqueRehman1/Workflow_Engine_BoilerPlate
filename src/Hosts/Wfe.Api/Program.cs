using System.Globalization;
using Serilog;
using Wfe.Api.Hosting;
using Wfe.Application;
using Wfe.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

if (OpenApiBuildTime.IsRunning)
{
    OpenApiBuildTime.AddPlaceholderConfiguration(builder.Configuration);
}

builder.Host.UseSerilog((context, logger) => logger
    .ReadFrom.Configuration(context.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console(formatProvider: CultureInfo.InvariantCulture));

builder.Services
    .AddWfeApplication()
    .AddWfeInfrastructure(builder.Configuration)
    .AddWfeApi(builder.Configuration);

var app = builder.Build();

// Explicit migration step (persistence.md): `dotnet run --project src/Hosts/Wfe.Api -- --migrate`.
// Migrations never run during normal startup.
if (args.Contains("--migrate", StringComparer.OrdinalIgnoreCase))
{
    await app.Services.MigrateWfeDatabaseAsync(CancellationToken.None);
    return;
}

app.UseWfeApi();

await app.RunAsync();
