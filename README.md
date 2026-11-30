# Headless Workflow Engine — Agentic Boilerplate

The Headless Workflow Engine on .NET 10, C# 14 and Blazor Server, built feature by feature with Claude Code. Done so far (Phase 1): project foundation, company registration, and login and sessions (features 1–3). The repository also holds the instructions, rules, skills, architecture and requirements the agent uses to build the remaining features; `docs/build-plan.md` shows the status of each.

## Layout

| Path | Purpose |
|---|---|
| `CLAUDE.md` | Repository-wide policy, SOLID and C# conventions, workflow, verification |
| `docs/architecture/` | Binding architecture docs and the ADR log |
| `docs/build-plan.md` | 36 features in 6 phases: order, dependencies, "Done when" tests, status |
| `.claude/rules/` | Path-scoped rules per layer (domain and engine, application, contracts, persistence, worker, portals, tests, security) |
| `.claude/skills/` | `init-project`, `implement-feature`, `add-endpoint`, `add-node-type`, `add-migration`, `add-page` |
| `.claude/settings.json` | Command permissions: build and test are allowed; applying migrations asks; dropping the database is denied |
| `project_requirements/` | Initialization input. `open_questions.md` lists conflicts to resolve first. `source/` has the original PDF and spreadsheet. |

## Set Up the Machine

1. Install the .NET 10 SDK and check that `dotnet --list-sdks` shows a `10.0.x` entry.
2. Install or update the EF Core tool to version 10: `dotnet tool update --global dotnet-ef --version 10.0.15`.
   If `dotnet ef` is then not found, add `%USERPROFILE%\.dotnet\tools` to your user PATH and open a new terminal.
3. Install Docker Desktop and keep it running. Testcontainers and local PostgreSQL need it.
4. Install an IDE with .NET 10 support: Visual Studio 2026, Rider, or VS Code with C# Dev Kit.
5. Run `git init` in this folder so every agent change can be reviewed and reverted.
6. Trust the HTTPS development certificate: `dotnet dev-certs https --trust` (accept the Windows prompt).
   The portal calls the API server-side over HTTPS; with an untrusted certificate every call fails.

## Run Locally

1. Set secrets for `Wfe.Api` (stored outside the repository):
   `dotnet user-secrets set "Database:ConnectionString" "Host=localhost;Port=5432;Database=WORKFLOW_ENGINE_DEV;Username=postgres;Password=<password>" --project src/Hosts/Wfe.Api`
   and `dotnet user-secrets set "Auth:SigningKey" "<at least 32 random characters>" --project src/Hosts/Wfe.Api`.
2. Create or upgrade the database from the code-first migrations:
   `dotnet ef database update --project src/Infrastructure/Wfe.Infrastructure --startup-project src/Hosts/Wfe.Api`.
3. Run `src/Hosts/Wfe.Api` (https://localhost:7100) and `src/Hosts/Wfe.Portal` (https://localhost:7200).
   Registration is at https://localhost:7200/register and sign-in at https://localhost:7200/signin (sessions: /account/sessions).
   The iframe test page is at https://localhost:7200/iframe-test.html.
4. To deliver emails, also run `src/Hosts/Wfe.Worker` after giving it the same connection string
   (`dotnet user-secrets set "Database:ConnectionString" "..." --project src/Hosts/Wfe.Worker`).
   In Development, emails (verification code, password-reset link) are written as .eml files to `%TEMP%\wfe-mail`;
   nothing is sent to a real inbox until an SMTP adapter is added.
5. Tests: `dotnet test --solution Wfe.sln`. The integration tests need Docker running, or `WFE_TEST_DATABASE` set to a
   PostgreSQL database whose name ends in `_test` (its data is deleted on every run), for example
   `$env:WFE_TEST_DATABASE = "Host=localhost;Port=5432;Database=wfe_test;Username=postgres;Password=<password>"`.

## Start Building

1. Review `project_requirements/open_questions.md` and add the missing Feature Requirements document (F1–F27) if you have it.
2. Open Claude Code in this folder and run `/init-project`.
3. The agent resolves the open questions with you, records ADRs, proposes the Phase 1 plan, and builds feature 1 after you approve.
4. After that, run `/implement-feature` for each feature in `docs/build-plan.md`. The agent stops at the end of each phase for your review of the exit gate.
