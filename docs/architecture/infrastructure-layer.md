# Infrastructure Layer — Wfe.Infrastructure

## Responsibility

Implements the ports defined in `Wfe.Application`: persistence, job scheduling,
outbox delivery, outbound webhooks, rule evaluator adapter, caching, clock, ids,
observability. It is the only place that knows about external technologies.

Persistence details live in `persistence.md`. This doc covers everything else.

## Rules

1. Implements Application interfaces. Never adds new business rules.
2. Exposes one public registration method:
   `services.AddWfeInfrastructure(configuration, InfrastructureOptions)`.
   Hosts call it; they do not new-up infrastructure classes.
3. All configuration through strongly typed options (`IOptions<T>`) validated
   on startup (`ValidateOnStart`). No `configuration["..."]` lookups in classes.
4. Every outbound call has a timeout, retry policy and is cancellable.
5. Secrets (connector credentials, HMAC secrets) are encrypted at rest with
   ASP.NET Core Data Protection and never logged.

## Folder layout

```
Wfe.Infrastructure/
  Persistence/      DbContext, configurations, repositories, migrations
  Outbox/           OutboxWriter, OutboxDispatcher
  Connectors/       HttpConnectorInvoker, HmacSigner, AuthHandlers
  Scheduling/       HangfireJobScheduler, job classes
  Rules/            NCalcRuleEvaluator (implements Engine's IRuleEvaluator)
  Identity/         ApiKeyHasher, UserMirrorSync
  Caching/          WorkflowModelCache
  Observability/    Serilog + OpenTelemetry setup
  DependencyInjection.cs
```

## Outbound webhooks (connectors)

- Use `IHttpClientFactory` with a named client per tenant connector key.
- Resilience with Polly (Microsoft.Extensions.Http.Resilience): timeout per
  connector (default 30s, max 120s), retries with exponential backoff and jitter
  for 5xx/408/429/network errors only. No retry on 4xx.
- After retries are exhausted, report `SystemTaskFailed` to the engine. The
  workflow definition decides the failure path (retry later, error branch, fault).
- Sign every request: header `X-Wfe-Signature: t=<unix>,v1=<hex HMAC-SHA256>`
  over `timestamp + "." + body` with the connector's secret. Include
  `X-Wfe-Event-Id` and `X-Wfe-Delivery-Attempt`.
- Supported connector auth: none, API key header, bearer token, OAuth2 client
  credentials, basic. Credentials loaded and decrypted per call.
- Block private/loopback IP ranges for tenant URLs (SSRF protection) unless the
  tenant is on a dedicated/on-premises deployment flag.

## Outbox

- `OutboxWriter` adds rows to the current DbContext (no SaveChanges call).
- `OutboxDispatcher` (run by Worker) claims batches with
  `SELECT ... FOR UPDATE SKIP LOCKED`, delivers, marks Sent or schedules retry
  with backoff. After max attempts (default 10) mark Dead and raise an alert.
- Ordering is guaranteed per instance (process one instance's events in order).

## Scheduling (Hangfire)

- Api and Application only enqueue/schedule through `IJobScheduler`.
- Job classes are thin: resolve tenant context from job arguments, then call an
  Application handler. No logic inside job classes.
- Job arguments are ids only, never full objects.
- Hangfire storage: PostgreSQL, separate schema `hangfire`.

## Rule evaluator adapter

`NCalcRuleEvaluator` wraps NCalc, exposes only allowed functions, compiles and
caches expressions per version, and enforces a max expression length and
evaluation timeout.

## Caching

- Parsed `WorkflowModel` cached by `WorkflowVersionId` (immutable, so cache
  forever with size limit).
- Use `HybridCache`. Tenant settings cached 5 minutes. Never cache task lists
  or instance state.

## Observability

- Serilog structured logging. Every log scope includes `TenantId`,
  `InstanceId`, `TaskId`, `CorrelationId` when known.
- OpenTelemetry traces across Api -> Outbox -> Worker -> webhook, so a single
  instance can be followed end to end.
- Never log request bodies of webhooks, secrets, tokens or entity data marked
  sensitive in the entity type schema.
