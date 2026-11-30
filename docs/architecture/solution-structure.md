# Solution Structure

## Layout

```
Wfe.sln
src/
  Core/
    Wfe.Domain/            Entities, value objects, enums, domain events
    Wfe.Engine/            Runtime interpreter, node executors, rule evaluation
    Wfe.Application/       Use cases, ports (interfaces), validation, tenant context
    Wfe.Contracts/         Public DTOs, requests, responses, event payloads
  Infrastructure/
    Wfe.Infrastructure/    EF Core, repositories, Hangfire, outbox, webhooks
  Hosts/
    Wfe.Api/               REST API + SignalR hub
    Wfe.Worker/            Background jobs host
    Wfe.Admin/             Platform-owner Blazor portal (UI only)
    Wfe.Portal/            Company Blazor portal + /embed pages (UI only)
  Clients/
    Wfe.Client/            Generated typed API client (NuGet for host apps)
    Wfe.UI.Components/     Razor Class Library shared by Admin and Portal
tests/
  Wfe.Engine.Tests/
  Wfe.Application.Tests/
  Wfe.Api.IntegrationTests/
  Wfe.ArchitectureTests/
docs/
  architecture/            These docs
```

## Allowed project references

| Project | May reference |
|---|---|
| Wfe.Domain | nothing |
| Wfe.Engine | Wfe.Domain |
| Wfe.Contracts | nothing |
| Wfe.Application | Wfe.Domain, Wfe.Engine, Wfe.Contracts |
| Wfe.Infrastructure | Wfe.Application (and transitively the core) |
| Wfe.Api | Wfe.Application, Wfe.Infrastructure, Wfe.Contracts |
| Wfe.Worker | Wfe.Application, Wfe.Infrastructure |
| Wfe.Client | Wfe.Contracts |
| Wfe.UI.Components | Wfe.Client, Wfe.Contracts |
| Wfe.Admin / Wfe.Portal | Wfe.UI.Components, Wfe.Client, Wfe.Contracts |

Anything not in this table is forbidden. `Wfe.ArchitectureTests` enforces it.
Hosts reference Infrastructure only to call its DI registration extension.

## Folder conventions inside a project

Organize by feature, not by technical type.

```
Wfe.Application/
  Workflows/          (CreateDefinition, PublishVersion, ActivateVersion ...)
  Instances/          (StartInstance, CancelInstance, GetInstance ...)
  Tasks/              (CompleteTask, ClaimTask, ReassignTask, GetInbox ...)
  EntityTypes/
  Connectors/
  Tenants/
  Common/             (Result, errors, paging, ITenantContext, IClock)
  Abstractions/       (repository and service ports)
```

Each feature folder holds its command/query, handler, validator and mapping.

## Naming

- Root namespace = project name (`Wfe.Application.Instances`).
- Commands: `StartInstanceCommand` + `StartInstanceHandler`.
- Queries: `GetInboxQuery` + `GetInboxHandler`.
- Interfaces start with `I`. One public type per file. File name = type name.
- Async methods end with `Async` and take a `CancellationToken` last.
- API routes: lowercase, plural nouns, kebab-case (`/entity-types`).
- DB tables: plural PascalCase (`WorkflowInstances`), schema `wfe`.

## Project settings (Directory.Build.props)

- `TargetFramework` net10.0, `Nullable` enable, `ImplicitUsings` enable.
- `TreatWarningsAsErrors` true in CI.
- Central package management (`Directory.Packages.props`). Do not set package
  versions in individual `.csproj` files.
- Analyzers: .NET analyzers at recommended level.

## Adding a new project

Only with a new ADR in `decisions.md`. Update this doc and the reference table
in `Wfe.ArchitectureTests` in the same change.

## Renaming

`Wfe` is the working prefix. If the product name changes, rename all projects and
namespaces in one dedicated commit with no other changes.
