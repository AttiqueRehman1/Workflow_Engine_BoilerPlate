# Functional Requirements

Thirty-six features in build order. Dependencies, "Done when" tests and status are in `docs/build-plan.md`. "Ref" values (F1–F27) point to the Feature Requirements document, which is not yet in this package (see `open_questions.md`, Q2).

**Rules for every feature:** filter every query by company; write configuration changes to the audit log; give every label in English and Arabic; make every screen work inside an iframe; add the endpoint to the OpenAPI file; add automated tests.

## Phase 1 — Foundation and Onboarding

1. **Project foundation.** Every table carries a company id and every query filters on it. Configuration changes are written to an audit log. The portal shell supports English, Arabic and RTL, signs in with tokens and can be framed by allowed origins. All API errors use one format, and an OpenAPI file is published.
2. **Company registration.** A public page collects company name, country, time zone, language, admin name, email, password and acceptance of terms. The company is created as Pending with its first user as Company Admin. A verification email link makes it Active. A checklist guides the first setup steps. Includes field validation, duplicate checks, rate limiting and a bot check.
3. **Login and sessions.** Email and password return an access token and a refresh token, both sent in headers (iframes may block third-party cookies). Accounts lock after repeated failures. Password reset uses a one-time email link. Users can see and end their sessions.
4. **Portal users, roles and invitations.** The admin invites by email with a portal role: Company Admin, Designer, Reviewer, Operator or Viewer. The invitee sets a password from the link. Admins can disable users. Every screen and endpoint checks the role.
5. **API clients.** The admin creates a client, sees the key once, picks scopes (for example `instances:start`, `tasks:complete`) and can add an IP allow-list and an expiry date. Only the key's hash is stored.
6. **Entity types.** The admin or host registers an entity (for example Endorsement) with fields: key, label, type, required, allowed values. Changes create a new version. A field used by a published workflow cannot be removed.
7. **Modules, sub-modules and triggers.** A three-level tree, for example Policy Management → Endorsement → trigger `EndorsementSubmitted`. Each trigger is tied to one entity type and marked mandatory or optional, and can be deactivated.

## Phase 2 — People and Designer

8. **Org units, roles, groups and users.** An org tree, roles and groups. Runtime users are synced from the host by API or CSV upload, and repeating a sync changes nothing. Role assignments can be limited to an org unit and to dates.
9. **Rules and conditions.** Expressions such as `premiumDelta > 5000 && lob == 'MotorComprehensive'` over entity fields, instance variables and the last outcome. Rules can be saved by name and tried in a test panel. A rule that does not parse or uses an unknown field cannot be saved.
10. **Workflow designer core.** A canvas with Start, Human task, Decision and End nodes joined by arrows, and a property panel per node. The drawing is one JSON document saved as a Draft. Zoom, undo and copy are included.
11. **Outcomes and routing.** Human nodes list outcomes (label, comment-required flag). Each outcome leads to a node, back to the previous actor, or to an end. Decision nodes use rules and always have an `else` path. A loop limit stops endless cycles.
12. **Assignment rules.** Per human node: specific user, role, group, head of the entity's org unit, or previous actor, with a fallback. A preview shows who would receive the task for a sample record.
13. **Publish validation and lifecycle.** Statuses per the plan: Draft, InReview, Published, Active, Suspended, Inactive (see `open_questions.md`, Q3). Publishing checks for unreachable nodes, dead ends, a missing `else`, bad rules, missing roles and empty mandatory settings. A reviewer approves or rejects. Activating a version suspends the previous one, and running instances finish on their version. Versions can be cloned. The JSON is compiled into read tables at publish.
14. **Workflow selection.** Each workflow is bound to a trigger with an optional criteria rule, and the most specific match wins. Two active workflows with identical criteria are blocked. With no match, a mandatory trigger returns an error and an optional trigger lets the host continue.

## Phase 3 — Runtime Core

15. **Start and run instances.** The host starts a workflow with the trigger key, entity id, entity data and an idempotency key. The engine selects the workflow, saves a data snapshot and runs nodes until a human task or the end. All routing is server-side. By default only one open instance exists per record and workflow.
16. **Runtime assignment.** When a human node starts, the assignment rule produces candidates. Role and group tasks are shared until claimed. Return-to-previous-actor reads the history. A fallback applies when nobody matches.
17. **Task inbox and actions.** List tasks for the user, their roles and groups, with filters and paging. Claim, release, complete with an outcome, reassign, and add comments or document references. A version number prevents double completion.
18. **Task forms.** The designer picks entity fields per human node (read-only, editable or required), with order, sections and show-when rules. Completion checks required fields and saves edited values to the snapshot.
19. **History and timeline.** Every move writes an append-only row (from node, to node, event, outcome, actor, comment, data snapshot). A timeline per instance shows step durations.
20. **Instance control.** Query status, suspend, resume and cancel with a reason. Cancelling closes open tasks. Each action is recorded in the history.
21. **Basic dashboard.** Instances by status per workflow, and open tasks per user and role, from database views.

## Phase 4 — Integration and Time

22. **Connectors and system actions.** Connectors (URL, authentication, timeout, retry rules, signing secret) and actions with request and response mapping. A System action node calls one action; the host replies at once or calls back later. Calls are signed, retried and logged.
23. **Events, notifications and outbox.** Every state change writes an outbox event in the same transaction. A publisher delivers to subscribed URLs with retries and a unique event id. Notification nodes send email or in-app messages from bilingual templates with placeholders.
24. **Wait, timers and external events.** A Wait node waits for a duration, a date or an external event sent through the signals endpoint. A timeout has its own next step. Timers are stored and survive restarts.
25. **Embeddable widgets.** Allowed origins per company. The host backend requests a short-lived embed token for one user and widget. Widgets: Task Inbox, Task Detail, Instance Timeline, Dashboard, Designer. The iframe and host exchange `postMessage` events. Company theme and language are applied.

## Phase 5 — Control and SLA

26. **Business calendars and SLA.** Working hours per weekday and public holidays. Per human node: a duration (hours, days or working days), a reminder before breach and an escalation at breach. Actions: notify, escalate, reassign, apply an outcome automatically, call a connector. The clock can pause while waiting for the customer. Warnings and breaches raise events and are recorded in history.
27. **Delegation.** A user or admin hands work to another user for a date range, optionally for one role. New tasks go to the delegate while the delegation is valid, and history shows the delegation.
28. **Failure recovery.** When all retries of a system action fail, the instance fails. Operators see a failure list, fix the cause and retry the failed step, or reassign tasks. All actions are audited.
29. **Advanced assignment.** Round-robin, least-loaded, and host resolver (ask the host through a connector).

## Phase 6 — Advanced

30. **Parallel approvals.** Parallel split and join with a policy: all, any one, or N of M. A single human task can have several assignees with a policy: any one, all, majority or quorum.
31. **Sub-workflows.** A node starts another workflow as one step, maps inputs in and results back, and waits. Cancelling the parent cancels the child.
32. **Reports.** SLA compliance, average and longest time per node, most-looped paths, failures. Filters: date, workflow, module, role. Export to CSV or Excel, and available by API.
33. **Version compare, rollback, import and export.** Side-by-side differences, re-activation of an older version, and JSON export and import checked by publish validation.
34. **Workflow templates.** The platform owner publishes templates with required roles and fields. A company maps placeholders to its own roles and fields and gets a Draft. Companies can save private templates.
35. **Move-to-node repair tool.** An operator with the repair permission moves an instance to a target node with a reason. Old tasks close, new ones are created, and history and audit are written.
36. **Single sign-on and two-factor.** Connect the company's identity provider. Two-factor can be required for chosen portal roles.
