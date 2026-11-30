# Open Questions and Known Conflicts

Found by comparing the build-sequence PDF, the phase-plan spreadsheet and `docs/architecture/`. `init-project` must resolve each item with the user and record the decision as an ADR. Mark each one **Resolved (ADR-xxx)** when done.

## Q1. Phase placement of features 14, 19–21 and 25

Part 1 of the PDF and the spreadsheet put feature 14 in Phase 2, features 19–21 in Phase 3 and feature 25 in Phase 4. The part 3 tables of the PDF list them one phase later. `docs/build-plan.md` follows the spreadsheet, which matches the per-phase feature counts. **Confirm.**

## Q2. Feature Requirements document (F1–F27) is missing

Both source documents point to it for full column lists. Without it, the data model is derived from table names only. **Provide it, or confirm that the agent should derive columns and get each phase's schema approved.**

## Q3. Workflow version lifecycle

- Build plan: Draft, InReview, Published, Active, Suspended, Inactive, with a reviewer approval step.
- Architecture (ADR-004, `domain-layer.md`): Draft, Published, Active, Suspended, Retired, with no review state.

**Decide:** add `InReview` to `VersionStatus`, and choose between `Inactive` and `Retired`.

## Q4. Portal authentication — **Resolved (ADR-014)**

- Build plan, features 2–4: self-registration, built-in email and password, access and refresh tokens in headers, lockout, password reset, sessions list. SSO comes only in feature 36.
- Architecture (`portals-and-embedding.md`, ADR-008): OIDC with Keycloak or another IdP for portal users.
- Feature 3 also requires the admin to sign in inside an iframe. OIDC redirect flows are unreliable inside cross-site iframes.

**Decide:** built-in identity (ASP.NET Core Identity issuing JWTs) now with external IdP federation in feature 36, or an OIDC provider from day one. Record the iframe sign-in approach.

## Q5. UI component library — **Resolved: Radzen (ADR-013).** Designer canvas still open until feature 10.

The architecture says to pick Radzen or Syncfusion once and record it as an ADR. Syncfusion needs a commercial license unless the company qualifies for the community license. **Decide before feature 1.**

The design kit (`project_requirements/design/CLAUDE.md`) assumes **Radzen** for the shell, forms, grids and dialogs, and **Syncfusion `SfDiagramComponent`** for the workflow designer. This conflicts with the architecture's "one library, do not mix" rule and its Blazor.Diagrams canvas (`portals-and-embedding.md`). **Decide** also the designer canvas: Blazor.Diagrams (architecture) or Syncfusion Diagram (design kit, licence needed). Record both choices in the ADR.

## Q6. Anonymous endpoints — **Resolved (ADR-017)**

`api-host.md` allows anonymous endpoints only for health checks and OpenAPI. Features 2–4 need public registration, verification, sign-in, password reset and invitation acceptance. **Approve these as named exceptions** with rate limiting and a bot check.

## Q7. Naming differences

| Build plan | Architecture | Suggested |
|---|---|---|
| Tasks | WorkTasks (`WorkTask`) | Architecture |
| Instance status "Failed" | `Faulted` | Architecture |
| Wait timeout ends instance as "Expired" | No `Expired` in `InstanceStatus` | **Decide:** add `Expired`, or complete through the timeout path |
| API scopes `instances:start`, `tasks:complete` | `runtime:read`, `runtime:write`, `manage:*` | **Decide** on granularity |
| Users, Roles tables | UserMirror, RoleMirror | Architecture |
| BusinessCalendars, WorkingHours, Holidays | WorkingCalendar | **Decide** |
| Events `TaskCreated`, `taskCompleted` | `task.created`, `task.completed` | Architecture for webhooks; camelCase for `postMessage` |

## Q8. Starting an instance: trigger key or workflow key

- Build plan, features 14–15: the host sends a trigger key, and the engine selects the workflow through bindings and criteria.
- Architecture (`api-host.md`): `POST /runtime/instances {workflowKey, entity, data}`.

**Decide:** accept `triggerKey` (with selection) as the primary input, `workflowKey` as an explicit override, or both.

## Q9. Domain model gaps

The architecture entity list does not include Modules, SubModules, Triggers, WorkflowBindings, OrgUnits, Groups, Rules, TaskForms, Delegations, EmbedSettings, PortalUsers or WorkflowTemplates. Add them to `domain-layer.md` as each feature is built. **Confirm** that this incremental approach is acceptable.

## Q10. Blazor Server inside iframes

ADR-010 allows moving `/embed/*` to Blazor WASM if circuits are too heavy. Measure this early (feature 1 iframe test page, feature 25 widgets) instead of finding out late. **Decide** the measurement threshold.

## Q11. Environment — **Resolved** (2026-11-29: .NET SDK 10.0.404 and dotnet-ef 10.0.15 installed; 2026-11-30: global.json pinned to 10.0.400, the SDK on the build machine)

The .NET 10 SDK is not yet installed on the development machine (only 7.0 and 9.0 are present), and `dotnet-ef` is at 8.0.8. Install the SDK and update the tool before feature 1.
