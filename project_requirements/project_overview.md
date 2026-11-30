# Project Overview

## Project Name

Headless Workflow Engine. `Wfe` is the working code prefix.

## Summary

An independent, multi-tenant workflow service. Companies (tenants) design their own workflows with no code in a visual designer. Host applications (insurance portals, case management, HR, ERP and others) start workflows and complete tasks through a REST API, and can embed the engine's screens in iframes. The engine calls host apps back through signed webhooks and never reads a host application's database.

## Problem and Motivation

- Approval and routing logic is rebuilt in every business application and often mixed with data-access and HTTP code, which makes it hard to change and test.
- Companies need to change their flows themselves, safely, while work is already running.
- Regulated clients need a complete audit trail of who did what and when.

## Target Users

| User | Needs |
|---|---|
| Platform owner | Manage tenants, plans, API clients, health and dead-letter queues |
| Company Admin | Register the company, invite users, configure entity types, modules, org structure and connectors |
| Designer | Draw, validate and publish workflows |
| Reviewer | Approve or reject workflow versions before they go live |
| Operator | Monitor instances, suspend, cancel, retry failures, repair stuck instances |
| Viewer | Read-only access |
| Host application (system) | Start instances, send signals, complete tasks, receive events |
| Host app end users | Work on tasks in an embedded inbox, task form and timeline |

## Primary Goals

1. A company registers and describes its product: entities, modules and triggers (Phase 1).
2. A company designs, publishes and activates a workflow (Phase 2).
3. Workflows run and users work on tasks (Phase 3).
4. The engine talks to host apps and waits for outside events (Phase 4).
5. Late and failed work is handled (Phase 5).
6. Bigger processes and faster onboarding (Phase 6).

## Scope and Exclusions

In scope: the 36 features in `functional_requirements.md` and `docs/build-plan.md`.

Out of scope:
- Business data and business tables. Host apps own them; the engine stores only snapshots and variables needed for rules (ADR-011).
- Uploading attachments. The engine stores document references only.
- Microservices. The engine is a modular monolith (ADR-001).

## Constraints and Assumptions

- Stack fixed by `docs/architecture/README.md`: .NET 10, ASP.NET Core, Blazor Server, PostgreSQL, EF Core.
- English and Arabic with right-to-left layout from day one.
- Every screen must work inside another application's iframe, where third-party cookies may be blocked.
- Reference example throughout: an insurance Endorsement flow (Motor and Marine lines, premium above 5,000 goes to a senior approver).
- Effort sizes are relative (S, M, L) until the team is known.
