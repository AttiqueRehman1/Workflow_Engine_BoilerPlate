# Application Layer — Wfe.Application

## Responsibility

Orchestrates use cases: load data through ports, call the domain and the engine,
persist results, write history and outbox events, return contract DTOs.
It defines the interfaces (ports) that Infrastructure implements.

## Rules

1. References Domain, Engine and Contracts only. No EF Core, no ASP.NET Core,
   no Hangfire, no HttpClient.
2. One handler per use case. No "god services" like `WorkflowService` with
   40 methods.
3. No MediatR. Handlers are plain classes registered in DI:
   `ICommandHandler<TCommand, TResult>`, `IQueryHandler<TQuery, TResult>`.
4. Handlers return `Result<T>` for expected failures (not found, validation,
   conflict, forbidden). Exceptions are for bugs and infrastructure failures.
5. Every handler takes a `CancellationToken`.
6. Input validation uses FluentValidation validators next to the command.
7. Mapping to contract DTOs uses Mapperly or hand-written static mappers.
8. Every query and command is tenant-scoped through `ITenantContext`. Never accept
   `TenantId` from request bodies.

## Ports (interfaces defined here)

| Port | Implemented in Infrastructure by |
|---|---|
| `IUnitOfWork` | EF Core DbContext transaction |
| `IWorkflowDefinitionRepository`, `IInstanceRepository`, `ITaskRepository`, ... | EF repositories |
| `IOutbox` | Writes `OutboxEvent` rows in the current transaction |
| `IJobScheduler` | Hangfire client (enqueue / schedule only) |
| `IConnectorInvoker` | HttpClient + Polly + HMAC (used by Worker) |
| `IAssigneeResolver` | Local role lookup or host resolver webhook |
| `ITenantContext` | Resolved per request / per job |
| `ICurrentUser` | From JWT claims or API client identity |
| `IClock`, `IIdGenerator` | System clock, UUIDv7 generator |
| `INotifier` | SignalR hub push (best effort, never transactional) |

## The standard runtime flow (all runtime handlers follow it)

```
1. Load instance (+ tokens, open tasks, timers) with concurrency token
2. Load WorkflowModel for instance.WorkflowVersionId (cached, immutable)
3. Check permission (is the user allowed to act on this task?)
4. result = runtime.Handle(model, state, signal)
5. Apply result to aggregates (tasks, tokens, timers, status, variables)
6. Add InstanceHistory rows from result
7. Add OutboxEvents for events and connector calls
8. Schedule/cancel timers via IJobScheduler (after commit, see below)
9. unitOfWork.CommitAsync()  -- single transaction
10. Best-effort INotifier push after commit
```

Timers are stored as `Timer` rows in the transaction. The Worker's timer
poller or a post-commit hook schedules them in Hangfire, so a rollback never
leaves a ghost job.

## Concurrency

- Optimistic concurrency on `WorkflowInstance`. On conflict, retry the whole
  handler up to 3 times, then return `Conflict`.
- Completing the same task twice returns `Conflict`, not an exception.
- Commands from host apps may send an `Idempotency-Key`. Store processed keys
  per tenant for 24h and return the original result on repeats.

## Feature areas (folders)

- Management: Tenants, ApiClients, EntityTypes, Connectors, Roles/Users mirror,
  WorkflowDefinitions, Versions (create, edit draft, validate, publish,
  activate, suspend, retire, clone), Calendars.
- Runtime: StartInstance, SignalInstance (external event), CancelInstance,
  GetInstance, GetHistory, GetInbox, ClaimTask, CompleteTask, ReassignTask,
  DelegateTask, AddComment, UploadAttachmentRef.
- Delivery (called by Worker): DispatchOutbox, HandleConnectorResult,
  FireTimer, EscalateSla.

## Errors

Use a fixed catalog of error codes (`Errors.Instance.NotFound`,
`Errors.Task.OutcomeNotAllowed`, `Errors.Version.NotEditable`, ...).
The API maps `Result` errors to ProblemDetails. Codes are part of the public
contract, so never rename them.

## What does NOT go here

SQL, EF configuration, HTTP endpoints, Razor, Hangfire attributes, JSON
serializer settings, logging sinks, connection strings.
