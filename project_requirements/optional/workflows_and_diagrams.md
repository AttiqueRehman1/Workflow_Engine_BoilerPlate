# Workflows and Diagrams

## Reference Flow: Insurance Endorsement

Used in the "Done when" tests and exit gates. Configuration:

- Module **Policy Management** → sub-module **Endorsement** → trigger **EndorsementSubmitted** (tied to the Endorsement entity type).
- Bindings: one workflow for Motor and one for Marine, selected by criteria.
- Org: Branch B1 with an Approver, and a Senior Approver.

```mermaid
flowchart LR
  S([Start: EndorsementSubmitted]) --> D{premiumDelta > 5000?}
  D -- yes --> SA[Senior Approver review]
  D -- else --> A[Approver review, Branch B1]
  A -- Approve --> C[Send to customer]
  SA -- Approve --> C
  A -- Return for correction --> R[Submitter corrects]
  SA -- Return for correction --> R
  R -- Resubmit --> D
  C --> W[/Wait: customer review, 7 days/]
  W -- customer accepts signal --> X[System action: apply endorsement]
  W -- timeout --> E1([End: Expired])
  X --> E2([End: Completed])
```

Phase 3 runs the flow three ways: direct approval; return for correction, resubmit, approve; premium above 5,000 through the senior approver. Phase 4 adds the customer wait and the apply action. Phase 5 adds a 2-working-day SLA on the approver task (reminder 4 hours before the deadline, escalation to the Senior Approver at breach). Phase 6 adds a Marine variant with parallel surveyor and finance reviews, created from a template.

## Workflow Version Lifecycle

Pending decision (`open_questions.md`, Q3). Build-plan version:

```mermaid
stateDiagram-v2
  [*] --> Draft
  Draft --> InReview: submit (passes validation)
  InReview --> Draft: reviewer rejects
  InReview --> Published: reviewer approves
  Published --> Active: activate (suspends previous Active)
  Active --> Suspended: newer version activated
  Suspended --> Active: rollback (feature 33)
  Active --> Inactive: deactivate
```

Running instances always finish on the version they started with. Published versions are immutable and are changed only by cloning.

## Instance and Task States

From `docs/architecture/domain-layer.md`:

- `InstanceStatus`: Running, Waiting, Completed, Cancelled, Faulted, Suspended.
- `TaskStatus`: Open, Claimed, Completed, Cancelled, Expired, Reassigned.

## Company Onboarding (feature 2)

Register → company Pending, first user Company Admin → verification email → company Active → onboarding checklist.
