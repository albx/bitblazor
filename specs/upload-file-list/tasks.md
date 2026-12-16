# Tasks: upload-file-list

## Implementation tasks

Allowed task status: `Pending`, `In progress`, `Done`, or `Blocked`.

All tasks are Pending. The specification and current plan have explicit
approval. TASK-001 has no task prerequisites; every other task still awaits
its listed dependencies. Approval does not mark implementation work Done.

| ID | Task | Acceptance criteria | Depends on | Status | Outcome / notes |
|---|---|---|---|---|---|
| TASK-001 | RED: Add runnable bUnit selection tests: default/specified multiple mode, initial selection/list, complete callback payload and stream access, more than ten files, no automatic stream reads, replacement/empty notification, and no success on callback completion. Add only minimum API/component scaffolding; capture behavioral failures before implementation. | AC-001, AC-002, AC-003, AC-004, AC-005, AC-010 | None | Pending | Apply .NET public-API compatibility guidance before declarations. Red must be an assertion failure, not a compilation/setup failure. |
| TASK-002 | GREEN: Implement native InputFile selection, initial UploadState/per-file entries, replacement, full-batch callback, and minimal list rendering. Make TASK-001 tests pass without weakening assertions. | AC-001, AC-002, AC-003, AC-004, AC-005 | TASK-001 | Pending | No transport, custom JS, restrictions, or form binding. |
| TASK-003 | RED: Add state-reporting tests using UploadState captured from real selection callbacks: independent updates without parent re-render, determinate/indeterminate progress data, invalid report arguments, stale-state replacement with identical filenames, and queued refresh/disposal boundaries. Record behavioral failures before adding reporting/observation behavior. | AC-005, AC-006, AC-007, AC-010 | TASK-002 | Pending | Add method signatures only as required for compilation; do not expose internal constructors for tests. |
| TASK-004 | GREEN: Implement awaitable per-file reports, validation, coherent snapshots, private change observation, renderer dispatch, stale-notification guards, and detachment on replacement/disposal. Pass TASK-003 and all earlier tests. | AC-005, AC-006, AC-007 | TASK-003 | Pending | Temporary method stubs must be removed. Old-state reports cannot alter the current selection. |
| TASK-005 | RED: Add focused presentation tests for Bootstrap classes, encoded names/errors, progress semantics, label/ID/custom attribute relationships, decorative icons, meaningful live-region transitions excluding percentage ticks, and absent action buttons. Record behavioral failures for newly specified presentation. | AC-002, AC-007, AC-008, AC-010 | TASK-004 | Pending | Tests assert observable semantics, not entire incidental markup. Responsive and actual assistive-technology behavior still need manual evidence. |
| TASK-006 | GREEN: Complete accessible Bootstrap Italia list/icons, progress and errors, persistent live region, label/focus structure, and scoped wrapping/progress layout. Pass TASK-005 and all earlier tests. | AC-002, AC-007, AC-008, AC-009 | TASK-005 | Pending | No cancel/remove/retry buttons; no vendor CSS edits. |
| TASK-007 | Add independent Default, multiple-selection, lifecycle, and long-filename stories; document all API types, usage, stream/security/render-mode caveats and exclusions; add documentation navigation entries. | AC-006, AC-007, AC-008, AC-009, AC-010 | TASK-006 | Pending | Simulated outcomes must be explicitly labeled. No upload endpoint required. |
| TASK-008 | Run library build, focused upload tests, story build, and whitespace check from plan.md; resolve change-related failures using a failing regression test first, and record automated evidence per applicable criterion. | AC-001, AC-002, AC-003, AC-004, AC-005, AC-006, AC-007, AC-008, AC-010 | TASK-007 | Pending | Preserve earlier red/green evidence; record actual final outcomes. |
| TASK-009 | Verify the story in a real browser: native selection/cancellation, keyboard/focus, no component-owned network upload, screen-reader announcements, 320 CSS pixel layout and 200% text resize. Reconcile all criterion results and record environments and limitations. | AC-001, AC-002, AC-003, AC-004, AC-007, AC-008, AC-009, AC-010 | TASK-008 | Pending | Missing required manual evidence remains Unverified; record any blocker explicitly. |

Every criterion is covered. A task may start only when every listed dependency
is Done and both approvals are current.

Dependency sequence:

```text
TASK-001 (selection RED) -> TASK-002 (selection GREEN)
  -> TASK-003 (state RED) -> TASK-004 (state GREEN)
  -> TASK-005 (presentation RED) -> TASK-006 (presentation GREEN)
  -> TASK-007 (stories/docs) -> TASK-008 (automated checks)
  -> TASK-009 (browser/accessibility verification)
```

For each RED task, record the test name/command and the intended assertion
failure before its GREEN task starts. If an assertion already passes, record
that fact and identify which genuinely new behavior remains red; do not
manufacture a failure. Mark the RED task Done only when the test-first evidence
for its new behaviors is recorded. For each GREEN task, record that the new
tests and earlier upload tests pass, with no remaining implementation stubs.
Expected RED results remain development history, not acceptance passes.

## Acceptance-criteria verification

Allowed result: `Unverified`, `Passed`, `Failed`, or `Not applicable`.

| Criterion | Result | Evidence and conditions | Limitations / rationale |
|---|---|---|---|
| AC-001 | Unverified | Not run; TASK-001, TASK-002, TASK-008, TASK-009. | Native dialog and test evidence pending. |
| AC-002 | Unverified | Not run; TASK-001, TASK-002, TASK-005, TASK-006, TASK-008, TASK-009. | List behavior, semantics, and visual evidence pending. |
| AC-003 | Unverified | Not run; TASK-001, TASK-002, TASK-008, TASK-009. | Native dialog cancellation also requires a browser check. |
| AC-004 | Unverified | Not run; TASK-001, TASK-002, TASK-008, TASK-009. | Stream/callback tests and browser Network evidence pending. |
| AC-005 | Unverified | Not run; TASK-001 through TASK-004, TASK-008. | Initial selection and independent state behavior pending. |
| AC-006 | Unverified | Not run; TASK-003, TASK-004, TASK-007, TASK-008. | Stale-state/disposal tests and documentation pending. |
| AC-007 | Unverified | Not run; TASK-003 through TASK-009. | Progress/status state, semantics, and visual evidence pending. |
| AC-008 | Unverified | Not run; TASK-005 through TASK-009. | Markup tests cannot prove keyboard operation or actual announcements. |
| AC-009 | Unverified | Not run; TASK-006, TASK-007, TASK-009. | Narrow-width, enlarged-text, and assistive-technology checks pending. |
| AC-010 | Unverified | Not run; TASK-001, TASK-003, TASK-005, TASK-007, TASK-008, TASK-009. | Tests, stories, and documentation not implemented. |

Record evidence for each result. A test command alone does not establish a pass
unless its result and relevant conditions are recorded. Not applicable
requires a reason and explicit user approval. Code changes after verification
invalidate evidence for affected criteria.

## Progress notes

- 2026-12-16: Confirmed the specification matches its explicit approval.
  Recorded the user's selection-level UploadState decision in plan.md,
  retaining the discussed alternatives as Q-006 through Q-008.
- 2026-12-16: User requested a test-first task review before the initial task
  file was created. Revised the plan/task set to three explicit red/green
  pairs followed by stories/documentation and verification; recorded Q-012.
  Plan approval is Pending. No code implemented, builds/tests run, or browser
  verification performed.
- 2026-12-16: User explicitly approved the complete plan and TASK-001 through
  TASK-009 with their dependencies. Recorded approval in plan.md. All tasks
  remain Pending; implementation has not started.
