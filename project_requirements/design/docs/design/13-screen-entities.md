# 13 — Screens: Entities and field builder

Responsibility: Entities master–detail page, field builder, new entity dialog, JSON schema dialog.
Screenshots: `13-entities-field-builder.png`, `14-entities-create-modal.png`.

## Concept
An entity is the record a workflow carries (Case, Policy, Endorsement). Its fields drive
start conditions, decision rules, forms shown to approvers and assignments.

## Page (`/design/entities`) — Master–detail page type (doc 04)
Header: breadcrumb Dashboard › Design › Entities; title "Entities"; description "An entity
is the record a workflow carries (a Case, a Policy). Its fields drive conditions, forms and
assignments." Actions: View JSON schema (Secondary, `data_object`), New entity (Primary, `add`).

### Left card — entity list (300 px)
Search entities on top. Items: icon tile, bold name, "{Module} · {n} fields", status badge.
Selected item: brand soft background, brand icon tile with white icon. Selecting loads
the detail on the right and updates the URL (`/design/entities/{key}`).

### Right card — entity detail
Card header: icon tile, entity name (h2), "Module: Cases · Key `case` · Version 3";
icon actions Duplicate, Delete.
Tabs (`RadzenTabs`): Fields (`view_list`) · Validation (`rule`) · Used by (`link`) · History (`history`).

**Fields tab** — toolbar: Search fields, "Add field" (Secondary sm, `add`) on the right.
Grid:
| Column | Content |
| --- | --- |
| Drag handle | `drag_indicator`; drag to reorder (order = form order) |
| Field label | Bold label |
| Key | camelCase key in code style; auto from label; locked after publish |
| Type | Type icon + name (doc 06): Text, Number, Decimal, Date, Yes/No, Dropdown, User, Role, File, Long text |
| Required | `RadzenSwitch` |
| Use in conditions | `RadzenSwitch` — only these fields appear in trigger and decision conditions |
| Actions | Edit · Delete |

"Add field" appends an editable row (label, key, type, switches) and focuses the label.
Edit opens a field dialog with type-specific settings: max length (Text), min/max and
decimals (Number/Decimal), options list (Dropdown), role filter (User), allowed file types
and size (File), default value, help text.

Card footer: "Unsaved changes are kept as a draft until you publish." + Discard (Ghost) +
Save changes (Primary). Leaving with unsaved changes asks to confirm.

**Used by tab** — lists triggers, workflows and conditions that reference this entity and
its fields. Deleting a field in use is blocked with a list of where it's used.

**History tab** — versions with who/when and a diff of fields added/removed/changed.

## New entity dialog (640 px)
Fields: Entity name*, Key* (camelCase, auto), Module*, Primary display field (shown in task
lists; available after fields exist), Description. Below, an overline "Field types available"
with the type chips for orientation. Footer: Cancel + Create entity (Primary, `add`).
After creation select the new entity and open the Fields tab with one empty row.

## JSON schema dialog
Navy code block with the entity's schema (key, version, fields with type, required,
conditional). Footer: Close (Ghost) + Copy (Secondary, `content_copy`).

## Empty states
- No entities: icon `database`, "Define your first entity", "Entities hold the data your
  workflows move between people.", "New entity".
- Entity without fields: inside the Fields tab, "Add the fields this record needs." + "Add field".

## Mobile
Entity list becomes a horizontal scroll strip; field grid becomes stacked cards with the
two switches side by side; tabs scroll horizontally; "New entity" becomes the FAB.
