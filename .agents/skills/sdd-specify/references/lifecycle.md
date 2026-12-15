# Shared SDD lifecycle contract

This contract and the templates in `assets/` define the repository-owned,
optional workflow for changes under `specs\<change>`. Read this contract before
creating or modifying a change record. The six `sdd-*` skills share it; the
workflow does not depend on OpenSpec or a particular assistant.

## Record layout and identity

An active change has exactly these required records:

```text
specs\<change>\spec.md
specs\<change>\plan.md
specs\<change>\tasks.md
```

Use the stable lowercase ASCII slug pattern documented in `specs\README.md`.
Check for an existing active folder and archive destination before creating
anything. The reserved name `archive` is not a change name. Do not silently
rename, overwrite, or merge another change's records. Preserve unrelated files.
ADRs in `docs\adr` are repository decisions, not change-specific SDD records.

## Traceability and progress

- Give every substantive requirement a stable `REQ-nnn` identifier and each
  observable acceptance criterion a stable `AC-nnn` identifier.
- A usable specification contains at least one substantive requirement and
  one observable acceptance criterion. Each requirement is covered by one or
  more criteria, and each criterion links to at least one requirement.
- Each task links to the criteria it advances. A criterion not covered by a
  task must be explicitly justified in the plan.
- Give each task a stable `TASK-nnn` identifier and list dependencies by ID.
  Do not mark a dependent task ready until its prerequisites are done.
- Use only the documented task, approval, and verification statuses in the
  templates. Record evidence and environment for verification; distinguish
  automated checks from manual checks and report limitations.
- Preserve completed history when updating records. Do not erase failed,
  blocked, or unverified work to make the change appear complete.

## Approval records

Approvals are human-readable Markdown records, not signatures or cryptographic
proof. For each approval record, include the decision, date, and a concise
description of the exact scope/content the user approved. Do not fabricate an
approver identity or date. The skill must present the current full document
and get explicit user approval before recording `Approved`.

- A specification must be approved before its plan can be approved.
- A plan must be approved before implementation starts. Implementation requires
  both current approvals and no unresolved material changes.
- A user request to create a draft, a general task instruction, prior approval
  of a summary, or the presence of an approval field is not approval of current
  content.
- When resuming, inspect the current documents and available history. Compare
  the current content against the approval record; if the comparison is
  uncertain, history is unavailable, or state is ambiguous, mark the approval
  `Pending`, explain the uncertainty, and ask the user to approve again. Do not
  claim automatic stale-approval detection.
- A material specification change invalidates specification and plan approval,
  plus affected verification evidence. A material implementation-plan change
  invalidates plan approval and affected verification. Code changes after
  verification invalidate evidence for affected criteria. State which records
  and criteria were invalidated and why; obtain renewed approval at the
  appropriate gate.
- Non-material edits do not automatically invalidate approval, but the skill
  must explain why and record the scope of its comparison. When in doubt, treat
  the change as material and request approval.

## Lifecycle gates

1. **Specify:** clarify scope; create or update `spec.md`; leave approval
   `Pending` until the user explicitly approves its presented contents.
2. **Plan:** only from an approved specification. Create or update `plan.md`
   and dependency-mapped `tasks.md`; present the complete plan and task
   dependencies; do not start implementation until the user explicitly
   approves the current plan.
3. **Implement:** only when spec and plan approvals are current. Execute ready
   tasks in dependency order. Update task statuses and link outcomes to
   requirements and criteria. Pause for a user decision when a material
   requirement or design decision changes.
4. **Verify:** evaluate every approved acceptance criterion against delivered
   behavior. Record `Passed`, `Failed`, `Unverified`, or justified `Not
   applicable` with evidence, conditions, and limitations. A claimed pass must
   have evidence; a missing check is `Unverified`, not `Passed`.
5. **Update:** reconcile changed decisions across spec, plan, tasks, and
   verification. Preserve prior decisions and results as history; explicitly
   invalidate affected approval/evidence and obtain re-approval before
   continuing through a blocked gate.
6. **Archive:** only after required criteria have been verified and the user
   approves both a self-contained summary and the exact draft-retirement list.
   Follow the additional archive safeguards below.

At any step, report blockers and stop before crossing an unmet approval gate.
These skills never automatically commit, push, create issues, or mutate pull
requests.

## Archive safeguards

The permanent summary is `specs\archive\<year>\<change>.md`, based on
`assets/archive-template.md`. It must be self-contained and record final scope
and substantive requirements, important decisions and deviations, outcome,
verification evidence and limitations, merge state, and relevant links when
available. It cannot depend on a commit or external link to explain the change.

Before retiring drafts:

1. Confirm required verification is complete. Any failed or unverified required
   criterion blocks archival; justify and obtain user approval for a criterion
   deemed not applicable.
2. Check both the archive destination and active source records for collisions
   and unexpected files. Never overwrite an existing summary or delete
   unrelated files.
3. Check and report whether the three drafts have uncommitted changes. Warn
   that uncommitted drafts may have no recoverable Git version. Git history is
   best effort, not a retention guarantee.
4. Draft the summary and show the summary and exact files proposed for
   retirement: only `spec.md`, `plan.md`, and `tasks.md`.
5. Obtain explicit user approval of both the summary and this exact retirement
   list. Approval of implementation or verification is not archive approval.
6. Write the summary, read it back, and confirm it is complete before retiring
   only those three approved files. Keep unrelated files intact and do not
   automatically delete empty directories or archive records.

If any operation fails, report precisely which summary/drafts exist and which
operations completed. Do not describe a partial archive as complete. Leave
remaining drafts in place for recovery; on retry, re-check collisions and seek
fresh approval if the summary or retirement list changes. Archival may happen
before or after merge. Archive summaries are not automatically deleted, and
year folders do not impose a repository retention limit.
