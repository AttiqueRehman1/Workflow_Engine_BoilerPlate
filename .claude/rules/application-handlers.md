---
description: Use-case handler, port and transaction rules for Wfe.Application.
paths:
  - "src/Core/Wfe.Application/**"
  - "tests/Wfe.Application.Tests/**"
---

# Application Layer Rules

Read `docs/architecture/application-layer.md` before changing this project.

- References Domain, Engine and Contracts only. No EF Core, ASP.NET Core, Hangfire or HttpClient.
- One handler per use case (`StartInstanceCommand` + `StartInstanceHandler`), organized by feature folder. No MediatR.
- Handlers take a `CancellationToken` and return `Result<T>` with codes from the error catalog. Never rename an existing error code; codes are public contract.
- Validate input with a FluentValidation validator next to the command.
- Tenant comes only from `ITenantContext`. Never accept `TenantId` from a request body.
- Runtime handlers follow the standard ten-step flow in `application-layer.md`: one transaction writing state, `InstanceHistory` rows and `OutboxEvents`. Nothing is sent to the outside world inside the transaction. Timers are scheduled after commit.
- Optimistic concurrency conflicts are retried by the shared retry wrapper (three attempts), then return `Conflict`.
- Management changes write an `AuditLog` entry with before and after values.
- Map to contract DTOs with Mapperly or hand-written static mappers.
- If an Application feature area gains business rules that need persistent guidance, give that folder its own `CLAUDE.md`.
