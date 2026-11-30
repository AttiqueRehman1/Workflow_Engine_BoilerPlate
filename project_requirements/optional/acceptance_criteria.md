# Acceptance Criteria

The feature-level "Done when" statements and the phase exit gates are maintained in `docs/build-plan.md`. They are not repeated here, so there is a single source.

## How They Are Applied

- Each "Done when" statement becomes at least one automated test before the feature is marked Done.
- Each phase exit gate becomes a scenario test in `tests/Wfe.Api.IntegrationTests/Scenarios/`, run on every build.
- A feature is also not done until it meets the rules for every feature: tenant filter and isolation test, audit log entries for configuration changes, English and Arabic labels, iframe-compatible screen, OpenAPI entry, automated tests.

## Additional Quality Gates (from `docs/architecture/testing.md`)

- `Wfe.Engine` reaches 90 percent line coverage, and 100 percent of node executors are covered.
- `Wfe.Application` reaches 80 percent coverage.
- Architecture tests pass on every build.
- The build passes with warnings as errors.
