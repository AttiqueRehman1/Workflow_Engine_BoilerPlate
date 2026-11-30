# Build Plan

The maintained tracker for the 36 features. Source: `project_requirements/source/` (build sequence PDF and phase-plan spreadsheet, dated 2026-11-24). Phase placement follows the spreadsheet and part 1 of the PDF (see `project_requirements/open_questions.md`, Q1).

Rules:
- A feature starts only when every feature in "Needs" is Done.
- A feature is Done when its "Done when" test passes as an automated test.
- A phase is done when its exit gate passes as a scenario test. Stop for review before starting the next phase.
- Status values: Not started, In progress, In review, Done, Blocked. Size is relative effort (S, M, L).
- "Ref" is the feature id in the Feature Requirements document (F1–F27).

## Phase 1 — Foundation and Onboarding

Goal: a company can register, sign in and describe its product.

| # | Feature | Needs | Ref | Size | Done when | Status |
|---|---|---|---|---|---|---|
| 1 | Project foundation | — | F18, F20, F22 | M | The empty portal runs in English, Arabic and an iframe. A test proves one company cannot read another's data. | Done |
| 2 | Company registration | 1 | F23 | M | A new company becomes Active through the email link. A duplicate email is rejected. An unverified company cannot sign in. | Done |
| 3 | Login and sessions | 2 | F24 | M | The admin signs in inside the iframe. Lockout and reset work. | Not started |
| 4 | Portal users, roles and invitations | 3 | F21 | M | A Viewer cannot edit. A disabled user cannot sign in. | Not started |
| 5 | API clients | 4 | F21 | S | A call with a valid key works. A wrong scope returns 403. | Not started |
| 6 | Entity types | 4 | F2 | M | The Endorsement entity is saved. A change creates version 2. | Not started |
| 7 | Modules, sub-modules and triggers | 6 | F1 | M | Policy Management, Endorsement and EndorsementSubmitted exist. | Not started |

Exit gate: a new company registers, verifies its email, signs in inside an iframe, invites a Designer, and creates an entity, a module, a sub-module and a trigger. A second company sees none of it. The audit log shows every change.

## Phase 2 — People and Designer

Goal: a company can design, publish and activate a workflow.

| # | Feature | Needs | Ref | Size | Done when | Status |
|---|---|---|---|---|---|---|
| 8 | Org units, roles, groups and users | 5 | F3 | M | Branch B1 with an Approver exists. Repeating a sync changes nothing. | Not started |
| 9 | Rules and conditions | 6 | F5 | M | The premium rule gives the right answer on sample data. A rule with an unknown field is rejected. | Not started |
| 10 | Workflow designer core | 7, 9 | F4, F6 | L | The Endorsement flow is drawn, saved and reloaded identically. | Not started |
| 11 | Outcomes and routing | 10 | F7 | M | The correction loop can be drawn. A Decision without `else` is flagged. | Not started |
| 12 | Assignment rules | 8, 10 | F8 | M | The preview shows the Approver of Branch B1. | Not started |
| 13 | Publish validation and lifecycle | 11, 12 | F15 | L | An invalid flow is blocked with clear messages. Activating version 2 suspends version 1. | Not started |
| 14 | Workflow selection | 13 | F16 | M | Motor and Marine bindings choose correctly. A duplicate is rejected. | Not started |

Exit gate: an admin draws the Endorsement flow with human tasks, a decision and a correction loop, validates it, has it reviewed, publishes and activates it.

## Phase 3 — Runtime Core

Goal: workflows run and users work on tasks.

| # | Feature | Needs | Ref | Size | Done when | Status |
|---|---|---|---|---|---|---|
| 15 | Start and run instances | 14 | F17 | L | The same idempotency key twice creates one instance. The flow stops at the first task. | Not started |
| 16 | Runtime assignment | 15 | F8 | M | A task reaches the Approver. A correction task reaches the submitter. | Not started |
| 17 | Task inbox and actions | 16 | F9 | L | Two users completing at once gives one success and one clear error. | Not started |
| 18 | Task forms | 17 | F26 | M | The approver sees the chosen fields. A missing required field blocks completion. | Not started |
| 19 | History and timeline | 15 | F18 | M | Every step of the three test runs appears with actor and time. | Not started |
| 20 | Instance control | 15 | F17 | S | A cancelled instance has no open tasks. | Not started |
| 21 | Basic dashboard | 17, 19 | F19 | S | Counts match the test runs. | Not started |

Exit gate: the Endorsement flow runs from API start to the end in three ways: approve; return for correction, resubmit, approve; premium above 5,000 through the senior approver.

## Phase 4 — Integration and Time

Goal: the engine talks to host applications and waits for outside events.

| # | Feature | Needs | Ref | Size | Done when | Status |
|---|---|---|---|---|---|---|
| 22 | Connectors and system actions | 15 | F13 | L | The apply-endorsement action completes asynchronously. A failed call is retried. | Not started |
| 23 | Events, notifications and outbox | 17 | F14 | L | The host receives TaskCreated once, even after a restart. | Not started |
| 24 | Wait, timers and external events | 15 | F11 | L | A customer signal resumes the flow. Silence ends it as Expired (tested with a short timeout). | Not started |
| 25 | Embeddable widgets | 17, 19, 21, 23 | F25 | L | The embedded inbox works in a sample host page. An origin that is not allowed cannot frame it. | Not started |

Exit gate: the full Endorsement example runs: approval, send to customer, wait, customer accepts, apply, end. A silent customer expires. The sample host page receives taskCompleted.

## Phase 5 — Control and SLA

Goal: late and failed work is handled.

| # | Feature | Needs | Ref | Size | Done when | Status |
|---|---|---|---|---|---|---|
| 26 | Business calendars and SLA | 17, 23, 24 | F10 | L | A breach escalates to the Senior Approver. Weekends and holidays are skipped. | Not started |
| 27 | Delegation | 17 | F9 | S | A task created during leave goes to the delegate. | Not started |
| 28 | Failure recovery | 22 | F17 | M | Retry completes a failed instance. | Not started |
| 29 | Advanced assignment | 22 | F8 | M | Ten tasks spread evenly over three users. | Not started |

Exit gate: an approver task with a 2-working-day SLA sends a reminder 4 hours before the deadline and escalates at breach. A connector that failed all retries is retried by an operator and completes.

## Phase 6 — Advanced

Goal: bigger processes and faster onboarding.

| # | Feature | Needs | Ref | Size | Done when | Status |
|---|---|---|---|---|---|---|
| 30 | Parallel approvals | 15 | F12 | L | The flow continues only after both reviews are approved. | Not started |
| 31 | Sub-workflows | 30 | F12 | M | The parent waits for the child's result. | Not started |
| 32 | Reports | 26 | F19 | M | The SLA report matches the test data. | Not started |
| 33 | Version compare, rollback, import and export | 13 | F15 | M | An older version is re-activated. An invalid import is blocked. | Not started |
| 34 | Workflow templates | 13 | F27 | M | A Marine endorsement is created from a template. | Not started |
| 35 | Move-to-node repair tool | 19, 28 | F17 | S | A stuck test instance moves to the chosen node. | Not started |
| 36 | Single sign-on and two-factor | 3 | F24 | M | A user signs in with a company account. A role that requires two-factor is prompted. | Not started |

Exit gate: a Marine endorsement created from a template runs surveyor and finance reviews in parallel and continues only when both approve. Two versions are compared side by side and an older one is re-activated.
