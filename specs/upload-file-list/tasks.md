# Tasks: upload-file-list

## Implementation tasks

Allowed task status: `Pending`, `In progress`, `Done`, or `Blocked`.

All tasks are Pending. The specification and plan approvals were invalidated
by the 2026-12-31 form-validation request. This revised task set is
provisional; no implementation task is ready until both approvals are renewed.

| ID | Task | Acceptance criteria | Depends on | Status | Outcome / notes |
|---|---|---|---|---|---|
| TASK-001 | RED: Add runnable bUnit selection tests: default/specified multiple mode, initial selection/list, complete callback payload and stream access, more than ten files, no automatic stream reads, replacement/empty notification, and no success on callback completion. Add only minimum API/component scaffolding; capture behavioral failures before implementation. | AC-001, AC-002, AC-003, AC-004, AC-005, AC-010 | None | Pending | Apply .NET public-API compatibility guidance before declarations. Red must be an assertion failure, not a compilation/setup failure. |
| TASK-002 | GREEN: Implement native InputFile selection, initial UploadState/per-file entries, replacement, full-batch callback, and minimal list rendering. Make TASK-001 tests pass without weakening assertions. | AC-001, AC-002, AC-003, AC-004, AC-005 | TASK-001 | Pending | No transport, custom JS, or file restrictions; form binding follows in TASK-011. |
| TASK-010 | RED: Add runnable tests for file-list binding, actual EditForm invalid/valid field state and accessible feedback, field notification, required attributes, and standalone selection. Record behavioral failures before implementation. | AC-010, AC-011, AC-012 | TASK-002 | Pending | Use real validation messages; browser constraint behavior still requires manual evidence. |
| TASK-011 | GREEN: Implement selection binding, EditContext field notification, associated form validation and native required state. Pass TASK-010 and earlier upload tests. | AC-011, AC-012 | TASK-010 | Pending | No programmatic selection/reset or transport. Preserve help-text and caller description relationships. |
| TASK-003 | RED: Add state-reporting tests using UploadState captured from real selection callbacks: independent updates without parent re-render, determinate/indeterminate progress data, invalid report arguments, stale-state replacement with identical filenames, and queued refresh/disposal boundaries. Record behavioral failures before adding reporting/observation behavior. | AC-005, AC-006, AC-007, AC-010 | TASK-011 | Pending | Add method signatures only as required for compilation; do not expose internal constructors for tests. |
| TASK-004 | GREEN: Implement awaitable per-file reports, validation, coherent snapshots, private change observation, renderer dispatch, stale-notification guards, and detachment on replacement/disposal. Pass TASK-003 and all earlier tests. | AC-005, AC-006, AC-007 | TASK-003 | Pending | Temporary method stubs must be removed. Old-state reports cannot alter the current selection. |
| TASK-005 | RED: Add focused presentation tests for Bootstrap classes, encoded names/errors, progress semantics, label/ID/custom attribute relationships, decorative icons, meaningful live-region transitions excluding percentage ticks, and absent action buttons. Record behavioral failures for newly specified presentation. | AC-002, AC-007, AC-008, AC-010 | TASK-004 | Pending | Tests assert observable semantics, not entire incidental markup. Responsive and actual assistive-technology behavior still need manual evidence. |
| TASK-006 | GREEN: Complete accessible Bootstrap Italia list/icons, progress and errors, persistent live region, label/focus structure, and scoped wrapping/progress layout. Pass TASK-005 and all earlier tests. | AC-002, AC-007, AC-008, AC-009 | TASK-005 | Pending | No cancel/remove/retry buttons; no vendor CSS edits. |
| TASK-007 | Add independent Default, multiple-selection, lifecycle, form-validation, and long-filename stories; document all API types, form binding, validation, reset limitations, stream/security/render-mode caveats and exclusions; add documentation navigation entries. | AC-006, AC-007, AC-008, AC-009, AC-010, AC-011, AC-012 | TASK-006 | Pending | Simulated outcomes must be explicitly labeled. No upload endpoint required. |
| TASK-008 | Run library build, focused upload tests, story build, and whitespace check from plan.md; resolve change-related failures using a failing regression test first, and record automated evidence per applicable criterion. | AC-001, AC-002, AC-003, AC-004, AC-005, AC-006, AC-007, AC-008, AC-010, AC-011, AC-012 | TASK-007 | Pending | Preserve earlier red/green evidence; record actual final outcomes. |
| TASK-009 | Verify the story in a real browser: native selection/cancellation and required-file constraint, keyboard/focus, no component-owned network upload, screen-reader announcements, 320 CSS pixel layout and 200% text resize. Reconcile all criterion results and record environments and limitations. | AC-001, AC-002, AC-003, AC-004, AC-007, AC-008, AC-009, AC-010, AC-012 | TASK-008 | Pending | Missing required manual evidence remains Unverified; record any blocker explicitly. |

Every criterion is covered. A task may start only when every listed dependency
is Done and both approvals are current.

Dependency sequence:

```text
TASK-001 (selection RED) -> TASK-002 (selection GREEN)
  -> TASK-010 (form RED) -> TASK-011 (form GREEN)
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
| AC-010 | Unverified | Not run; TASK-001, TASK-003, TASK-005, TASK-007, TASK-008, TASK-009, TASK-010. | Tests, stories, and documentation not implemented. |
| AC-011 | Unverified | Not run; TASK-010, TASK-011, TASK-007, TASK-008. | Form binding, validation and accessible feedback not implemented. |
| AC-012 | Unverified | Not run; TASK-010, TASK-011, TASK-007, TASK-008, TASK-009. | Native browser constraint and required attributes not verified. |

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
- 2026-12-31: An attempted TASK-001 scaffold was interrupted before tests or
  a red run. At this update the upload scaffold and upload tests are absent
  from the worktree; no implementation or verification is being claimed.
  The user requested native validation and a form base. Specification and plan
  approvals are Pending while the scope is clarified. All AC-001 through
  AC-010 remain Unverified; there is no completed verification evidence to
  invalidate.
- 2026-12-31: The user chose both EditForm and browser-native required
  validation, `IReadOnlyList<IBrowserFile>?` for the bound value, and deferral
  of programmatic reset. Added draft REQ-008, AC-011/AC-012, and form
  red/green tasks TASK-010/TASK-011. Both new criteria remain Unverified.
- 2026-12-31: During the interrupted attempt, the user stated "I will specify
  the full markup in rendering tests" and then stopped implementation. Preserve
  this input for the next implementation discussion.
