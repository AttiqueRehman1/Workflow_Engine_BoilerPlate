---
description: Purity and invariant rules for Wfe.Domain and Wfe.Engine, the deterministic core of the workflow engine.
paths:
  - "src/Core/Wfe.Domain/**"
  - "src/Core/Wfe.Engine/**"
  - "tests/Wfe.Engine.Tests/**"
---

# Domain and Engine Rules

Read `docs/architecture/domain-layer.md` or `docs/architecture/engine-layer.md` before changing these projects.

- Domain references nothing. Engine references Domain only, plus NCalc behind `IRuleEvaluator`.
- No I/O: no EF Core, HttpClient, file system, logging, `DateTime.Now`, `DateTime.UtcNow`, `Guid.NewGuid()` or randomness. Time and ids come in through `IClock` and `IIdGenerator`.
- No EF Core or System.Text.Json attributes on domain types. Mapping lives in Infrastructure.
- State changes go through entity methods that protect invariants. Use private setters and throw `DomainException` with an error code.
- The engine returns an `ExecutionResult` and never persists anything. Same input, same output.
- One `INodeExecutor` per node type, registered in `NodeExecutorRegistry`. Never `switch` on node type elsewhere. To add one, use the `add-node-type` skill.
- No business vocabulary (policy, claim, endorsement, department) in engine types. Those arrive as entity data or role names.
- Enum values are appended only and never renumbered.
- Definition validation happens at publish time in `DefinitionValidator`, which returns all errors.
- Every executor, routing mode and failure path gets unit tests built with `WorkflowModelBuilder` and `InstanceStateBuilder`, not raw JSON.
