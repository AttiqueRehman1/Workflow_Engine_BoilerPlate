---
name: add-endpoint
description: Add a public API endpoint with its contract DTOs, Application handler, controller action, generated client update and tests, following the Wfe layering.
---

# Add Endpoint

## 1. Inspect

- Decide the surface: `runtime` (host apps, API key or embed token), `manage` (portal users) or `platform` (platform owner). See `docs/architecture/api-host.md`.
- Check existing contracts, handlers and controllers for reuse. Confirm the change is additive to `/api/v1` (`docs/architecture/contracts.md`).
- Identify the permission or scope that protects it (`docs/architecture/multi-tenancy-and-security.md`).

## 2. Build from the Inside Out

1. **Contract:** `sealed record` request and response types in `Wfe.Contracts/V1/<Surface>/<Area>/`. Use camelCase JSON, string enums, `PagedResponse<T>` for lists.
2. **Handler:** `<Name>Command` or `<Name>Query`, its handler and a FluentValidation validator in `Wfe.Application/<Feature>/`. Return `Result<T>`, take a `CancellationToken`, get the tenant from `ITenantContext`.
3. **Ports and persistence:** add repository methods or ports only if needed. Implement them in Infrastructure.
4. **Errors:** add any new codes to the error catalog. Never rename existing codes.
5. **Controller:** an action on the controller for that surface, with `[Authorize(Policy = ...)]`, `ProducesResponseType` for every response, an OpenAPI summary and example, and `Result` mapped through `ResultToProblemDetails`.
6. **Cross-cutting:** support `Idempotency-Key` on runtime POSTs and paging (max 200) on lists.
7. **Wiring:** register the handler in `AddWfeApplication()`.
8. **Client:** regenerate `Wfe.Client` from OpenAPI. Never hand-edit generated code.

Skip layers that are not needed. A simple read may need no domain change.

## 3. Test

- A handler unit test for the happy path and each expected failure.
- An integration test through `WebApplicationFactory`: success, validation error (400 with `code`), unauthorized (401), forbidden (403), and not found or conflict where relevant.
- A tenant-isolation test for any endpoint that reads tenant data.
- Run `dotnet test tests/Wfe.ArchitectureTests` to confirm the controller does not touch DbContext or repositories.

## 4. Follow Up

- If entities changed, use the `add-migration` skill.
- If a portal screen consumes the endpoint, use the `add-page` skill.
