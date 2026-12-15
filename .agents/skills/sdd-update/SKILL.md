---
name: sdd-update
description: "Reconcile a BitBlazor SDD specification, plan, tasks, approvals, and verification when requirements or decisions change, preserving history and invalidating affected evidence."
---

# Update an active change

Read the shared [SDD lifecycle contract](../sdd-specify/references/lifecycle.md)
before changing records.

1. Inspect the complete active change and identify the new decision, its
   source, affected requirements/criteria/tasks, and any implementation or
   verification already performed.
2. Compare current contents against explicit approval records and available
   history. If the current state cannot be confidently reconciled, mark the
   relevant approval `Pending`; do not claim automatic stale-state detection.
3. Present material choices to the user before changing scope. A material
   specification change invalidates spec and plan approval and affected
   verification; a material plan change invalidates plan approval and affected
   verification; subsequent implementation changes invalidate affected
   verification. Record each invalidation and its reason.
4. Reconcile `spec.md`, `plan.md`, `tasks.md`, and criterion mappings
   consistently. Preserve prior decisions, completed work, failed checks, and
   evidence as history; do not overwrite unrelated records or discard work
   silently. Leave approvals pending until the user explicitly approves the
   updated current contents.
5. Report the resulting scope, changed records, invalidated approvals/evidence,
   and the next approval gate. Do not continue implementation across an unmet
   gate.

This workflow never commits, pushes, creates issues, or mutates pull requests.
