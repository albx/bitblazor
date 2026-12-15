---
name: sdd-verify
description: "Verify delivered behavior against an approved BitBlazor SDD specification and record evidence, failures, and limitations per acceptance criterion."
---

# Verify a change

Read the shared [SDD lifecycle contract](../sdd-specify/references/lifecycle.md)
and the [task and verification template](../sdd-specify/assets/tasks-template.md).

1. Inspect the approved current specification, plan, tasks, implementation,
   and any earlier verification. If the approval no longer matches the current
   documents or implementation changed after verification, treat affected
   approval or evidence as invalidated and report it.
2. Evaluate every approved acceptance criterion against delivered behavior,
   not merely whether code or a test exists. Use the plan's verification
   approach, run applicable checks when requested and feasible, and record
   command/result, environment, and observed evidence.
3. Record each criterion as `Passed`, `Failed`, `Unverified`, or
   `Not applicable`. A check not run or an observation not established is
   `Unverified`; do not imply that source inspection proves runtime behavior.
   `Not applicable` requires a reason and explicit user approval.
4. Update only the verification table and relevant progress notes in
   `tasks.md`; preserve earlier evidence when superseded and identify the new
   result. Do not weaken acceptance criteria to make verification pass.
5. Summarize passed, failed, unverified, and approved not-applicable criteria,
   evidence, limitations, and whether required verification is complete.
   Failed or unverified required criteria block archival under `sdd-archive`.

Verification does not approve changes to the specification or plan and does
not perform remote mutations.
