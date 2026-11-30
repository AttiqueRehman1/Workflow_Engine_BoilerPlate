---
name: add-migration
description: Create, review, and optionally apply an EF Core migration for WfeDbContext. Ensures migrations are reviewed and explicitly approved before execution.
---

# Add Migration

Read `docs/architecture/persistence.md` first.

## 1. Verify Model Changes

- Confirm the entity and `IEntityTypeConfiguration<T>` changes that need a migration.
- New tenant-owned entities implement `ITenantOwned` and get the tenant filter.
- Required indexes from `persistence.md` are configured. Concurrency tokens (`xmin`) are mapped where needed.

## 2. Generate

Run from the repository root:

```
dotnet ef migrations add ShortDescription --project src/Infrastructure/Wfe.Infrastructure --startup-project src/Hosts/Wfe.Api --output-dir Persistence/Migrations
```

## 3. Review

Open the generated migration and its model snapshot. Check that:

- Operations match the intended change, in schema `wfe`.
- There are no unintended drops, renames that EF read as drop-and-add, or data loss.
- Constraints, indexes, foreign keys and `jsonb` columns are correct.
- `Down()` reverses the change.
- Destructive changes follow the two-release rule: stop using first, drop later.

Generate the SQL for review:

```
dotnet ef migrations script --idempotent --project src/Infrastructure/Wfe.Infrastructure --startup-project src/Hosts/Wfe.Api
```

Flag every destructive or irreversible operation to the user.

## 4. Request Approval

Present a summary of the change, any destructive operations, and the target database (local Docker, test or other).

**Do not run `dotnet ef database update` without explicit user approval.** Writing a migration is not permission to apply it. Production migrations run only through the deployment migration step, never at app startup.

## 5. Apply (Only After Approval)

```
dotnet ef database update --project src/Infrastructure/Wfe.Infrastructure --startup-project src/Hosts/Wfe.Api
```

Confirm with `dotnet ef migrations list` that the migration is applied.

To undo a migration that has not been merged or applied anywhere, use `dotnet ef migrations remove`. Never edit or remove a merged or applied migration.
