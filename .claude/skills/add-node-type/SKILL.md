---
name: add-node-type
description: Add or extend a workflow node type (executor, definition schema, validator rules, designer palette and tests) without breaking existing workflow versions.
---

# Add Node Type

Read `docs/architecture/engine-layer.md` first.

## 1. Define the Behaviour

- Describe what the node does on entry, which signals it waits for, what it returns (tokens, tasks, timers, connector calls, events, history) and its failure paths.
- List the settings it stores in the definition JSON and which are mandatory.
- Check whether the JSON shape change needs a new `SchemaVersion` and a `DefinitionUpgrader`.

## 2. Engine

1. Add the `NodeType` enum value at the end. Never renumber.
2. Create `<Name>NodeExecutor : INodeExecutor` in `Wfe.Engine`. Keep it pure: no I/O, time from `IClock`, ids from `IIdGenerator`.
3. Register it in `NodeExecutorRegistry`. Do not add `switch` statements on node type anywhere.
4. Add its validation rules to `DefinitionValidator`, which reports all errors.
5. If the JSON shape changed, add `DefinitionUpgrader_vN_to_vN+1` so older versions still load.

## 3. Contracts and Designer

- Add the node to the published workflow-definition JSON schema (`/api/v1/manage/schemas/workflow-definition`). The change must be additive.
- Add the palette entry and property panel in `WorkflowDesigner` (`Wfe.UI.Components`), with English and Arabic labels.

## 4. Runtime Integration

- If the node creates tasks, timers or connector calls, make sure the Application runtime flow persists them and the Worker jobs handle them.
- Add the history events and outbox event types the node emits (`noun.verb` names in `Wfe.Contracts.V1.Events`).

## 5. Test

- Engine unit tests for the happy path, every failure path, every validator rule, and loading an older schema version. Use `WorkflowModelBuilder`.
- Verify snapshot tests for the definition JSON.
- A scenario test if the node is part of a phase exit gate.
- Run `dotnet test tests/Wfe.Engine.Tests` and the architecture tests.
