# Portals and Embedding — Wfe.Admin, Wfe.Portal, Wfe.UI.Components, Wfe.Client

## Responsibility

User interfaces for two audiences, plus the pages host apps embed in iframes.
They contain UI only. All data and actions go through `Wfe.Api`.

| App | Users | Main screens |
|---|---|---|
| `Wfe.Admin` | Platform owner | Tenants, plans, API clients, usage, health, dead-letter queue |
| `Wfe.Portal` | Tenant admins and designers | Public (`AuthLayout`): registration wizard, email verification; signed in (`MainLayout`): entity types, connectors, roles, calendars, workflow designer, versions, instance monitor, task inbox, audit |
| `Wfe.Portal /embed/*` | Host app end users (iframe) | Inbox, task form, instance timeline, designer |

## Rules

1. Portals reference only `Wfe.UI.Components`, `Wfe.Client` and `Wfe.Contracts`.
   No reference to Application, Infrastructure, Domain or DbContext (ADR-007).
2. No server-side controllers, services or mappings that duplicate API logic.
   A portal "service" may only wrap `Wfe.Client` calls for UI state.
3. No routing or rule decisions in the UI. The UI shows the outcomes the API says
   are allowed and sends the chosen one.
4. The designer saves the definition JSON through the API and shows validation
   errors returned by `/validate`. The UI may pre-validate for UX, but the server
   result is the truth.
5. Every screen handles: loading, empty, error (ProblemDetails `code` mapped to a
   translated message), and forbidden states.
6. All text is localizable (English and Arabic, RTL support from day one).
7. Reuse first: a component used by two screens goes into `Wfe.UI.Components`.

## Tech choices

- Blazor Server for `Wfe.Admin` and `Wfe.Portal` (team skill, fast delivery).
- One UI component library across both portals: Radzen.Blazor (ADR-013). Do not
  mix libraries.
- Designer canvas: Blazor.Diagrams (final choice at feature 10, ADR-013) wrapped in a `WorkflowDesigner` component in
  `Wfe.UI.Components`. Keep it behind a component interface so it can be swapped
  for React Flow later without touching screens.
- Auth: ASP.NET Core Identity tokens in headers (ADR-014, ADR-018). `UserSession` (per circuit)
  keeps the access token in memory and the refresh token in encrypted browser storage, never in
  cookies. `AddWfeManageClientsForCircuits` builds the clients per circuit with `PortalApiHandler`,
  which adds the bearer token and refreshes it shortly before it expires. `MainLayout` shows
  signed-in pages only after the session is restored; pages marked `[AllowAnonymous]` render at once.

## Visual design

The look and behaviour of every screen are defined in the design kit at
`project_requirements/design/`. Start at its `CLAUDE.md`. It contains design tokens
(`reference/theme-tokens.css`), per-topic rules (`docs/design/01`–`16`), desktop and
mobile screenshots, and a clickable HTML prototype. This doc and the ADRs remain
binding on structure and library choice. If the kit assumes something different,
the architecture wins and the conflict goes into `open_questions.md`.

## Wfe.UI.Components (Razor Class Library)

Contains reusable, API-driven components: `WorkflowDesigner`, `TaskInbox`,
`TaskForm` (renders fields from the entity type schema), `InstanceTimeline`,
`HistoryGrid`, `OutcomeButtons`, `ProblemDetailsAlert`.
Components receive `Wfe.Client` interfaces through DI and never call HttpClient
directly.

## Wfe.Client

Generated from OpenAPI. Configured with base URL and an auth handler:
API-key handler for host apps, bearer-token handler for portals and embed.
Never edit generated code; extend with partial classes in a separate folder.

## Embedding flow (iframes)

```
1. Host backend -> POST /api/v1/runtime/embed-tokens
   {userId, roles, scope: "inbox" | "task:{id}" | "designer", ttlMinutes}
   authenticated with the tenant API key
2. Engine returns a short-lived signed JWT (5-15 minutes)
3. Host page renders <iframe src="https://portal/.../embed/inbox?token=...">
4. Embed page exchanges the token for a session, strips it from the URL,
   calls the API with it, and refreshes through postMessage when near expiry
```

Embed rules:
- `/embed/*` uses a minimal layout: no portal navigation, theme from tenant
  settings (colors, logo, font, RTL).
- Response header `Content-Security-Policy: frame-ancestors <tenant origins>`
  from tenant settings. Never `*`.
- Cookies used by embed pages: `SameSite=None; Secure; Partitioned`.
- Communication with the host page only through `window.postMessage` with
  explicit `targetOrigin` and an allow-listed message catalog:
  `wfe:ready`, `wfe:task-completed`, `wfe:resize`, `wfe:token-expiring`.
- The designer embed is allowed only for tokens with the `designer` scope.

## Performance

Blazor Server circuits are heavy in iframes. Measure early. If load or memory is
a problem, move `/embed/*` to a Blazor WASM app reusing the same components
(new ADR required). The API does not change.
