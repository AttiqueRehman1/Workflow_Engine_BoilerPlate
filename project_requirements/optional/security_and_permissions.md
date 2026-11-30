# Security and Permissions

Binding rules are in `docs/architecture/multi-tenancy-and-security.md`. This file lists the requirements from the build plan.

## Portal Roles (feature 4)

| Role | Intended rights (from the build plan) |
|---|---|
| Company Admin | Everything in the company: users, settings, API clients, configuration |
| Designer | Create and edit workflows, rules, entity types and modules |
| Reviewer | Approve or reject workflow versions before publishing |
| Operator | Monitor instances, suspend, resume, cancel, retry, reassign; repair only with the repair permission |
| Viewer | Read-only. A Viewer cannot edit (feature 4 "Done when") |

**Undecided:** the exact mapping from these five roles to the architecture permissions (`workflow.design`, `workflow.publish`, `instance.view`, `instance.cancel`, `task.complete`, `task.reassign`, `connector.manage`, `tenant.settings`, `task.override`, `data.sensitive.read`). Propose it during `init-project`.

## Tenant Isolation

- Every query filters by company. A test proves one company cannot read another's data (feature 1).
- Exit gate 1: a second company sees none of the first company's configuration.

## Authentication Requirements

- Account lockout after repeated failed sign-ins, password reset by one-time email link, a sessions list with sign-out (feature 3).
- Disabled users cannot sign in (feature 4). Unverified companies cannot sign in (feature 2).
- Rate limiting and a bot check on registration (feature 2).
- Two-factor sign-in required for chosen portal roles (feature 36).

## API Clients

The key is shown once and stored as a hash. Keys have scopes, an optional IP allow-list and an expiry. A wrong scope returns 403 (feature 5).

## Embedding

Only allowed origins can frame embed pages. Embed tokens are short-lived and scoped to one user and widget (feature 25).

## Repair Permission

Moving an instance to another node requires a dedicated repair permission and a reason, and is written to history and the audit log (feature 35).
