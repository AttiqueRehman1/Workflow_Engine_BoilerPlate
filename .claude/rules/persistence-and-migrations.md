---
description: EF Core, tenant filter, JSON column, query and migration rules for Wfe.Infrastructure persistence.
paths:
  - "src/Infrastructure/Wfe.Infrastructure/Persistence/**"
  - "src/Infrastructure/Wfe.Infrastructure/**/Migrations/**"
---

# Persistence and Migration Rules

Read `docs/architecture/persistence.md` before changing persistence code.

- One `WfeDbContext` implementing `IUnitOfWork`. Configure entities only through one `IEntityTypeConfiguration<T>` class each. No data annotations.
- Every `ITenantOwned` entity gets the global tenant filter. `IgnoreQueryFilters()` is allowed only in Platform handlers and Worker dispatchers, with a comment saying why.
- Concurrency tokens use `xmin` on PostgreSQL. Keep provider-specific SQL in clearly named classes (`PostgresOutboxClaimQuery`) so SQL Server stays possible.
- Read queries use `AsNoTracking()` and project with `Select`. No lazy loading, no N+1 queries, every list is paged (max 200). Raw SQL is parameterized only.
- JSON columns (`jsonb`) map to typed models. Promote filtered fields to real columns.
- Add the required indexes from `persistence.md` when you create the table.
- `InstanceHistory` and `AuditLog` are append-only. Write no update or delete code paths for them.
- Migrations are added with a PascalCase description (EF prefixes the timestamp: `yyyyMMddHHmmss_ShortDescription`). Never edit a merged migration. Drop columns or tables only in a second release. Use the `add-migration` skill; applying one needs explicit user approval.
- Seed reference data only. Never seed tenant data.
