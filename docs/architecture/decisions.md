# Architecture Decision Records

Format: Context -> Decision -> Consequences. Status is Accepted unless stated.
Add new ADRs at the bottom with the next number. Never edit an accepted ADR;
supersede it with a new one and mark the old one "Superseded by ADR-xxx".

---

## ADR-001 Modular monolith, not microservices

- Context: Small team, new product, strong .NET skills. Microservices add
  distributed transactions, network failures and DevOps cost before we need scale.
- Decision: One solution, Clean Architecture layers, two backend hosts
  (`Wfe.Api`, `Wfe.Worker`) sharing one database.
- Consequences: Simple deploys and debugging. Module boundaries (Management,
  Runtime, Delivery) are kept clean so a host can be split out later.

## ADR-002 Build our own engine

- Context: Elsa, Camunda and WorkflowCore exist but impose their entity model,
  designer and tenancy model.
- Decision: Own engine. Those products are references for ideas only.
- Consequences: Full control of entity model, task inbox, tenants and designer.
  We own correctness, so `Wfe.Engine` needs very high test coverage.

## ADR-003 Pure runtime interpreter in its own project

- Context: In the FATWA module, routing logic was mixed with EF and HTTP code and
  was hard to test.
- Decision: `Wfe.Engine` takes state + definition + event and returns a result
  (next nodes, tasks, timers, events). It performs no I/O.
- Consequences: Deterministic unit tests for every routing case. Application layer
  persists results.

## ADR-004 Workflow definitions stored as versioned JSON

- Context: Companies change flows while instances are running.
- Decision: `WorkflowVersion.Definition` is a JSON document (nodes + transitions).
  Lifecycle: Draft -> Published -> Active -> Retired. One active version per
  definition per trigger. Published versions are immutable.
- Consequences: Instances pin `WorkflowVersionId` and finish on it. Edits create a
  new version.

## ADR-005 Transactional outbox for all outbound effects

- Context: Webhooks and events must not be lost when a host app is down or the
  API restarts mid-request.
- Decision: Requests write `OutboxEvents` in the same transaction as state.
  `Wfe.Worker` delivers them with retries. RabbitMQ may come later behind the same
  interface.
- Consequences: At-least-once delivery. Host apps must handle duplicate events by
  `EventId` (documented in the public API docs).

## ADR-006 Separate background host

- Context: SLA timers, escalations and retries must run with no incoming traffic
  and survive API scaling/redeploys.
- Decision: `Wfe.Worker` runs the Hangfire server and the outbox dispatcher.
  `Wfe.Api` only enqueues jobs.
- Consequences: Two containers to deploy. Worker scales independently.

## ADR-007 Portals consume the public API only

- Context: In WB, portals had their own controllers/services, duplicating logic.
- Decision: `Wfe.Admin` and `Wfe.Portal` contain UI only and call `Wfe.Api`
  through the generated `Wfe.Client`. They never reference Application,
  Infrastructure or the DbContext.
- Consequences: Every portal feature is automatically available to host apps.
  The API is proven complete by our own UI.

## ADR-008 Two API surfaces, two auth schemes

- Status: Accepted. The portal token issuer (OIDC) is superseded by ADR-014.

- Decision: `/api/v1/runtime/*` for host apps (API key per tenant client, plus
  optional end-user JWT). `/api/v1/manage/*` for portals (OIDC/JWT users).
  `/api/v1/platform/*` for platform-owner admin only.
- Consequences: Clear permission boundaries and separate Swagger groups.

## ADR-009 Shared-database multi-tenancy

- Decision: Single database, `TenantId` on every tenant-owned table, EF Core
  global query filters from `ITenantContext`. A tenant -> connection-string
  lookup exists so large clients can get a dedicated database later.
- Consequences: Cheap to run. Isolation depends on the filter, so architecture
  tests enforce `ITenantOwned` on entities.

## ADR-010 Embedding through iframes with short-lived embed tokens

- Decision: Host backend requests an embed token (JWT, 5-15 min, tenant + user
  scoped) and loads `Wfe.Portal` `/embed/*` pages in an iframe. Per-tenant
  `frame-ancestors` CSP allow-list.
- Consequences: Works with any host stack. If Blazor Server is too heavy in
  iframes, embed pages can move to Blazor WASM or React without API changes.

## ADR-011 Host apps own business data and identity

- Decision: Engine stores entity snapshots/variables needed for rules, never the
  host's full records. Users and roles are mirrored (synced or from token claims);
  dynamic assignees come from the host's assignee-resolver webhook.
- Consequences: No business tables in the engine. Host integration requires a
  small set of webhooks.

## ADR-012 Rule expressions with NCalc

- Decision: Decision nodes and transition conditions use NCalc expressions over
  entity data and instance variables, behind `IRuleEvaluator`.
- Consequences: Safe sandboxed evaluation. Expressions are validated at publish
  time, not at runtime.

## ADR-013 Radzen Blazor as the only UI component library (resolves Q5)

- Context: The architecture requires one library across both portals. The design
  kit (`project_requirements/design/`) is built on Radzen. Syncfusion needs a licence.
- Decision: Radzen.Blazor for the shell, forms, grids, dialogs, menus and icons in
  `Wfe.Admin`, `Wfe.Portal` and `Wfe.UI.Components`. Icons are Material Symbols
  Rounded, the font is Inter, and all colours come from `theme-tokens.css`.
  The designer canvas (Blazor.Diagrams or Syncfusion Diagram) is decided at feature 10,
  behind the `WorkflowDesigner` component.
- Consequences: No Syncfusion licence is needed for Phase 1. Mixing libraries stays forbidden.

## ADR-014 Built-in identity with ASP.NET Core Identity and header tokens (resolves Q4)

- Context: Features 2–4 need self-registration, email and password, lockout, reset and
  sessions. Feature 3 needs sign-in inside a cross-site iframe, where OIDC redirects
  and third-party cookies are unreliable.
- Decision: `Wfe.Api` hosts ASP.NET Core Identity (feature 3) and issues short-lived
  JWT access tokens plus rotating refresh tokens, both sent in headers, never cookies.
  Tokens carry `sub`, `name`, `tenant_id` and role claims. The API validates them with
  JWT bearer (issuer, audience, HMAC key from secrets). External IdP federation (SSO)
  is added in feature 36 without changing the API contract.
- Consequences: Supersedes the OIDC issuer in ADR-008; the two-surface split stays.
  The platform admin role uses the same issuer.

## ADR-015 Code-first EF Core migrations from the first table

- Context: The schema must be reproducible on every machine and environment.
- Decision: The C# model in `Wfe.Domain` plus `IEntityTypeConfiguration<T>` classes is
  the source of the schema. Every schema change, starting with `InitialSchema`, is an EF
  Core migration in `Wfe.Infrastructure/Persistence/Migrations`. EF prefixes the UTC
  timestamp, so migrations are added with a PascalCase description only
  (`yyyyMMddHHmmss_InitialSchema`). Local development uses a PostgreSQL database named
  `WORKFLOW_ENGINE_DEV`; migrations are applied with `dotnet ef database update` after approval, or
  `dotnet run --project src/Hosts/Wfe.Api -- --migrate` in deployment.
- Consequences: No hand-written DDL. Merged migrations are never edited.

## ADR-016 Test runner, client generator and integration-test isolation

- Decision: xUnit v3 on Microsoft.Testing.Platform (`global.json` test runner), so
  tests run with `dotnet test --project <path>` or `--solution Wfe.sln`. `Wfe.Client`
  is generated by NSwag from the build-time OpenAPI documents of `Wfe.Api` and has its
  own generated DTOs. Integration tests share one migrated PostgreSQL database per run
  (Testcontainers, or a `*_test` database through `WFE_TEST_DATABASE`), emptied once by
  Respawn; each test isolates its data with fresh tenant ids, so tests run in parallel.
- Consequences: Tenant isolation is exercised by every integration test. A test that
  needs an empty table must scope its assertions to its own tenants.

## ADR-017 Named anonymous endpoints with rate limiting and a bot check (resolves Q6)

- Context: Registration, email verification, sign-in, password reset and invitation
  acceptance are called by people without a session (features 2–4).
- Decision: These endpoints, and only these, are anonymous. Each is listed in
  `AnonymousEndpoints` and marked `[AllowAnonymous]`; an architecture test fails on
  any other anonymous action. Each has a per-IP rate limit (429 with `Retry-After`);
  per-email limits live in the handlers (resend cooldown now, sign-in lockout in
  feature 3). Registration and password-reset requests also pass an `IBotCheck`
  (a port in Application; the provider adapter lives in Infrastructure; a pass-through
  adapter is allowed in Development and tests only, and startup fails without a real
  provider elsewhere). Sign-in, resend and reset responses never reveal whether an
  email exists; registration rejects a duplicate email (build plan). Every link
  or code is single-use, short-lived and stored only as a hash.
- Consequences: `api-host.md` rule 3 gains these named exceptions. Adding one needs a new ADR.

## ADR-018 Sessions, refresh-token rotation and cookie-free portal sign-in (feature 3)

- Context: Feature 3 needs refresh tokens, lockout, password reset and a sessions list that
  users can end. The admin must sign in inside a cross-site iframe, where cookies are blocked.
- Decision: Each sign-in starts a tenant-owned `PortalSession` holding the hashes of its
  single-use refresh token and of the previous one. `POST /manage/auth/refresh` is anonymous
  (the access token may have expired), resolves the tenant from the company code and rotates
  the token. An old token presented again ends the session (possible theft), except within
  30 s of a rotation (two tabs racing). Access tokens carry `sid`; tenant resolution rejects a
  token whose session ended or expired with `auth.session-ended`, so sign-out, ending a session
  and a password reset apply at once. Tokens without `sid` (test and future embed tokens) skip
  the check. Lockout: 5 wrong passwords lock the account for 15 minutes; a locked account gets
  `auth.invalid-credentials` like a wrong password (ADR-017 wins over the design kit's lockout
  message). Reset links are `PasswordReset` rows (hash only, 30 minutes, single use, once a
  minute per user); a reset sets the password, unlocks the account and ends every session.
  Sessions last 30 days idle with "keep me signed in", otherwise 12 hours, and 90 days at most.
  The portal keeps the access token in circuit memory and the refresh token in Data
  Protection-encrypted browser storage, never in cookies. Its generated clients are built per
  circuit with a handler that adds the bearer token and forwards the browser's IP and User-Agent.
- Consequences: `AuthController.RefreshAsync`, `RequestPasswordResetAsync` and
  `ResetPasswordAsync` join the ADR-017 list. Every authenticated request costs one session
  lookup by primary key. Production must list the portal as a known proxy (forwarded headers)
  so the API sees browser IPs, and persist the portal's Data Protection key ring.
