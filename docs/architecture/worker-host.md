# Worker Host — Wfe.Worker

## Responsibility

Runs everything that must happen without an incoming request: firing timers,
SLA warnings and escalations, delivering outbox events and webhooks, calling
system-task connectors, retries, cleanup and archiving.

## Rules

1. No HTTP endpoints except health checks (`/health/live`, `/health/ready`)
   and the Hangfire dashboard (protected, internal network only).
2. Jobs are thin: set tenant context from arguments, call one Application
   handler, return. No business logic in job classes.
3. Every job is idempotent. It may run twice (crash, retry, duplicate schedule)
   and must give the same final state.
4. Jobs receive ids, never serialized entities.
5. Every job creates its own DI scope and DbContext.
6. Each job sets a log scope and trace span with `TenantId`, `InstanceId`,
   `JobName`.

## Hosted components

| Component | Type | What it does |
|---|---|---|
| Hangfire server | Hangfire | Runs scheduled and enqueued jobs |
| OutboxDispatcher | BackgroundService loop | Claims and delivers outbox batches. Since feature 2: emails only, single worker, one scope per row with its tenant set; feature 23 adds SKIP LOCKED claiming, leases and webhooks |
| TimerPoller | Recurring job (every 30s) | Safety net: schedules due timers missed by Hangfire |
| ConnectorCallJob | Enqueued job | Calls a host system-task webhook, reports result |
| FireTimerJob | Scheduled job | Sends `TimerFired` signal into the runtime |
| SlaEscalationJob | Scheduled job | Applies the node's on-breach action |
| ArchiveJob | Recurring (nightly) | Archives instances past retention |
| OutboxPurgeJob | Recurring (nightly) | Removes old sent/dead outbox rows |
| UserMirrorSyncJob | Recurring (per tenant config) | Syncs users/roles from host |

## Timer and SLA flow

```
Application handler stores Timer row (Pending) in the same transaction
-> after commit, IJobScheduler schedules FireTimerJob(timerId) at DueAt
-> FireTimerJob loads timer; if not Pending, exit (idempotent)
-> calls Application FireTimerHandler -> engine Handle(TimerFired)
-> timer marked Fired, results committed in one transaction
```

On-breach actions: notify, escalate (reassign to role/manager via resolver),
auto-complete with a configured outcome, or move to a configured node.
SLA warnings (for example at 80 percent) use a separate `Reminder` timer.

## Connector call flow

```
Outbox row (type ConnectorCall) -> ConnectorCallJob(callId)
-> IConnectorInvoker.InvokeAsync (timeout, retries, HMAC)
-> 200 completed: HandleConnectorResult(success, output)
-> 202 accepted: wait for host callback; schedule a timeout timer
-> failure after retries: HandleConnectorResult(failure, error)
```

## Scaling and concurrency

- Run 1..N Worker replicas. Hangfire and `SKIP LOCKED` prevent double processing.
- Configure Hangfire queues: `critical` (timers, SLA), `default` (connector
  calls), `low` (archive, purge, sync). Critical has its own worker count.
- Per-tenant fairness: limit concurrent connector calls per tenant (default 10)
  so one tenant cannot starve the others.

## Failure handling

- Retries with exponential backoff are configured per job type.
- After the last attempt, mark the item Dead (outbox) or the instance Faulted
  (runtime), write history, emit `instance.faulted`.
- Faulted instances can be retried from the Company portal (`/retry` endpoint),
  which re-sends the last failed signal.

## Configuration

Sections: `Database`, `Hangfire` (queues, worker counts), `Outbox` (batch size,
max attempts, backoff), `Connectors` (default timeout, max concurrency per
tenant), `Retention`, `Observability`.

## Shutdown

Honour the cancellation token. Finish the current outbox batch or release its
locks. Never leave rows stuck in "Processing" (use a lease with expiry).
