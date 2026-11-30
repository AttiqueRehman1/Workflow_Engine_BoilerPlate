# Testing

## Responsibility

What must be tested, where, and how. A change is not done until its tests are
written and passing.

## Test projects

| Project | Tests | Speed |
|---|---|---|
| `Wfe.Engine.Tests` | Pure unit tests of the runtime, node executors, routing, validation, SLA date math | Fast, no I/O |
| `Wfe.Application.Tests` | Handlers with in-memory fakes of ports | Fast |
| `Wfe.Api.IntegrationTests` | Real HTTP through `WebApplicationFactory`, real PostgreSQL via Testcontainers | Slower |
| `Wfe.ArchitectureTests` | Project references and layering rules (NetArchTest) | Fast |

UI components: bUnit tests for `Wfe.UI.Components` with complex behaviour
(designer validation display, task form rendering from schema). Until a separate UI test
project is needed, bUnit tests of portal screens live in `Wfe.Api.IntegrationTests/Portals`
(for example `RegisterWizardTests`, with a fake generated client). Screens must survive every
API call failure, including connection errors: an unhandled exception ends the Blazor circuit.

## Tools

xUnit, FluentAssertions-style assertions (use AwesomeAssertions or Shouldly;
FluentAssertions v8+ is commercially licensed), NSubstitute for mocks only where
a fake is impractical, Testcontainers for PostgreSQL, Bogus for test data,
Verify for snapshot tests of definition JSON and events.

## Engine tests (highest priority)

Every one of these must have tests before the feature is considered done:
- Each node type: happy path and failure path.
- Each routing mode: automatic, outcome-based, rule-based with `else`,
  no-matching-transition -> Faulted.
- Parallel split/join: all-of, N-of-M, branch failing.
- Loops (reject back to earlier node) and the step-limit guard.
- Sub-workflow start and completion.
- Timers: SLA due date with working calendar, weekends, holidays, time zones.
- Version pinning: instance continues on old version after a new one activates.
- `DefinitionValidator`: one test per validation rule.

Use `WorkflowModelBuilder` and `InstanceStateBuilder`. Avoid raw JSON in tests
except for schema/upgrader tests.

## Scenario tests (integration)

Keep a folder `Scenarios/` with end-to-end flows written once and run on every
build, for example:
- Case management: filed -> head of sector -> lawyer; reject goes back,
  approve creates lawyer task, completion sends to court, instance completes.
- Insurance endorsement: submitted -> approver -> customer review -> issued.
- System task with webhook success, async 202 callback, and failure after retries
  (use a fake host app with WireMock.Net).
- SLA breach escalation.

## Architecture tests (must exist from day one)

- Domain has no dependencies; Engine depends only on Domain; Application does
  not depend on Infrastructure or ASP.NET Core; portals do not reference
  Application/Infrastructure/Domain.
- All classes implementing `ITenantOwned` are configured with the tenant filter.
- Controllers do not depend on DbContext or repositories.
- No type in `Wfe.Engine` uses `DateTime.Now`, `DateTime.UtcNow` or
  `Guid.NewGuid`.

## Tenant isolation tests

For every repository and every list endpoint: create data for tenant A and B,
call as A, assert none of B's data is returned. This is mandatory, not optional.

## Conventions

- Test names: `Method_Scenario_ExpectedResult`
  (`CompleteTask_OutcomeNotAllowed_ReturnsConflict`).
- Arrange / Act / Assert blocks, one behaviour per test.
- No `Thread.Sleep`. Use a fake `IClock` and drive timers manually.
- Integration tests share one migrated database per run, emptied once with Respawn,
  and isolate their data with fresh tenant ids so they run in parallel (ADR-016).
- Tests must pass in any order and in parallel.

## Coverage targets

- `Wfe.Engine`: 90 percent line coverage, 100 percent of node executors.
- `Wfe.Application`: 80 percent.
- Every bug fix starts with a failing test that reproduces it.

## CI gate

Build with warnings as errors, run all test projects, run architecture tests,
fail on coverage drop for Engine. Integration tests run in Docker.
