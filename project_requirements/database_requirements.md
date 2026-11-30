# Database Requirements

Storage rules come from `docs/architecture/persistence.md` (binding). Full column lists are in the Feature Requirements document, which is not yet provided (`open_questions.md`, Q2).

## Entities and Relationships

Main tables named in the build plan, by feature. Where the architecture docs use a different name, it is shown in brackets (see `open_questions.md`, Q7).

| Feature | Tables |
|---|---|
| 1 Foundation | AuditLog |
| 2 Registration | Tenants, EmailVerifications |
| 3 Login | PortalUsers, RefreshTokens, PasswordResets |
| 4 Portal users | PortalUserRoles, UserInvitations, DesignerRoles |
| 5 API clients | ApiClients |
| 6 Entity types | EntityTypes, EntityFields (architecture: fields as a JSON schema on EntityType) |
| 7 Modules | Modules, SubModules, Triggers |
| 8 People | OrgUnits, Roles, Groups, GroupMembers, Users, UserRoleAssignments (architecture: UserMirror, RoleMirror) |
| 9 Rules | Rules |
| 10 Designer | WorkflowDefinitions, WorkflowVersions (definition stored as JSON) |
| 11–12 Routing and assignment | Transitions, Outcomes, AssignmentRules (compiled from the JSON at publish) |
| 13 Lifecycle | WorkflowVersionReviews, WorkflowVersionHistory |
| 14 Selection | WorkflowBindings |
| 15 Instances | WorkflowInstances (plus InstanceTokens in the architecture) |
| 16 Assignment | TaskCandidates |
| 17 Inbox | Tasks (architecture: WorkTasks), TaskComments, TaskAttachments |
| 18 Forms | TaskForms |
| 19 History | InstanceHistory |
| 21 Dashboard | Views vw_InstanceCounts, vw_OpenTasks |
| 22 Connectors | Connectors, ConnectorActions, ConnectorCallLog |
| 23 Events | NotificationTemplates, EventSubscriptions, OutboxEvents |
| 24 Timers | Timers, WaitSubscriptions |
| 25 Embedding | EmbedSettings, EmbedTokens |
| 26 SLA | BusinessCalendars, WorkingHours, Holidays, SlaPolicies, SlaActions (architecture: WorkingCalendar) |
| 27 Delegation | Delegations |
| 30 Parallel | InstanceTokens |
| 31 Sub-workflows | SubWorkflowLinks |
| 32 Reports | Views vw_SlaCompliance, vw_NodeDurations, vw_FailedItems |
| 34 Templates | WorkflowTemplates |
| 36 SSO | Extends PortalUsers |

Key relationships: WorkflowVersion belongs to WorkflowDefinition. InstanceToken, WorkTask and Timer belong to WorkflowInstance and change only through it. Each Trigger references one EntityType. A WorkflowInstance pins the WorkflowVersionId it started with.

## Required Fields and Constraints

- `TenantId` on every tenant-owned table, enforced by an EF Core global filter.
- Ids are UUIDv7 generated in the application. Timestamps are `timestamptz` in UTC.
- Unique: (TenantId, Key) on WorkflowDefinitions; KeyPrefix on ApiClients; one open instance per record and workflow by default; one Active version per definition; no two active bindings with identical criteria.
- Concurrency tokens on WorkflowInstance, WorkTask and WorkflowDefinition.
- A field used by a published workflow cannot be removed from its entity type.
- Minimum indexes are listed in `persistence.md`.

## Data Ownership and Deletion

- The engine stores entity snapshots and variables needed for rules, never the host's full records.
- Completed instances past the tenant's retention setting are archived, not hard-deleted.
- Sent outbox rows are purged after 7 days and Dead rows after 30 days.
- Tenant offboarding (export and deletion) runs through platform jobs.

## Audit and Timestamps

- `CreatedAt/By` and `UpdatedAt/By` are set by a SaveChanges interceptor.
- `InstanceHistory` (runtime actions) and `AuditLog` (management changes, with before and after values) are append-only.

## Existing Schemas or Legacy Data

None. Lessons from the earlier FATWA and WB modules shaped ADR-003 and ADR-007, but no data is migrated. **Undecided:** confirm that no legacy migration is needed.
