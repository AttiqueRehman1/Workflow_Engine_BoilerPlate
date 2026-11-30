# Technical Preferences

The stack is fixed by `docs/architecture/README.md` (Tech stack) and `docs/architecture/decisions.md`. They are not repeated here.

Additions and confirmations for this project:

- Language: C# 14 on .NET 10 (LTS). Nullable enabled, warnings as errors.
- Solution file: .NET 10 creates `.slnx` by default, while `solution-structure.md` shows `Wfe.sln`. **Undecided:** use `Wfe.slnx` unless tooling requires `.sln`.
- Local development: PostgreSQL in Docker (`docker compose`), and Docker for Testcontainers.
- Deployment targets: two backend containers (`Wfe.Api`, `Wfe.Worker`) and two portal containers. **Undecided:** hosting platform and CI system.
- Licensing constraints: no MediatR, no AutoMapper, no FluentAssertions v8+. The UI library choice must respect licensing (`open_questions.md`, Q5).
