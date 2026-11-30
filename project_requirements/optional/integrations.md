# Integrations

Contract details are in `docs/architecture/contracts.md`. Never put real secrets in this file.

## Host Application → Engine (REST)

- Start an instance with trigger key, entity id, entity data and an idempotency key (features 14–15; see `open_questions.md`, Q8).
- Send external events through `POST /api/v1/runtime/instances/{id}/signals` (feature 24).
- Complete asynchronous system actions through `POST /api/v1/runtime/system-tasks/{callId}/result` (feature 22).
- Inbox and task actions on behalf of end users (feature 17).
- Sync users and role assignments by API or CSV (feature 8).
- Request embed tokens (feature 25).
- Authenticated with an API key per tenant client (feature 5). Host apps can use the generated `Wfe.Client` NuGet package or the OpenAPI document.

## Engine → Host Application (webhooks)

- **System-task connectors** (feature 22): the engine calls a registered connector action with request mapping. The host returns 200 with the output, or 202 and calls back later. Calls are HMAC-signed (`X-Wfe-Signature`), retried with backoff, logged in `ConnectorCallLog`, and SSRF-checked.
- **Assignee resolver** (feature 29): the engine asks the host who should receive a task.
- **Event subscriptions** (feature 23): delivered from the outbox at least once, with a unique `eventId` for deduplication. Event types include `instance.started`, `instance.completed`, `instance.faulted`, `task.created`, `task.completed`, `task.reassigned`, `sla.warning`, `sla.breached`.
- Supported connector auth: none, API key header, bearer token, OAuth2 client credentials, basic.

## Email

Verification links (feature 2), password reset (feature 3), invitations (feature 4) and notification-node emails from bilingual templates (feature 23). **Undecided:** email provider (SMTP or an API service).

## Identity Provider

Company SSO in feature 36. The portal identity approach is open (`open_questions.md`, Q4). **Undecided:** which IdPs must be supported (OIDC, SAML).

## Embedding (iframes)

Host pages frame `Wfe.Portal /embed/*` using an embed token. The pages communicate through `postMessage` with an explicit origin and an allow-listed message catalog. The sample host page used in the exit gates is part of the test assets.

## Future

RabbitMQ may replace direct outbox delivery behind the same interface (ADR-005).
