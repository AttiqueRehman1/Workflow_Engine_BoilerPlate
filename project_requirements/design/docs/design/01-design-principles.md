# 01 — Design principles and decisions

Responsibility: explain WHY the UI looks the way it does, so you can make consistent
choices for screens that are not specified yet.

## Who uses this product
| User | Goal | Design consequence |
| --- | --- | --- |
| Company admin | Registers company, sets up modules, triggers, entities, users | Clear setup path, forms with strong validation |
| Workflow designer | Builds and publishes workflows | Dense, efficient screens; keyboard friendly |
| Approver / task user | Acts on tasks (approve, reject, send back) | Very clear action buttons, few choices |
| Integrating developer | Connects their app through the API | Codes, keys and JSON visible and copyable |

## Decisions

### D1. Enterprise-neutral look, brand as the only accent
Government and insurance clients expect a calm, trustworthy interface. Surfaces are white
and light grey; one brand colour marks primary actions, active navigation and selection.
Reason: each company re-brands the portal (registration step 3), so the rest of the palette
must look correct with any brand colour.

### D2. Dark navy sidebar, light content
The sidebar (`--nav-bg`) is dark navy; the content area is light.
Reason: separates "where am I" (navigation) from "what am I doing" (content) at a glance,
and keeps the sidebar readable whatever brand colour the company picks.

### D3. Colour means status, never decoration
Green = success/active/approved, amber = warning/at risk/send back, red = error/destructive/
rejected/breached, blue (info) = in progress/informational, grey = draft/inactive/neutral.
Reason: workflow users scan for status. If colour is used decoratively, status is lost.

### D4. One page template for every screen (symmetry)
Breadcrumb → title + description (left) → actions (right) → content cards.
Reason: users learn the layout once; the agent builds screens faster and identically.
See doc 04.

### D5. Lists first, details in dialogs or drawers
Modules and triggers are lists with create/edit in a dialog or side drawer, so users keep
their place in the list. Entities use a two-pane master–detail layout because users edit
many fields of one entity at a time.
Rule of thumb: ≤ 8 fields → dialog; 9–20 fields or needs live preview → side drawer;
> 20 fields or nested data → full page or master–detail.

### D6. Explain the concept on the page
Each design page (Modules, Triggers, Entities) has a one-line description under the title
explaining what the concept is. Reason: companies configure the engine without training.

### D7. Guided setup for new companies
The dashboard shows a 5-step setup checklist until it is complete:
module → trigger → entity → workflow → API key. Reason: matches Phase 1 build order and
the engine's dependency order.

### D8. Show the integration
Wherever a code, key or event is defined, show how the client app uses it (e.g. the API
call preview in the trigger drawer). Reason: the engine is headless; the API is the product.

### D9. Mobile is for acting, desktop is for designing
Every screen works on mobile, but mobile is optimised for checking status and acting on
tasks. Heavy design work (workflow canvas) may show a "best on desktop" notice on phones.

### D10. Sandbox first
New workspaces start in Sandbox; a Sandbox/Live badge is always visible in the top bar.
Reason: prevents configuration experiments from affecting live processes.

## When something is not specified
1. Find the closest existing screen in `reference/screenshots` and follow its pattern.
2. Use the page template (doc 04) and component rules (doc 07).
3. Prefer fewer colours, fewer borders and fewer buttons.
4. Mention the decision you made in your reply so the team can review it.
