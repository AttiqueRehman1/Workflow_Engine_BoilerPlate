# Persistence — EF Core and Database

## Responsibility

How engine data is stored: DbContext, entity configuration, migrations,
JSON columns, concurrency, tenant filtering and performance rules.
Code lives in `Wfe.Infrastructure/Persistence`.

## Database

- PostgreSQL is the primary provider. Keep SQL Server possible: provider-specific
  SQL only inside clearly named classes (`PostgresOutboxClaimQuery`).
- Schema `wfe` for engine tables, `hangfire` for jobs.
- Ids: UUIDv7 generated in the app (sortable, index friendly).
- All timestamps `timestamptz`, stored in UTC.

## DbContext

- One `WfeDbContext`. It implements `IUnitOfWork`.
- Entity configuration only through `IEntityTypeConfiguration<T>` classes,
  one per entity, in `Persistence/Configurations`. No data annotations.
- Global query filter on every `ITenantOwned` entity:
  `e => e.TenantId == _tenantContext.TenantId`. Also a soft-delete filter where
  `ISoftDeletable` is implemented.
- `Tenants` is the only global (not tenant-owned) table; lookups by company code are
  allowed in anonymous sign-up and sign-in handlers, which then set the tenant context.
- The ASP.NET Core Identity user tables (`PortalUsers`, `PortalUserClaims`, `PortalUserLogins`,
  `PortalUserTokens`) live in `WfeDbContext`, are tenant-owned, and save only through the unit
  of work. Emails are unique across all companies (unique index). `PortalSessions` and
  `PasswordResets` (feature 3) are tenant-owned too and use `xmin` so concurrent refreshes or
  resets of one token cannot both succeed.
- `IgnoreQueryFilters()` is allowed only in Platform (super-admin) handlers and
  Worker dispatchers, and every use needs a code comment saying why.
- `SaveChanges` interceptor sets `TenantId`, `CreatedAt/By`, `UpdatedAt/By` and
  turns domain events into outbox rows.

## JSON columns

Stored as `jsonb` (PostgreSQL), `nvarchar(max)` + JSON functions on SQL Server:
- `WorkflowVersion.Definition` (the designer JSON)
- `EntityType.Schema`
- `WorkflowInstance.Variables` and entity snapshot
- `InstanceHistory.DataSnapshot`
- `OutboxEvent.Payload`

Rules: map with EF Core `ToJson()` or a value converter into typed models.
Do not query deep into JSON in hot paths; promote fields you filter on into real
columns (for example `EntityType`, `EntityId`, `WorkflowKey` on instances).

## Concurrency

- `WorkflowInstance`, `WorkTask`, `WorkflowDefinition` have a concurrency token
  (`xmin` on PostgreSQL, `rowversion` on SQL Server).
- Catch `DbUpdateConcurrencyException` in the Application retry wrapper only.

## Required indexes (minimum)

| Table | Index |
|---|---|
| WorkflowInstances | (TenantId, EntityType, EntityId), (TenantId, Status) |
| WorkTasks | (TenantId, AssigneeType, AssigneeValue, Status), (TenantId, DueAt) |
| Timers | (DueAt) where Status = Pending |
| OutboxEvents | (Status, NextAttemptAt), (InstanceId, CreatedAt) |
| InstanceHistory | (InstanceId, OccurredAt) |
| WorkflowDefinitions | unique (TenantId, Key) |
| ApiClients | unique (KeyPrefix) |

## Query rules

- Read-only queries use `AsNoTracking()` and project to DTOs with `Select`.
- No lazy loading. Load what you need with explicit `Include` or projections.
- Every list query is paged. Max page size 200.
- No N+1: never query inside a loop over results.
- Raw SQL only through parameterized `FromSql`/`ExecuteSql`. Never string concat.

## Migrations

- One migrations project folder in Infrastructure, applied by a separate
  migration step in deployment (a `--migrate` mode of `Wfe.Api` or an EF bundle),
  never automatically at normal app startup in production.
- Migration names: a PascalCase description; EF adds the UTC timestamp
  (`yyyyMMddHHmmss_ShortDescription`, ADR-015). The first one is `InitialSchema`.
- Never edit a migration that has been merged. Add a new one.
- Destructive changes (drop column/table) go in two releases: stop using, then drop.
- Seed only reference data (system roles, node type catalog). No tenant data.

## History and retention

- `InstanceHistory` is append-only. No update/delete code paths.
- Completed instances older than the tenant's retention setting are archived by
  a Worker job (move to archive tables), not hard-deleted by default.
- Sent outbox rows are purged after 7 days; Dead rows kept 30 days.

## Per-tenant database (future)

`ITenantConnectionResolver` returns the connection string per tenant. Default
implementation returns the shared database. Do not hardcode the connection
string anywhere else.
