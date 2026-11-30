# 11 — Screens: Modules

Responsibility: Modules list, create/edit dialog and delete confirmation.
Screenshots: `08-modules-list.png`, `09-modules-create-modal.png`, `10-modules-delete-confirm.png`.

## Concept
A module is a business area (Cases, Policies, Endorsements, Claims, Meetings). It owns
triggers, entities and workflows. It is the first thing a company creates.

## List page (`/design/modules`) — List page type (doc 04)
Header: breadcrumb Dashboard › Design › Modules; title "Modules"; description "A module is a
business area (Cases, Policies, Endorsements) that owns its triggers, entities and workflows."
Actions: Export (Secondary, `download`), New module (Primary, `add`).

Toolbar: Search modules · Status filter (All, Active, Inactive, Draft) · More filters · Refresh.

Grid columns:
| Column | Content |
| --- | --- |
| Module | Icon tile (module icon, colour by status family) + bold name + muted description |
| Code | `CASES` in code style |
| Triggers | Count, link to Triggers filtered by module |
| Entities | Count, link to Entities filtered by module |
| Workflows | Count |
| Status | `StatusBadge`: Active / Draft / Inactive |
| Last updated | "Today, 09:12" + "by {user}" (hidden on mobile) |
| Actions | View · Edit · Duplicate · Delete |

Footer: "Showing 1–5 of 5 modules" + pager. Default sort: last updated, newest first.
Clicking a row (not an action) opens the module detail (future: tabs for triggers, entities,
workflows, settings).

Empty state: icon `widgets`, "Create your first module", "Modules group the triggers,
entities and workflows of one business area.", button "New module".

## Create / edit dialog (640 px)
Title "New module" / "Edit module"; description "Group related triggers, entities and workflows."

| Field | Required | Component / rule |
| --- | --- | --- |
| Module name | Yes | Text, max 60 |
| Code | Yes | Uppercase letters, numbers, `_`; auto from name; hint "Used in API calls. Can't change after publishing."; read-only once any workflow is published |
| Description | No | Text area, max 250 |
| Owner department | No | Dropdown of departments |
| Reference prefix | No | e.g. `CS-`; hint "Instances are numbered CS-0001, CS-0002…" |
| Icon | Yes | Icon picker (8 icons from doc 06), default first |
| Active | — | `RadzenSwitch`, label "Active — triggers in this module can start workflows" |

Footer: Cancel (Ghost) + Save module (Primary, `save`). On success: close, toast
"Module saved", refresh the grid, keep the user's filters and page.

## Duplicate
Opens the same dialog prefilled with "{Name} (copy)" and code `{CODE}_COPY`; duplicates
entities and triggers as Draft, not workflows' published versions.

## Delete confirmation (440 px)
Red circle `delete` icon, title `Delete module "Cases"?`, text: "This removes 4 triggers,
3 entities and 2 workflows. Running instances keep their history. You can't undo this."
Field "Type CASES to confirm". Buttons: Cancel (Ghost) + Delete module (Danger) — the Danger
button validates the typed code on click. If running instances exist, block deletion and
offer "Deactivate module" instead.

## Permissions
Admin and Designer: full access. Others: page hidden from navigation.
