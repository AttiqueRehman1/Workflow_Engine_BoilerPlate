# Frontend Requirements

How the UI is built is defined in `docs/architecture/portals-and-embedding.md`. This file states what it must provide.

## Pages and Navigation

**Wfe.Admin (platform owner):** tenants, plans, API clients, usage, health, dead-letter queue, workflow templates.

**Wfe.Portal (company users):**
- Public: registration, email verification, sign-in, password reset, accept invitation.
- Onboarding checklist after first sign-in.
- Settings: portal users and roles, API clients, sessions, embed allowed origins and theme, business calendars.
- Product model: entity types and fields, modules, sub-modules and triggers.
- People: org tree, roles, groups, users (sync and CSV import), delegations.
- Design: rules with test panel, workflow designer, versions (review, publish, activate, clone, compare, import and export), bindings, templates.
- Runtime: task inbox, task detail with form, instance monitor and timeline, failure list, repair tool.
- Insight: dashboard, reports with CSV and Excel export.

**Wfe.Portal `/embed/*` (in host iframes):** Task Inbox, Task Detail, Instance Timeline, Dashboard, Designer.

## Layout and Key UI Elements

- The designer canvas has Start, Human task, Decision, End, System action, Wait, Notification, Parallel split and join, and Sub-workflow nodes, each added in its feature's phase. It has a property panel, zoom, undo and copy, and shows server validation errors.
- The task form renders entity fields (read-only, editable or required) with sections and show-when rules.
- The timeline shows step durations, actors and comments.

## Interactions and Forms

- Outcome buttons show only the outcomes the API allows. Comments are required where the outcome says so.
- Claim, release, reassign, comment and document reference on tasks.
- Show the API key once at creation, with a copy action.
- Inbox lists have filters and paging.

## Responsive Design

Desktop first for portal configuration screens. Inbox, task detail and timeline must also work at tablet and mobile widths because they are embedded in host apps. Breakpoints come from the design kit (`design/docs/design/08-responsive-web-mobile.md`): every page works at 390, 768, 1280 and 1440 px.

## Design Preferences and Theme

- English and Arabic, with full RTL from day one.
- Per-tenant theme for embed pages: colors, logo, font, direction.
- One component library across both portals (Radzen or Syncfusion, see `open_questions.md`, Q5).
- Visual design, screenshots and prototype: see the design kit in `project_requirements/design/` (entry point `design/CLAUDE.md`).

## Loading, Empty, and Error States

Every screen handles loading, empty, error (ProblemDetails `code` translated to a message), forbidden and success states. Live inbox updates arrive through SignalR and are followed by a REST refetch.
