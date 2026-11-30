# Backend Requirements

How the backend is built is defined in `docs/architecture/api-host.md`, `application-layer.md`, `engine-layer.md` and `worker-host.md`. This file states what it must do.

## API Capabilities

Three surfaces (ADR-008):

- `/api/v1/runtime/*` for host apps and embed pages: start instances, query status and history, send signals, cancel, inbox, claim, complete, reassign, async system-task results, embed tokens.
- `/api/v1/manage/*` for portal users: entity types, modules and triggers, org structure and users, rules, connectors, calendars, workflow definitions and the version lifecycle (`/validate`, `/publish`, `/activate`, `/suspend`, `/retire`, `/clone`), plus reports.
- `/api/v1/platform/*` for the platform owner: tenants, plans, API clients, templates.

Every portal feature must also be available through the API (ADR-007). The OpenAPI document per surface is the host-app developer documentation.

## Server-Side Business Logic

- All routing and rule evaluation happens on the server, in the pure `Wfe.Engine`.
- Workflow selection by trigger and criteria, with most-specific match (feature 14).
- Publish-time validation of definitions and rules. Expressions are never first parsed at runtime.
- Running instances always finish on the version they started with.
- Assignment strategies: user, role, group, head of org unit, previous actor, fallback, round-robin, least-loaded, host resolver.
- SLA due dates use business calendars (working hours and holidays).

## Input Validation and Error Behavior

- FluentValidation on every command. Request size limit 1 MB; JSON depth limit 32.
- Errors are RFC 9457 ProblemDetails with a stable `code` from the error catalog.
- Idempotency: `Idempotency-Key` on all runtime POSTs. Repeats within 24 hours return the original result.
- Concurrent completion of the same task returns `Conflict`.
- Rate limits per API client and tenant, based on the tenant's plan, with 429 and `Retry-After`.

## Authentication and Authorization

- Host apps: API key (`X-Api-Key`) with scopes, optional IP allow-list and expiry; optional end-user identity.
- Embed pages: short-lived embed JWT (5–15 minutes) scoped to tenant, user and widget.
- Portal users: see `open_questions.md`, Q4. The build plan uses built-in email and password with tokens; the architecture uses OIDC.
- Five portal roles (Company Admin, Designer, Reviewer, Operator, Viewer) mapped to permissions such as `workflow.design`, `workflow.publish`, `task.complete`.

## External Services and Integrations

See `optional/integrations.md`: outbound connectors (system tasks), assignee-resolver webhook, event subscriptions, email delivery, host user sync.

## Background Processing

Run by `Wfe.Worker` (ADR-006): timers and Wait timeouts, SLA reminders and escalations, outbox delivery with retries, connector calls, user sync, archiving and purging. Jobs are idempotent and survive restarts.
