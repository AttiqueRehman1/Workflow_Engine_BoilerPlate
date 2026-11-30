---
description: UI-only, localization, RTL, iframe-embedding and state-handling rules for the Blazor portals and shared components.
paths:
  - "src/Hosts/Wfe.Admin/**"
  - "src/Hosts/Wfe.Portal/**"
  - "src/Clients/Wfe.UI.Components/**"
---

# Portal and UI Rules

Read `docs/architecture/portals-and-embedding.md` before changing UI code.
For how a screen looks and behaves, follow the design kit: start at `project_requirements/design/CLAUDE.md`, read the `docs/design/` files its read-order table names for the task, and compare against `reference/screenshots/` (desktop and mobile). The architecture and its ADRs win on structure and library choice.

- Colours, spacing, radius and fonts come only from `theme-tokens.css` (copied from `project_requirements/design/reference/theme-tokens.css`). No hard-coded hex values in `.razor` or component CSS.
- Use the page template, button semantics and icon map from the design kit (docs 04, 05, 06). Do not create one-off layouts.
- Before you call a screen done, run the design review checklist (`docs/design/16-design-review-checklist.md`).

- Portals reference only `Wfe.UI.Components`, `Wfe.Client` and `Wfe.Contracts`. No Application, Infrastructure, Domain or DbContext (ADR-007).
- No routing, rule or permission decisions in the UI. Show the outcomes the API allows and send the chosen one. The server's validation result is the truth.
- Components get `Wfe.Client` interfaces through DI and never call HttpClient directly.
- Use only the component library recorded in the ADR log. Do not mix libraries.
- Every user-visible string goes through localization resources with English and Arabic values. Layouts must work in RTL (logical CSS properties, no hard-coded left or right).
- Every screen handles loading, empty, error (map the ProblemDetails `code` to a translated message) and forbidden states.
- Every screen must work inside the iframe test page. `/embed/*` pages use the minimal layout, tenant theme, `postMessage` with an explicit `targetOrigin` and the allow-listed message catalog only.
- A component used by two screens moves to `Wfe.UI.Components`. Wrap the designer canvas behind the `WorkflowDesigner` component so the canvas library can be swapped.
- Dispose subscriptions, timers and SignalR handlers (`IAsyncDisposable`). Blazor Server circuits are long-lived.
- Complex components (designer validation display, task form rendering) get bUnit tests.
