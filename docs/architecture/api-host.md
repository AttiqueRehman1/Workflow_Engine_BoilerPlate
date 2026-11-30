# API Host — Wfe.Api

## Responsibility

The single HTTP entry point. Authenticates callers, resolves the tenant,
validates HTTP input, calls Application handlers and returns contract DTOs.
It also hosts the SignalR hub for live inbox updates.

## Rules

1. Controllers are thin: bind -> call handler -> map `Result` to HTTP. No logic,
   no DbContext, no repository usage.
2. Request/response types come from `Wfe.Contracts`. Never return domain entities.
3. Every endpoint has explicit `[Authorize(Policy = ...)]`. No anonymous endpoints
   except health checks, the OpenAPI document (non-production only) and the named
   sign-up, sign-in, refresh and password-reset endpoints of ADR-017 and ADR-018
   (rate limited, bot-checked where a person fills in a form).
4. Every endpoint documents its responses (`ProducesResponseType`) so the
   generated client is accurate.
5. All `Result` failures map through one `ResultToProblemDetails` mapper.

## API surfaces

| Prefix | Caller | Auth scheme |
|---|---|---|
| `/api/v1/runtime/*` | Host apps, embed pages | API key (`X-Api-Key`) and optional end-user JWT / embed token |
| `/api/v1/manage/*` | Company portal users | Wfe JWT access token (tenant users, ADR-014) |
| `/api/v1/platform/*` | Platform owner (Admin portal) | Wfe JWT access token with platform-admin role |
| `/hubs/inbox` | Portal and embed pages | Same JWT / embed token |
| `/health/live`, `/health/ready` | Orchestrator | None |

Separate controllers and Swagger groups per surface. A controller never mixes
surfaces.

## Main runtime endpoints

```
POST /runtime/instances                       start {workflowKey, entity, data}
GET  /runtime/instances/{id}                  status, tokens, open tasks
GET  /runtime/instances/{id}/history          audit trail
POST /runtime/instances/{id}/signals          external event {name, data}
POST /runtime/instances/{id}/cancel
GET  /runtime/tasks?assignee=&role=&status=   inbox (paged)
POST /runtime/tasks/{id}/claim
POST /runtime/tasks/{id}/complete             {outcome, data, comment}
POST /runtime/tasks/{id}/reassign
POST /runtime/system-tasks/{callId}/result    async connector result
POST /runtime/embed-tokens                    host backend gets iframe token
```

Management endpoints cover entity types, connectors, roles, calendars, workflow
definitions and version lifecycle (`/publish`, `/activate`, `/suspend`,
`/retire`, `/clone`, `/validate`).

## Middleware order

```
ForwardedHeaders -> ExceptionHandler (ProblemDetails) -> CorrelationId
-> Serilog request logging -> CORS -> Authentication -> TenantResolution
-> Authorization -> RateLimiter -> Endpoints
```

`TenantResolution` sets `ITenantContext` from the API client or JWT
`tenant_id` claim. Requests without a resolvable tenant are rejected with 401,
except `/platform/*`.

## Cross-cutting behaviour

- Idempotency: `Idempotency-Key` header supported on all runtime POSTs.
- Rate limiting: per API client and per tenant (fixed window + concurrency),
  limits come from the tenant's plan. Return 429 with `Retry-After`.
- CORS: only the portals' origins and tenant-registered origins for embed.
- Request size limit 1 MB by default; attachments are not uploaded to the
  engine (only references).
- Correlation: accept `X-Correlation-Id` or create one; return it on responses.
- Pagination: `page`, `pageSize` (max 200) or `cursor`.

## SignalR

The hub only pushes notifications (`TaskAssigned`, `TaskUpdated`,
`InstanceUpdated`). Clients refetch through the REST API. The hub never accepts
commands. Use groups per tenant + user and per tenant + role.

## OpenAPI

Generated with the built-in ASP.NET Core OpenAPI support, one document per
surface. `Wfe.Client` is generated from these documents. Summaries and examples
on every endpoint; they become the host-app developer docs.

## Program.cs

Keep it short: call `AddWfeApplication()`, `AddWfeInfrastructure()`,
`AddWfeApi()` (auth, policies, rate limits, OpenAPI) and map endpoints.
Configuration sections: `Database`, `Auth`, `Hangfire`, `Cors`, `RateLimits`,
`Observability`. No secrets in `appsettings.json`.
