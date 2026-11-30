# Engine Layer — Wfe.Engine

## Responsibility

The runtime interpreter. Given the current instance state, its workflow
definition and an incoming signal, it decides what happens next. It is the
heart of the product and must be deterministic and fully unit-tested.

## Hard rules

1. References `Wfe.Domain` only. Allowed packages: NCalc (behind an interface).
2. No I/O: no EF Core, no HttpClient, no file system, no logging side effects.
3. No `DateTime.Now`, `Guid.NewGuid()` or randomness. Time and ids come in via
   `IClock` and `IIdGenerator` parameters.
4. Same input always gives the same output.
5. The engine never saves anything. It returns an `ExecutionResult` and the
   Application layer persists it.

## Main API

```csharp
public interface IWorkflowRuntime
{
    ExecutionResult Start(WorkflowModel model, StartContext ctx);
    ExecutionResult Handle(WorkflowModel model, InstanceState state, Signal signal);
}
```

- `WorkflowModel` = parsed and validated definition JSON (nodes, transitions).
- `InstanceState` = tokens, variables, open tasks, timers.
- `Signal` = TaskCompleted, SystemTaskSucceeded, SystemTaskFailed, TimerFired,
  ExternalEvent, Cancel, Retry.
- `ExecutionResult` = new tokens, tasks to create/cancel, timers to schedule/
  cancel, connector calls to enqueue, events to emit, history entries,
  variable changes, final status.

## Node types (one executor class each)

| Node | Behaviour |
|---|---|
| Start | Entry point bound to a trigger. |
| HumanTask | Creates `WorkTask` with assignee and outcomes, waits. |
| SystemTask | Enqueues a connector call, waits for success/failure signal. |
| Decision | Evaluates outgoing transition conditions, picks one path. |
| ParallelSplit | Creates one token per outgoing transition. |
| ParallelJoin | Waits for all (or N of M) incoming tokens. |
| Wait | Waits for a timer (date/duration) or a named external event. |
| SubWorkflow | Starts a child instance, waits for its completion. |
| End | Finishes the token; instance completes when no tokens remain. |

Executors implement `INodeExecutor { NodeType Type; NodeOutcome Execute(...) }`
and are registered in a `NodeExecutorRegistry`. A new node type is a new class
plus a JSON schema entry. Never add `switch` statements on node type elsewhere.

## Transitions and routing

Three routing modes, chosen per transition:
- Automatic: always taken.
- Outcome-based: taken when the completed task's outcome matches.
- Rule-based: taken when its NCalc condition is true. One `else` transition
  allowed per decision node.

If no transition matches, the instance becomes Faulted with a clear error code.
The engine never guesses.

## Loops and rejections

Going back (lawyer rejects -> head of sector) is a normal transition to an
earlier node. Guard against infinite loops with a per-instance step limit
(configurable, default 500) that faults the instance.

## Rule evaluation

- `IRuleEvaluator.Evaluate(string expression, RuleScope scope)`.
- Scope exposes `entity.*`, `vars.*`, `task.*` and safe functions only
  (`today()`, `daysBetween()`, `isInRole()` from pre-loaded data).
- No reflection, no custom .NET method calls from expressions.
- Expressions are parsed and validated at publish time (`DefinitionValidator`).

## Definition validation (at publish, never at runtime)

`DefinitionValidator` returns all errors, not the first one:
exactly one Start, at least one End, every node reachable, no dangling
transitions, joins match splits, decision nodes have conditions or `else`,
outcomes on transitions exist on the task, connectors and roles exist,
expressions compile, sub-workflows exist and have no cycle.

## SLA logic

The engine computes due dates with `IWorkingCalendar` passed in as data
(working days, hours, holidays). It returns timers. It does not schedule them.

## Versioning of the definition schema

`WorkflowModel` has `SchemaVersion`. When the JSON shape changes, add an
upgrader (`DefinitionUpgrader_v1_to_v2`). Old versions must still load.

## Testing expectation

Every node executor, routing mode, join type and failure path has unit tests.
Use builder helpers (`WorkflowModelBuilder`) instead of raw JSON in tests.
See `testing.md`.
