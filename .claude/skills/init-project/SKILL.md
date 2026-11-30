---
name: init-project
description: Initialize the Headless Workflow Engine from its requirements and architecture docs. Use when the repository is still in its bootstrap state or the user explicitly requests reinitialization.
---

# Initialize Project

## 1. Read Inputs

Read once, in this order:

1. `docs/architecture/README.md`, then `decisions.md` and `solution-structure.md`. These are binding.
2. `project_requirements/project_overview.md`, `functional_requirements.md`, `database_requirements.md`, `backend/requirements.md`, `frontend/requirements.md`.
3. `project_requirements/optional/*`, any images in `project_requirements/frontend/references/`, and the UI design kit entry point `project_requirements/design/CLAUDE.md` (read its `docs/design/` files only as screens are built).
4. `project_requirements/open_questions.md`, the known conflicts between the build plan and the architecture.
5. `docs/build-plan.md`, the feature order and acceptance tests.

Read the remaining architecture layer docs only as each one becomes relevant. `project_requirements/source/` holds the original PDF and spreadsheet for reference only. Do not reread the requirements during unrelated later tasks.

## 2. Check the Environment

Run and report:

- `dotnet --list-sdks`: a 10.0.x SDK is required.
- `dotnet ef --version`: version 10.x is required.
- `docker version`: needed for Testcontainers and local PostgreSQL.

If something is missing, tell the user what to install and stop before step 6.

## 3. Resolve Open Questions

Go through `open_questions.md` with the user. For each item:

- Present the conflict, the options and your recommendation.
- Do not invent business requirements. Ask about anything that blocks Phase 1.
- Record each decision as a new ADR in `docs/architecture/decisions.md`, using the next ADR number and never editing accepted ADRs, and update the affected layer doc in the same change.
- Mark the question as resolved in `open_questions.md` with the ADR number.

The UI component library and the identity approach must be decided before Phase 1 starts.

## 4. Derive the Foundation Plan

Use the architecture docs to define:

- The solution skeleton exactly as in `solution-structure.md` (projects, allowed references, `Directory.Build.props`, `Directory.Packages.props`, `global.json`, `.editorconfig`).
- Phase 1 entities and tables with their tenant ownership, indexes and audit requirements.
- Phase 1 endpoints per API surface (`runtime`, `manage`, `platform`) and their auth policies.
- Portal screens for Phase 1 and the iframe test page.
- Test projects and the architecture tests that must exist from day one.
- The order of work within Phase 1 (features 1 to 7 of `docs/build-plan.md`).

## 5. Present the Plan

Present for approval:

- The decisions taken on the open questions, with their ADR numbers.
- The solution skeleton and the package list with versions.
- The Phase 1 data model, endpoints, screens and tests.
- Assumptions, unresolved questions and risks, including measuring Blazor Server circuit cost inside iframes early (ADR-010).

Distinguish requirements from recommendations. **Do not begin implementation until the user approves.**

## 6. Implement Feature 1 (Project Foundation)

After approval:

1. Create the solution and projects with the allowed references only.
2. Add architecture tests (NetArchTest) for the reference table, engine purity and `ITenantOwned` filters.
3. Add the tenant context, global query filter, audit log writer, ProblemDetails mapper, OpenAPI documents, the English and Arabic localization shell with RTL, and the iframe test page.
4. Add `.claude/settings.json` permission entries if new commands need them.
5. Verify with `dotnet build -warnaserror`, `dotnet test`, and the feature 1 "Done when" test: one tenant cannot read another tenant's data.
6. Mark feature 1 Done in `docs/build-plan.md`.

## 7. Complete Initialization

1. Replace the section between `<!-- BOOTSTRAP:START -->` and `<!-- BOOTSTRAP:END -->` in the root `CLAUDE.md` with concise context: decisions taken, the chosen UI library and identity provider, the current phase, and the next feature.
2. Make sure the root `CLAUDE.md` no longer sends routine work to this skill.
3. Summarize what was created, the checks run and their results, and the remaining limitations.

Do not repeat initialization unless the user explicitly requests it.
