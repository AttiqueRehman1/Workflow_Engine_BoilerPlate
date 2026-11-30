# Project Requirements — Initialization Input

This directory is the input package that `init-project` reads once. After initialization, the maintained sources are `docs/architecture/`, `docs/build-plan.md` and the project `CLAUDE.md` files. Do not treat this directory as evolving project state.

## Contents

| File | Content |
|---|---|
| `project_overview.md` | Product purpose, users, goals, scope, constraints |
| `functional_requirements.md` | The 36 features: why each is needed and how it works, by phase |
| `database_requirements.md` | Main tables per feature, ownership, audit and retention |
| `backend/requirements.md` | API surfaces, runtime behaviour, integrations, background processing |
| `frontend/requirements.md` | Portals, screens, embedding, localization, states |
| `open_questions.md` | **Conflicts between the build plan and the architecture docs. Resolve these first.** |
| `optional/acceptance_criteria.md` | How "Done when" tests and exit gates are applied |
| `optional/security_and_permissions.md` | Portal roles, API scopes, tenant isolation |
| `optional/integrations.md` | Host-app API, webhooks, connectors, events, embedding |
| `optional/workflows_and_diagrams.md` | The Endorsement reference flow and lifecycle states |
| `optional/technical_preferences.md` | Points to the fixed stack in `docs/architecture/` |
| `optional/data_and_entities.md` | Placeholder for the missing Feature Requirements document (F1–F27) |
| `frontend/references/` | Put UI mockups or screenshots here |
| `design/` | **UI design kit** (entry point `design/CLAUDE.md`): tokens, layout, component, icon, responsive and RTL rules, screenshots, HTML prototype. Unlike the rest of this directory, it is read during every UI task. |
| `source/` | The original build-sequence PDF (plus a text extract) and the phase-plan spreadsheet |

## Precedence

1. `docs/architecture/` is binding for how things are built.
2. These requirement files define what is built.
3. When they conflict, `open_questions.md` records the conflict, and the user decides during `init-project`. The decision is recorded as an ADR.

If a detail is unknown, it is marked **Undecided**. Do not guess.
