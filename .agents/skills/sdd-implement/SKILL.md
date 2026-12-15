---
name: sdd-implement
description: "Execute ready tasks from a user-approved BitBlazor SDD plan while maintaining task and requirement traceability. Use only after current specification and plan approvals."
---

# Implement an approved change

Read the shared [SDD lifecycle contract](../sdd-specify/references/lifecycle.md)
before acting.

1. Identify `specs\<change>` and inspect all three active records. Confirm
   explicit current approval of both the specification and plan, no unresolved
   material change, and a task list with dependency links. If any state is
   missing or uncertain, report it and stop; do not infer approval.
2. Find tasks whose dependencies are all `Done`. Do not skip prerequisites or
   infer dependencies from order. Mark the task being executed `In progress`
   and relate work to its stated requirements and acceptance criteria.
3. Implement only the approved task scope. Preserve existing behavior outside
   scope. If actual work requires a material requirement, design, or plan
   change, stop at the decision point, record the proposed change, invalidate
   affected approval and verification records as specified in the contract,
   and ask the user before continuing.
4. Update task status and outcome accurately. Mark a task `Done` only after
   its deliverable is complete; report blockers as `Blocked` and do not claim
   unverified criteria passed.
5. Report changed areas, related requirement/criterion/task IDs, and remaining
   ready or blocked work. Verification and archival are separate steps.

Do not commit, push, create issues, or mutate pull requests automatically.
Never mark approvals or verification results on the user's behalf.
