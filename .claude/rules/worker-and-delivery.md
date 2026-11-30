---
description: Rules for background jobs, outbox delivery, timers and connector calls in Wfe.Worker and Infrastructure delivery code.
paths:
  - "src/Hosts/Wfe.Worker/**"
  - "src/Infrastructure/Wfe.Infrastructure/Outbox/**"
  - "src/Infrastructure/Wfe.Infrastructure/Scheduling/**"
  - "src/Infrastructure/Wfe.Infrastructure/Connectors/**"
---

# Worker and Delivery Rules

Read `docs/architecture/worker-host.md` and `docs/architecture/infrastructure-layer.md` before changing these areas.

- Jobs are thin: set the tenant context from job arguments, call one Application handler, return. No business logic in job classes.
- Job arguments are ids only, never serialized entities.
- Every job is idempotent. It may run twice and must reach the same final state (for example, a timer that is no longer Pending exits).
- Every job creates its own DI scope and DbContext, and a log scope and trace span with `TenantId`, `InstanceId` and `JobName`.
- The Api and Application layers only enqueue or schedule through `IJobScheduler`. Only Worker runs the Hangfire server and the outbox dispatcher.
- The outbox claims batches with `FOR UPDATE SKIP LOCKED` and a lease with expiry, preserves per-instance ordering, and moves rows to Dead after the maximum attempts.
- Outbound calls retry only on 5xx, 408, 429 and network errors, with exponential backoff and jitter. Never retry a 4xx.
- Honour cancellation on shutdown. Never leave rows stuck in Processing.
