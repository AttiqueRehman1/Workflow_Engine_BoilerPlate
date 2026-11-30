# Architecture Docs — Headless Workflow Engine

These docs are the binding architecture rules for the Headless Workflow Engine.
Read this file first, then read only the doc for the layer you are changing.

## What we are building

An independent, multi-tenant workflow service. Companies (tenants) design their
workflows with no code in a visual designer. Host applications (insurance portal,
case management, HR, ERP, ...) start workflows and complete tasks through a REST API.
The engine calls back into host apps through webhooks. It never reads a host
application's database.

## Architecture style

Modular monolith on Clean Architecture, with two deployable backend hosts
(`Wfe.Api`, `Wfe.Worker`) and two Blazor UI hosts (`Wfe.Admin`, `Wfe.Portal`).
See `decisions.md` for why.

## Doc map

| Doc | Read it when you touch |
|---|---|
| `decisions.md` | Anything structural. The ADR log. |
| `solution-structure.md` | Projects, references, folders, naming |
| `domain-layer.md` | `Wfe.Domain` |
| `engine-layer.md` | `Wfe.Engine` (runtime interpreter, node types, rules) |
| `application-layer.md` | `Wfe.Application` (use cases, interfaces) |
| `contracts.md` | `Wfe.Contracts`, API DTOs, events, versioning |
| `infrastructure-layer.md` | `Wfe.Infrastructure` (adapters, webhooks, scheduler) |
| `persistence.md` | EF Core, DbContext, migrations, JSON columns |
| `api-host.md` | `Wfe.Api` (controllers, auth, middleware) |
| `worker-host.md` | `Wfe.Worker` (timers, SLA, outbox, retries) |
| `portals-and-embedding.md` | `Wfe.Admin`, `Wfe.Portal`, `Wfe.UI.Components`, `Wfe.Client`, iframes |
| `multi-tenancy-and-security.md` | Tenant resolution, auth, API keys, HMAC, CSP |
| `testing.md` | Any test project |

## Golden rules (apply everywhere)

1. Dependencies point inward: Hosts -> Application -> Engine -> Domain.
   Infrastructure implements Application interfaces. Never reverse an arrow.
2. The engine is headless. Every feature is reachable through the public API.
   The portals use the same API as host apps. No portal-only backdoor.
3. `Wfe.Engine` is pure: no EF Core, no HttpClient, no DateTime.Now, no I/O.
4. Every state change is one database transaction that also writes history rows
   and outbox events. Nothing is sent to the outside world inside a request.
5. Every tenant-owned row has `TenantId`. Never bypass the global query filter.
6. Running instances always finish on the workflow version they started with.
7. No business concepts (department, policy, claim, lawyer) in engine tables.
   Those live in host apps and arrive as entity data or role names.
8. Routing never happens in the browser. All transitions run on the server.
9. Public contracts are versioned. Never make a breaking change to `/api/v1`.
10. If a rule here blocks you, stop and ask. Do not work around it silently.

## Tech stack (fixed)

- .NET 10 (LTS), ASP.NET Core Web API, Blazor (Server for portals)
- PostgreSQL + EF Core (SQL Server must remain possible; avoid provider-only features
  outside `Wfe.Infrastructure`)
- NCalc for rule expressions, Hangfire for timers/jobs, Polly for resilience
- Serilog + OpenTelemetry, xUnit + Testcontainers, NetArchTest, Docker
- No MediatR and no AutoMapper (both are commercially licensed now).
  Use plain handler classes and Mapperly or hand-written mapping.

## How to change these docs

Architecture changes start as a new ADR entry in `decisions.md`.
Update the affected layer doc in the same change. Keep every doc under 150 lines.
