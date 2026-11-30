# Domain Layer — Wfe.Domain

## Responsibility

Holds the engine's entities, value objects, enums and domain rules that must
always be true (invariants). It knows nothing about databases, HTTP, JSON
libraries, Hangfire or tenants' business concepts.

## Rules

1. No package references. Only the .NET base library.
2. No attributes from EF Core or System.Text.Json. Mapping lives in Infrastructure.
3. Entities protect their own invariants. State changes go through methods
   (`task.Complete(outcome, userId, clock)`), not public setters.
4. Use private setters and a private parameterless constructor for EF.
5. Every tenant-owned entity implements `ITenantOwned` (`Guid TenantId`).
6. Every entity that can change concurrently has a `Version` concurrency token
   (`uint`/`byte[]`, mapped in Infrastructure).
7. Time is passed in (`DateTimeOffset now` or `IClock` parameter). Never call
   `DateTime.Now` inside the domain.
8. Throw `DomainException` (with an error code) for broken invariants. Do not
   return HTTP-style errors from here.
9. No business vocabulary. Write `EntityType`, `Role`, `Outcome`, never
   `Claim`, `Policy`, `Lawyer`, `Department`.

## Core entities (aggregate roots in bold)

| Entity | Purpose |
|---|---|
| **Tenant** | A customer company: code, profile, brand colour, status (Pending, Active, Suspended), environment (Sandbox, Live). The tenant itself, so not `ITenantOwned`. |
| EmailVerification | Hashed link token and 6-digit code that activate a Pending tenant (single use, expires, revoked after 5 wrong codes). |
| PortalUser | Company portal user. ASP.NET Core Identity type in Infrastructure (ADR-014); use cases reach it through `IPortalUserAccounts`. |
| PortalSession | One signed-in browser: hashes of the current and previous refresh token, idle and absolute expiry, end reason (ADR-018). |
| PasswordReset | Hashed single-use reset link of a portal user (30 minutes, revoked by a newer one). |
| ApiClient | A host app credential for a tenant (hashed key, scopes). |
| **EntityType** | Registered business record type, fields as JSON schema, version. |
| **Connector** | Host webhook endpoint: URL, auth type, timeout, retry policy. |
| **WorkflowDefinition** | Name, key, entity type, trigger, active version id. |
| WorkflowVersion | Definition JSON, number, status, published by/at. |
| **WorkflowInstance** | One run for one entity record: version, status, variables. |
| InstanceToken | Current position(s) in the graph; several when parallel. |
| WorkTask | Human task: node, assignee, allowed outcomes, due date, status. |
| Timer | Scheduled wake-up: due at, kind (SLA, Wait, Escalation), payload. |
| InstanceHistory | Append-only audit row: from node, to node, actor, data snapshot. |
| OutboxEvent | Event or webhook call waiting for delivery. |
| UserMirror / RoleMirror | Users and roles synced from host or claims. |
| WorkingCalendar | Working days, hours, holidays per tenant (for SLA). |

`WorkflowVersion` belongs to `WorkflowDefinition`. `InstanceToken`, `WorkTask`
and `Timer` belong to `WorkflowInstance` and change only through it.

## Status enums

- `VersionStatus`: Draft, Published, Active, Suspended, Retired.
- `InstanceStatus`: Running, Waiting, Completed, Cancelled, Faulted, Suspended.
- `TaskStatus`: Open, Claimed, Completed, Cancelled, Expired, Reassigned.
- `TimerKind`: Sla, Wait, Escalation, Reminder, Retry.

Add values only at the end. Never renumber (they are stored as ints/strings).

## Invariants to enforce in entities

- A Published/Active version cannot be edited. Only cloned.
- Only one Active version per definition.
- An instance keeps the `WorkflowVersionId` it started with.
- A task can be completed once, only with one of its allowed outcomes, only by
  its assignee or someone with the delegated/override permission.
- A completed or cancelled instance accepts no more events.
- History rows are never updated or deleted.

## Value objects

`Assignee` (Type: User | Role | Group | Resolver, Value), `Outcome` (Key, Label),
`SlaPolicy` (Duration, CalendarId, OnBreach action), `RetryPolicy`,
`EntityRef` (EntityType key + external Id). Immutable records with validation
in the constructor.

## Domain events

Entities raise events into an internal list (`DomainEvents`), for example
`TaskCreated`, `TaskCompleted`, `InstanceCompleted`, `SlaBreached`.
Application turns them into `OutboxEvent` rows inside the same transaction.
Domain events are internal. Public event shapes live in `Wfe.Contracts`.

## What does NOT go here

Repositories, DbContext, DTOs, validation of API input, definition JSON parsing,
rule evaluation, HTTP calls, logging.
