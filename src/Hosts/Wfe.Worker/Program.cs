using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Wfe.Application;
using Wfe.Application.Abstractions;
using Wfe.Infrastructure;
using Wfe.Worker;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddWfeApplication()
    .AddWfeInfrastructure(builder.Configuration);

// Jobs run without an HTTP user; each job sets its tenant from its arguments (worker-host.md).
builder.Services.AddScoped<ICurrentUser, WorkerCurrentUser>();
builder.Services.AddScoped<ICorrelationContext, WorkerCorrelationContext>();

// Delivers outbox rows (verification emails now; webhooks and events from feature 23).
builder.Services.AddHostedService<OutboxDispatcherService>();

// Hangfire and the timer poller are added with features 22 to 24.

var app = builder.Build();

// The worker exposes health checks only (worker-host.md).
app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = c => c.Tags.Contains("ready") });

await app.RunAsync();
