---
name: add-page
description: Add a Blazor Server page to Wfe.Portal, Wfe.Admin or the /embed area, using shared components and the generated API client.
---

# Add Page

Read `docs/architecture/portals-and-embedding.md` first, then the design kit entry point `project_requirements/design/CLAUDE.md`.

## 1. Inspect

- Find the screen's design doc (`project_requirements/design/docs/design/09`–`13`) and its screenshots in `project_requirements/design/reference/screenshots/` (see `INDEX.md`). If no screen doc exists, build from the page template (doc 04) and component rules (doc 07).

- Decide the app: `Wfe.Admin` (platform owner), `Wfe.Portal` (tenant users) or `Wfe.Portal /embed/*` (host app end users in an iframe).
- Identify the API endpoints it uses and read their real contracts in `Wfe.Contracts`. If an endpoint is missing, add it first with `add-endpoint`.
- Check `Wfe.UI.Components` for existing components (`TaskInbox`, `TaskForm`, `InstanceTimeline`, `HistoryGrid`, `OutcomeButtons`, `ProblemDetailsAlert`, `WorkflowDesigner`).

## 2. Build

1. **Page:** a `.razor` file with `@page`, the Interactive Server render mode, and `[Authorize(Policy = ...)]` matching the API permission. Embed pages use the minimal embed layout.
2. **Components:** put screen-specific parts next to the page. Anything used by two screens goes in `Wfe.UI.Components`.
3. **Data:** inject `Wfe.Client` interfaces. A portal "service" may only wrap client calls for UI state, with no business logic.
4. **Look:** use `MainLayout` and the page template (design doc 04). Use theme tokens only (doc 02). Choose button colour by meaning (doc 05) and icons from the icon map (doc 06). Implementation patterns are in doc 14. Do not copy prototype HTML; rebuild it with the chosen component library.
5. **Text:** add every string to the English and Arabic resource files. Use logical CSS properties so RTL works.
6. **Navigation:** add the menu entry, hidden for users without the permission. The API still enforces it.

## 3. States

Handle loading, empty, error (ProblemDetails `code` mapped to a translated message), forbidden, and success. Show only the actions and outcomes the API returns as allowed.

## 4. Embed Pages (when applicable)

- Exchange the embed token for a session and strip it from the URL.
- Use the tenant theme (colors, logo, font, RTL).
- Send only allow-listed `postMessage` events (`wfe:ready`, `wfe:task-completed`, `wfe:resize`, `wfe:token-expiring`) with an explicit `targetOrigin`.

## 5. Verify

- The page renders in English and Arabic (RTL) at 390, 768, 1280 and 1440 px (design doc 08) and matches the reference screenshots.
- The design review checklist (`project_requirements/design/docs/design/16-design-review-checklist.md`) passes.
- It works inside the iframe test page; embed pages are refused for an origin that is not allowed.
- It works end to end against the running `Wfe.Api`.
- bUnit tests cover complex component behaviour.
- Dispose subscriptions, timers and SignalR handlers.
