---
description: Test project conventions, mandatory test categories and tool choices.
paths:
  - "tests/**"
---

# Test Rules

Read `docs/architecture/testing.md` before adding or changing tests.

- Test names follow `Method_Scenario_ExpectedResult`, with Arrange / Act / Assert and one behaviour per test.
- Use AwesomeAssertions or Shouldly (not FluentAssertions v8+), NSubstitute only where a fake is impractical, Bogus for data, and Verify for definition JSON and event snapshots.
- No `Thread.Sleep`. Use a fake `IClock` and drive timers manually.
- Integration tests use `WebApplicationFactory`, PostgreSQL through Testcontainers (or a `*_test` database via `WFE_TEST_DATABASE`), Respawn once per run, and fresh tenant ids per test (ADR-016). Fake host apps use WireMock.Net.
- Tenant-isolation tests (data for tenants A and B, call as A, assert none of B's data) are mandatory for every repository and list endpoint.
- Keep end-to-end flows in `Scenarios/`. Every phase exit gate in `docs/build-plan.md` becomes a scenario test.
- Every bug fix starts with a failing test that reproduces it.
- Tests must pass in any order and in parallel.
