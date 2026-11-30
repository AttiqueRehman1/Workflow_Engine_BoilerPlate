# Public Contracts — Wfe.Contracts

## Responsibility

The public, versioned shapes that cross the engine boundary: API requests,
responses, webhook payloads and event payloads. Host apps consume them through
`Wfe.Client` (NuGet) or the OpenAPI document. Breaking them breaks customers.

## Rules

1. No references to any other Wfe project. No logic, only data shapes.
2. Use `sealed record` types with `init` properties.
3. Never expose domain entities or EF types through the API. Always map.
4. Ids are `Guid` (UUIDv7) as strings in JSON. Times are `DateTimeOffset` UTC.
5. JSON uses camelCase. Enums serialize as strings.
6. Nullable reference types reflect what is truly optional.
7. Every list endpoint returns `PagedResponse<T>` (items, page, pageSize, total)
   or a cursor page for large runtime lists.
8. Errors use RFC 9457 ProblemDetails with an extra `code` field from the error
   catalog.

## Versioning

- URL versioning: `/api/v1/...`. Namespaces mirror it: `Wfe.Contracts.V1`.
- Allowed in v1 without a new version: add optional fields, add endpoints, add
  new event types, add enum values (clients must tolerate unknown values).
- Breaking (needs v2): remove/rename fields, change types, make optional ->
  required, change meaning of a field or status.
- Deprecations get `[Obsolete]`, a `Deprecation` response header and at least
  6 months notice in the changelog.

## Folder layout

```
Wfe.Contracts/
  V1/
    Management/   EntityTypes, Connectors, Workflows, Versions, Roles, Calendars
    Runtime/      Instances, Tasks, Inbox, History, Embed
    Platform/     Tenants, Plans, ApiClients
    Events/       Event payloads sent to host apps
    Webhooks/     System-task request/response, assignee-resolver request/response
  Common/         PagedResponse, ProblemCodes, EntityRefDto
```

## Event envelope (sent to host apps)

```json
{
  "eventId": "0193...",
  "type": "task.created",
  "occurredAt": "2026-11-26T10:00:00Z",
  "tenantId": "...",
  "instanceId": "...",
  "workflowKey": "claim-approval",
  "entity": { "type": "Claim", "id": "C-2041" },
  "data": { }
}
```

Event types use `noun.verb` lowercase: `instance.started`, `instance.completed`,
`instance.faulted`, `task.created`, `task.completed`, `task.reassigned`,
`sla.warning`, `sla.breached`. Delivery is at-least-once, so host apps
deduplicate on `eventId`.

## System-task webhook contract

Request from engine to host: `{ callId, instanceId, nodeId, connectorKey,
entity, variables, attempt }`.
Host responds either:
- `200` with `{ "status": "completed", "output": { ... } }` (sync), or
- `202` and later calls `POST /api/v1/runtime/system-tasks/{callId}/result`
  (async).

## Assignee-resolver contract

Request: `{ instanceId, nodeId, rule, entity, variables }`.
Response: `{ "users": ["..."], "roles": ["..."] }`.

## Workflow definition JSON

The designer's save format is part of the contract. It carries `schemaVersion`.
Its JSON schema is published at `/api/v1/manage/schemas/workflow-definition`.
Changes follow `engine-layer.md` upgrade rules.

## Client generation

`Wfe.Client` is generated from the OpenAPI document of `Wfe.Api` on build
(NSwag or Kiota). Never hand-edit generated files. Portals and host apps use it.
