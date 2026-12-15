---
name: sdd-archive
description: "Safely archive a verified BitBlazor SDD change as an approved, self-contained summary, retiring only the explicitly approved active drafts."
---

# Archive a verified change

Read the shared [SDD lifecycle contract](../sdd-specify/references/lifecycle.md)
and the [archive summary template](../sdd-specify/assets/archive-template.md).
Archival is optional and may occur before or after merge.

1. Inspect `spec.md`, `plan.md`, `tasks.md`, every required acceptance
   criterion's verification, approval records, and any extra files in the
   active change folder. Confirm specification and plan approval remain
   current. Missing or ambiguous approval blocks archiving.
2. Confirm all required verification is complete. Any failed or unverified
   required criterion blocks the archive. A `Not applicable` criterion needs
   a reason and explicit user approval.
3. Check that the summary destination
   `specs\archive\<year>\<change>.md` does not already exist. Check the active
   source and year folder for collisions and unexpected files. Never overwrite
   an archive or delete unrelated files. Use the archive year that applies to
   the archiving decision.
4. Inspect and report whether any of the three active records have uncommitted
   changes using available local Git status. Warn that uncommitted drafts may
   have no recoverable Git version. Do not claim that Git history guarantees
   retention.
5. Draft the self-contained summary with final scope and requirements,
   decisions and deviations, outcome, verification evidence and limitations,
   merge state, available relevant links, and exact retired-record names.
   Show the entire summary and exact retirement list to the user.
6. Obtain explicit user approval of both the summary and the exact list:
   `spec.md`, `plan.md`, and `tasks.md` in the named change folder. Approval
   to implement, verify, or archive in general is not approval of these exact
   contents and files. If denied or changed, do not retire anything.
7. Create the summary only after approval. Read it back and confirm that it is
   complete and self-contained before retiring any drafts. If writing or
   read-back fails, stop and report what exists; leave all source drafts.
8. Retire only the three explicitly approved source files. Preserve every
   other file. If retirement partially fails, report precisely which files
   remain and which were retired; do not describe the operation as complete.
   On retry, re-check destination and source state and request fresh approval
   if the summary or retirement list changes.

Archive summaries are durable repository records and are not automatically
deleted. Do not commit, push, create issues, or mutate pull requests.
