---
description: Keep public contracts, API controllers, the generated client and portal screens consistent and backward compatible.
paths:
  - "src/Core/Wfe.Contracts/**"
  - "src/Hosts/Wfe.Api/**"
  - "src/Clients/Wfe.Client/**"
  - "src/Clients/Wfe.UI.Components/**"
  - "src/Hosts/Wfe.Admin/**"
  - "src/Hosts/Wfe.Portal/**"
---

# API Contract Rules

Read `docs/architecture/contracts.md` and `docs/architecture/api-host.md` before changing contracts or endpoints.

- Contracts are `sealed record` types in `Wfe.Contracts.V1.*`, with no logic and no references to other Wfe projects. Never expose domain or EF types.
- Never make a breaking change to `/api/v1`. Additive changes only: optional fields, new endpoints, new event types, new enum values. Anything else needs v2 and an ADR.
- Every endpoint belongs to exactly one surface (`runtime`, `manage`, `platform`) and has explicit `[Authorize(Policy = ...)]` and `ProducesResponseType` attributes.
- Controllers are thin: bind, call the handler, then map `Result` through `ResultToProblemDetails`. No DbContext or repository use.
- Errors are RFC 9457 ProblemDetails with a `code` from the catalog.
- `Wfe.Client` is generated from OpenAPI. Never hand-edit generated files; extend them with partial classes. Regenerate after every contract change.
- Portals and host apps use the same API (ADR-007). Inspect the real contract before writing UI integration; never guess routes or field names.
- When a contract changes, update every consumer: controller, client, UI components and portal screens, plus the OpenAPI summary and examples.
