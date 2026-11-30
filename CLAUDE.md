# Headless Workflow Engine — Development Guidelines

## Project Context

Initialized 2026-11-29. **Phase 1. Features 1 (Project foundation), 2 (Company registration) and 3 (Login and sessions) are Done. Next: feature 4, Portal users, roles and invitations** (use `implement-feature`).

- **UI library:** Radzen.Blazor only (ADR-013). Look and behaviour come from the design kit `project_requirements/design/CLAUDE.md`. The designer canvas is decided at feature 10.
- **Identity:** ASP.NET Core Identity (user store in `Wfe.Infrastructure`, tables `wfe.PortalUsers*`) issuing JWT access tokens in headers (ADR-014). Feature 3 adds rotating refresh tokens, `sid`-checked sessions, lockout and password reset (ADR-018); the portal keeps tokens out of cookies. SSO comes in feature 36.
- **Anonymous endpoints:** only the ADR-017/018 list (`AnonymousEndpoints`), each rate limited per IP; registration, resend and forgot-password pass `IBotCheck`. The pass-through bot check is allowed in Development and tests only; a real provider adapter is needed before any other environment.
- **Email:** written to `OutboxEvents` in the same transaction and delivered by `Wfe.Worker`. Development writes .eml files to `%TEMP%/wfe-mail` (`Email:PickupDirectory`); an SMTP or provider adapter is still needed for real delivery.
- **Schema:** code-first EF Core migrations from `InitialSchema` (ADR-015). The local database is `WORKFLOW_ENGINE_DEV` on the locally installed PostgreSQL 17. `Database:ConnectionString` and `Auth:SigningKey` live in `Wfe.Api` user secrets.
- **Tests:** xUnit v3 on Microsoft.Testing.Platform (ADR-016). Integration tests need Docker running, or `WFE_TEST_DATABASE` pointing at a `*_test` database.
- **Open questions still open:** Q1, Q2, Q3, Q7, Q8, Q9, Q10 in `project_requirements/open_questions.md`. Resolve each one with the user before the feature that needs it.

## What This Is

A multi-tenant, headless workflow engine. Companies design workflows in a no-code designer; host applications start workflows and complete tasks through a versioned REST API; the engine calls host apps back through signed webhooks. 36 features are built in 6 phases, tracked in `docs/build-plan.md`.

## Sources of Truth

| Source | Authority |
|---|---|
| `docs/architecture/` | **Binding** architecture. Start at `docs/architecture/README.md`, then read only the doc for the layer you change. |
| `docs/architecture/decisions.md` | ADR log. Structural changes start as a new ADR. |
| `docs/build-plan.md` | Feature order, dependencies, "Done when" tests, phase exit gates, status. |
| `project_requirements/design/` | **UI design kit**: look and behaviour of every screen (tokens, layout, buttons, icons, components, responsive, RTL, screenshots, HTML prototype). Start at `project_requirements/design/CLAUDE.md` and read only the docs that the screen needs. Read it for all UI work. It is the exception to the row below. Where it conflicts with `docs/architecture/` (for example on the component library or designer canvas), the architecture and its ADRs win. Flag the conflict. |
| `project_requirements/` (everything else) | Initialization input only. Do not reread it for routine tasks. |

If these sources conflict, stop and ask. Do not pick a direction silently (architecture golden rule 10).

## Technology Stack (fixed — see `docs/architecture/README.md`)

- .NET 10 (LTS), C# 14, ASP.NET Core Web API (controllers), Blazor Server portals.
- PostgreSQL + EF Core 10 (keep SQL Server possible). Hangfire, NCalc, Polly, Serilog, OpenTelemetry.
- xUnit, Testcontainers, NetArchTest, bUnit, WireMock.Net, Respawn, Bogus, Verify.
- **Forbidden:** MediatR, AutoMapper, FluentAssertions v8+ (commercial licenses). Use plain handlers, Mapperly or hand-written mapping, AwesomeAssertions or Shouldly.
- Central package management in `Directory.Packages.props`. Never put versions in a `.csproj`. Do not add packages without explaining why.

## SOLID and Layering

The dependency direction is Hosts → Application → Engine → Domain; Infrastructure implements Application ports. The allowed reference table in `docs/architecture/solution-structure.md` is enforced by `Wfe.ArchitectureTests`.

- **Single responsibility:** one handler per use case, one executor per node type, one `IEntityTypeConfiguration<T>` per entity. No "god services".
- **Open/closed:** new node types are new `INodeExecutor` classes registered in `NodeExecutorRegistry`. Never `switch` on node type elsewhere.
- **Liskov:** implementations honour their port's contract. No `NotImplementedException`, no silently ignored parameters.
- **Interface segregation:** small, focused ports (`IOutbox`, `IJobScheduler`, `IClock`) rather than broad service interfaces.
- **Dependency inversion:** Application defines ports; Infrastructure implements them; hosts only call `AddWfe*()` registration methods.
- Pragmatism: no interface without a second implementation or a test or infrastructure seam.

## C# Conventions

- Nullable enabled, warnings as errors, .NET analyzers at the recommended level.
- File-scoped namespaces. One public type per file; file name = type name. Root namespace = project name.
- `sealed` by default. `sealed record` for DTOs and value objects.
- Async methods end in `Async` and take `CancellationToken` last. No `.Result` or `.Wait()`.
- Use C# 14 features (`field` keyword, extension members, null-conditional assignment) where they make code clearer, not for novelty.
- Expected failures return `Result<T>` with a catalog error code; exceptions are for bugs and infrastructure faults.
- No `DateTime.Now`/`UtcNow` or `Guid.NewGuid()` outside Infrastructure. Use `IClock` and `IIdGenerator`.

## Rules for Every Feature (from the build plan)

Filter every query by tenant; write configuration changes to `AuditLog`; give every label in English and Arabic; make every screen work inside an iframe; expose the feature through the public API and OpenAPI; add automated tests, including tenant-isolation tests. Path-scoped details are in `.claude/rules/`.

## Implementation Workflow

After the user approves the initialization plan:

1. Work one feature at a time in build-plan order using the `implement-feature` skill. Start a feature only when every feature in its "Needs" column is Done.
2. The feature's "Done when" statement becomes an automated test.
3. Keep changes focused on the current feature. No unrelated refactors.
4. Update `docs/build-plan.md` status and any affected architecture doc in the same change.
5. At the end of a phase, stop, run the exit-gate scenario, and report before starting the next phase.
6. Ask for clarification when a decision materially affects requirements, security, data integrity or the approved architecture.

Do not repeatedly request approval for routine details already covered by the plan or the architecture docs.

## Database and Destructive Operations

- Obtain explicit approval before applying migrations (`dotnet ef database update`) or any destructive database operation.
- Never modify a merged or applied migration. Add a new one. Destructive schema changes take two releases (see `docs/architecture/persistence.md`).
- Never bypass the tenant query filter except where `persistence.md` allows it, with a comment explaining why.
- Do not expose, commit or overwrite secrets. Use `dotnet user-secrets` or environment variables locally; never `appsettings.json`.

## Verification

Use risk-based verification. Run checks relevant to the change:

- `dotnet build -warnaserror` — compile and analyzers.
- `dotnet format --verify-no-changes` — style.
- `dotnet test --project tests/Wfe.ArchitectureTests` — after any change to project references or new types.
- `dotnet test --project tests/Wfe.Engine.Tests` — after any engine change (coverage target 90 percent).
- `dotnet test --project <test project> --filter-method <pattern>` — targeted handler or integration tests. All tests: `dotnet test --solution Wfe.sln`.

Integration tests need Docker running (Testcontainers). Never claim a check passed unless it was actually run successfully. Report failures, unverified behaviour and remaining risks honestly.

## Completion Criteria

Before considering a feature complete:

- Its "Done when" test and tenant-isolation tests exist and pass.
- Architecture tests pass, and no forbidden reference or package was added.
- Contracts, the generated `Wfe.Client` and the portal screens agree.
- English and Arabic labels exist, and the screen works in the iframe test page.
- Changed files have been reviewed for security issues, secrets and unintended changes.
- `docs/build-plan.md` is updated. Report changes, checks run and known limitations.

## Instructions, Rules and Skills

- **Root `CLAUDE.md`:** repository-wide policy and project context.
- **`docs/architecture/`:** binding architecture. Do not copy its content into instruction files; reference it.
- **`.claude/rules/`:** short, path-scoped constraints per layer, each pointing to its architecture doc.
- **`.claude/skills/`:** repeatable procedures (`init-project`, `implement-feature`, `add-endpoint`, `add-node-type`, `add-migration`, `add-page`).
- **Project-level `CLAUDE.md`:** only for an Application feature area (for example `Wfe.Application/Instances/`) with business rules that need persistent guidance.

Before creating a new instruction file, check whether an existing one covers the requirement. Keep each `SKILL.md` under 200 lines and each architecture doc under 150 lines.
