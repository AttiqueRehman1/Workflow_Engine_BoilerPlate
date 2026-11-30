---
name: implement-feature
description: Implement the next feature from docs/build-plan.md across all layers (domain, engine, application, persistence, API, client, portal, tests). Use for any build-plan feature or change that spans several layers.
---

# Implement Feature

## 1. Select and Check

- Open `docs/build-plan.md`. Take the feature the user named, or the lowest-numbered feature that is Not started.
- Confirm that every feature in its "Needs" column is Done. If one is not, stop and tell the user.
- Mark the feature In progress.

## 2. Understand

- Read the feature's description in `project_requirements/functional_requirements.md` only if the build plan is not enough. After initialization, maintained docs take precedence.
- Read `docs/architecture/README.md` and the layer docs for every layer you will touch.
- Read any feature-area `CLAUDE.md` under `src/Core/Wfe.Application/`.
- Identify affected layers: Domain, Engine, Application, Contracts, Persistence and migration, Api, Worker, Client, UI components, portal screens, tests.

## 3. Plan

For L-sized features, or anything that touches architecture:

- List the files to create or change, in the order below.
- Turn the "Done when" statement into named test cases.
- Flag decisions that need the user, such as a contract change, a new package or an ADR.

For S and M features with no open decisions, proceed directly.

## 4. Implement (inside out)

1. **Domain:** entities, value objects and invariants. `ITenantOwned` on tenant data.
2. **Engine:** node executors, routing and validator rules (use `add-node-type` for a new node).
3. **Application:** command or query, handler, validator, ports. Follow the standard runtime flow for runtime handlers.
4. **Persistence:** configuration, repository, indexes, then a migration through the `add-migration` skill (generate and review; do not apply without approval).
5. **Contracts and Api:** DTOs and controller through the `add-endpoint` skill, then regenerate `Wfe.Client`.
6. **Worker:** thin jobs if the feature needs background work.
7. **UI:** components and screens through the `add-page` skill, following the design kit (`project_requirements/design/CLAUDE.md`), with English and Arabic text, iframe-safe layout.

Apply the "Rules for Every Feature" in the root `CLAUDE.md` at every step.

## 5. Verify

- Run the "Done when" tests and the tenant-isolation tests for new data.
- Run `dotnet build -warnaserror` and `dotnet test tests/Wfe.ArchitectureTests`.
- Run engine tests for engine changes and targeted integration tests for endpoints (Docker required).
- Check the screen in English, in Arabic (RTL) and inside the iframe test page.

## 6. Close

- Mark the feature Done in `docs/build-plan.md`, or leave it In progress with a note on what is missing.
- Update affected architecture docs. Add an ADR for structural changes.
- If this was the last feature of a phase, run the phase exit-gate scenario test and stop for the user's review before starting the next phase.
- Report what changed, what was verified, and what remains untested.
