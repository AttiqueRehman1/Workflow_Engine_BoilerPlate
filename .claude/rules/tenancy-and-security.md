---
description: Tenant isolation, authentication, secrets and outbound-call safety rules that apply to all source code.
paths:
  - "src/**/*.cs"
  - "src/**/*.razor"
---

# Tenancy and Security Rules

Read `docs/architecture/multi-tenancy-and-security.md` before changing authentication, authorization, tenant resolution, API keys, connectors or embedding.

- `TenantId` is resolved once per request or job into `ITenantContext`. Never read it from a body, query string or UI state.
- Every new tenant-owned entity implements `ITenantOwned`, and every new list endpoint or repository gets a tenant A/B isolation test.
- Authorization is policy-based and enforced on the server. Task actions also check assignee, role or group, delegate, or `task.override`. Hidden buttons are not security.
- API keys: store only the prefix and a SHA-256 hash, and show the full key once.
- Connector credentials and HMAC secrets are encrypted with Data Protection, masked in API responses and never logged.
- Outbound connector calls are HTTPS, HMAC-signed, time-limited and SSRF-checked (block private, loopback, link-local and metadata ranges).
- Never log secrets, tokens, webhook bodies or entity fields marked `sensitive`.
- Anonymous endpoints are limited to those `api-host.md` allows. Any new one needs explicit approval.
