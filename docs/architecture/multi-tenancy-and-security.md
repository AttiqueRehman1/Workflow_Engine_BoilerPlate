# Multi-Tenancy and Security

## Responsibility

How tenants are isolated, how every caller is authenticated and authorized,
and how secrets and outbound calls are protected. Applies to every layer.

## Tenant model

- A Tenant is one customer company. It owns API clients, users (mirrored), roles,
  entity types, connectors, calendars, workflows and instances.
- Anonymous sign-up, email verification and sign-in (ADR-017) resolve the tenant from
  the company code in the request, then set the tenant context once, like any other caller.
- `TenantId` is resolved once per request (Api) or per job (Worker) and stored
  in the scoped `ITenantContext`. Code never reads it from request bodies or
  query strings.
- Every tenant-owned entity implements `ITenantOwned`; EF global filters apply
  it automatically (see `persistence.md`).
- Cross-tenant access is only possible for platform admins on `/platform/*`,
  and every such access is audited.

## Caller types

| Caller | Credential | Resolves tenant from |
|---|---|---|
| Host app backend | API key (`X-Api-Key`) | ApiClient record |
| Host app on behalf of a user | API key + `X-Wfe-User` header or user JWT | ApiClient + user mirror |
| Embedded page | Embed token (JWT, 5-15 min) | `tenant_id` claim |
| Portal user | Wfe access token (ASP.NET Core Identity, ADR-014), valid only while its `sid` session is active (ADR-018) | `tenant_id` claim |
| Platform admin | Wfe access token with `platform-admin` role | none (cross-tenant) |
| Worker job | Job arguments | `TenantId` argument |

## API keys

- Format `wfe_<env>_<prefix>_<secret>`. Store only the prefix and a SHA-256
  hash of the secret. Show the full key once at creation.
- Keys have scopes (`runtime:read`, `runtime:write`, `manage:*`), optional IP
  allow-list, expiry and last-used timestamp.
- Rotation: two active keys per client allowed during rotation.

## Portal sessions (ADR-018)

- Refresh tokens rotate on every use and are stored only as hashes; a replayed old token ends the session.
- Five wrong passwords lock an account for 15 minutes, with the same error as a wrong password.
- Signing out, ending a session or resetting the password stops the session's access token at once.

## Authorization

- Policy-based (`[Authorize(Policy = Policies.ManageWorkflows)]`).
- Tenant permissions (stored per tenant role): `workflow.design`,
  `workflow.publish`, `instance.view`, `instance.cancel`, `task.complete`,
  `task.reassign`, `connector.manage`, `tenant.settings`.
- Task-level check in Application: the acting user must be the assignee, a
  member of the assigned role/group, a delegate, or hold `task.override`.
- Never trust the UI to hide buttons as security.

## Secrets

- Connector credentials and HMAC secrets encrypted with ASP.NET Core Data
  Protection; key ring stored outside the database (Key Vault / file share).
- Application secrets come from environment variables or a secret store, never
  `appsettings.json` or source control.
- Secrets are write-only in the API: returned masked (`****abcd`).

## Outbound calls (SSRF and integrity)

- Connector URLs must be HTTPS in production.
- Resolve the host and block private, loopback, link-local and metadata IP
  ranges unless the tenant has the on-premises flag.
- Every webhook request is HMAC-signed with a timestamp; host apps should reject
  signatures older than 5 minutes.

## Inbound protection

- Rate limits per API client and tenant (plan-based).
- Request size limits; JSON depth limit 32.
- Validate all definition JSON against the published schema before saving.
- Rule expressions are sandboxed (NCalc with allow-listed functions only,
  length and time limits).

## Browser security

- Portals: HTTPS only, HSTS, `SameSite=Lax` cookies, antiforgery on forms.
- Embed: `frame-ancestors` from tenant allow-list, `SameSite=None; Secure;
  Partitioned` cookies, `postMessage` with explicit origins only.
- CORS allows only configured origins, never `*` with credentials.

## Audit

- `InstanceHistory` records every runtime action with actor, time and data.
- A separate `AuditLog` records management actions (publish, activate, key
  created/rotated, connector changed, settings changed) with before/after.
- Audit tables are append-only.

## Data protection and privacy

- Entity type schema fields can be marked `sensitive`; they are masked in logs,
  history views and events unless the caller has `data.sensitive.read`.
- Support tenant data export and deletion (offboarding) through platform jobs.
