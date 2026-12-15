---
name: sdd-plan
description: "Create or update a dependency-aware implementation plan and task list for an approved BitBlazor specification. Use after sdd-specify; implementation requires separate explicit plan approval."
---

# Plan an approved change

Read the shared [SDD lifecycle contract](../sdd-specify/references/lifecycle.md)
and the [plan](../sdd-specify/assets/plan-template.md) and
[task](../sdd-specify/assets/tasks-template.md) templates.

1. Inspect `specs\<change>\spec.md`, its explicit approval record, and any
   existing plan/tasks. Confirm the current specification is still approved.
   If content or approval is missing, changed, or ambiguous, mark the approval
   pending and return to `sdd-specify`; do not plan implementation from an
   unapproved specification.
2. Decompose approved requirements and acceptance criteria into sequenced
   implementation tasks. Give tasks stable IDs, map each task to criterion
   IDs, and list real prerequisite task IDs. Cover every criterion or justify
   any criterion with no implementation task.
3. Describe files/areas, technical approach, risks, decisions still needing
   user input, and verification for every criterion. For component or feature
   design, record relevant composition/reuse, responsibilities, public
   parameters or interfaces, state ownership, events, and accessibility
   behavior. Do not invent details that requirements do not support; surface
   material design choices for user decision.
4. Create or update only the named change's `plan.md` and `tasks.md`, preserving
   unrelated files and history. Record plan approval as `Pending`.
5. Present the full current plan and dependency-mapped task list. Request
   explicit user approval before recording it as approved or allowing
   `sdd-implement` to start.

Never approve the plan yourself or treat approval of the specification as plan
approval. Do not overwrite another change or perform remote mutations.
