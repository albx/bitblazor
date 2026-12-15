# Optional spec-driven change records

Spec-driven development (SDD) is an optional way to clarify, plan, implement,
and verify a change. Ordinary contributions do not need a specification.
When using SDD, follow the repository skills under `.agents/skills/sdd-*` and
the shared contract in
`.agents/skills/sdd-specify/references/lifecycle.md`.

## Active change naming and layout

Choose a stable, collision-checked name using lowercase ASCII letters, digits,
and single hyphens, beginning and ending with a letter or digit. Examples:
`accessible-menu` and `issue-42-tooltip`. The name `archive` is reserved.
Before starting, check for both `specs/<change>/` and an existing archive
destination. Never overwrite or merge existing work without explicit user
direction.

Each active change uses:

```text
specs/<change>/spec.md
specs/<change>/plan.md
specs/<change>/tasks.md
```

Templates and the lifecycle contract are maintained in
`.agents/skills/sdd-specify/`. Requirement, criterion, task, approval, and
verification records must remain traceable and human-readable.

## Approval and completion

The user explicitly approves the current specification before the plan is
approved, and explicitly approves the current plan before implementation.
Approval records describe the contents approved; a material change invalidates
affected approvals and verification. When the current contents cannot be
confidently reconciled with an approval record, treat approval as pending and
ask again. Markdown approval records are not cryptographic proof.

Verification reports evidence and limitations per acceptance criterion. Do
not mark failed or unverified required criteria as passed or complete. Archive
only after required verification and explicit approval of both a self-contained
summary and the exact files to retire. The archive is organized by year:

```text
specs/archive/<year>/<change>.md
```

Archived summaries are not automatically deleted. Full working drafts are
best-effort Git history and may not be recoverable, especially when uncommitted;
the archive summary is the durable, self-contained record.

SDD skills do not automatically commit, push, create issues, or mutate pull
requests. See [contributor onboarding](../CONTRIBUTING.md) for when and how to
use the workflow.
