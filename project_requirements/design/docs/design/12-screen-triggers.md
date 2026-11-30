# 12 — Screens: Triggers

Responsibility: Triggers list and the create/edit side drawer.
Screenshots: `11-triggers-list.png`, `12-triggers-create-drawer.png`.

## Concept
A trigger is the event that starts a workflow ("Case filed", "Endorsement submitted").
It belongs to one module, carries one entity, and links to one published workflow.

## List page (`/design/triggers`) — List page type (doc 04)
Header: breadcrumb Dashboard › Design › Triggers; title "Triggers"; description
"A trigger is the event that starts a workflow, such as "Case filed" or "Endorsement submitted"."
Actions: API docs (Secondary, `api`), New trigger (Primary, `add`).

Card toolbar, row 1: module filter chips — "All modules (12)", then one chip per module with
its icon and count. Active chip: brand soft background + brand border. Scrolls horizontally on mobile.
Row 2: Search triggers · Type (All, API call, Manual, Scheduled, Entity event) · Status · Refresh.

Grid columns:
| Column | Content |
| --- | --- |
| Trigger | `bolt` icon tile + bold name + event key in code style (`case.filed`) |
| Module | Module name |
| Type | Badge with icon: API call (brand, `api`), Manual (neutral, `touch_app`), Scheduled (purple, `schedule`), Entity event (info, `sync_alt`) |
| Entity | Entity name |
| Linked workflow | Link "Case intake v3"; muted "Not linked" if none |
| Fired (30d) | Count |
| Status | Active / Inactive |
| Actions | Edit · Test fire (`play_arrow`) · Duplicate · Delete |

Inactive or unlinked triggers use a grey icon tile.
Empty state: icon `bolt`, "Add your first trigger", "Triggers start workflows when your
app sends an event.", button "New trigger". If no module exists yet, the button reads
"Create a module first" and links to Modules.

## Create / edit drawer (side drawer, 560 px)
Title "New trigger"; description "Define the event that starts a workflow."
Sections with overline titles:

**Basics**
| Field | Required | Rule |
| --- | --- | --- |
| Trigger name | Yes | Full width |
| Module | Yes | Dropdown; changing it reloads the Entity list |
| Entity | Yes | Entities of the module; hint "The data passed into the workflow." |
| Event key | Yes | lowercase `module.event` format, auto from name, unique per company, monospace; hint "Your app sends this key to fire the trigger." |

**How is it fired?** — 2×2 radio cards with icon, title and one-line explanation:
API call · Manual · Scheduled · Entity event.
- Scheduled reveals: frequency (daily/weekly/monthly/cron), time, time zone.
- Entity event reveals: field + "changes to" value.
- Manual reveals: roles allowed to start it.

**Start conditions (optional)** — rows of Field / Operator / Value (3 columns) built from
the entity's fields marked "Use in conditions"; "Add condition" ghost button; AND between rows.

**Linked workflow** — dropdown of published and draft versions, e.g. "Case intake v3 (published)".

**Integration preview** — navy code block showing the call, updated live:
```
POST /api/v1/{companyCode}/triggers/{eventKey}/fire
{ "entityId": "CS-1042", "data": { ...fields }, "initiatedBy": "user-1029" }
```
with a Copy button.

**Active** switch.

Footer: Cancel (Ghost) · Test (Secondary, `play_arrow`) · Save trigger (Primary, `save`).
Test sends a sandbox event with sample data and shows a toast with the created instance
reference or the validation error.

Mobile: drawer becomes a bottom sheet; radio cards one column; condition rows stack.
