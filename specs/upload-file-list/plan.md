# Implementation plan: upload-file-list

## Change identity

- **Name:** `upload-file-list`
- **Specification:** `spec.md`
- **Spec approval:** Pending
- **Plan approval:** Pending
- **Task set:** `tasks.md`, TASK-001 through TASK-011
- **Prior approval basis:** On 2026-12-16, compared the then-current specification with
  the complete specification and explicit approval in this conversation.
  REQ-001 through REQ-007, AC-001 through AC-010, scope, constraints, and
  Q-001 through Q-005 match. No specification changes are proposed.
- **Current gate:** The 2026-12-31 request adds form binding and validation.
  The revised specification and this provisional plan both require explicit
  approval, in that order, before implementation.

## Approach

### Test-first execution

- Implement selection, state reporting, and accessible presentation as three
  explicit red/green task pairs. Run each focused test group and record an
  expected behavioral failure before implementing that group's behavior.
- Add a separate red/green pair for form binding and validation after the
  selection pair. Record behavioral failures before implementation.
- Add only the minimum API declarations/component scaffolding needed for a
  runnable test. A compilation failure, missing SDK, or setup error is not
  acceptable red evidence. Test state through the selection callback rather
  than exposing internal constructors solely for tests.
- After implementation, run the new group and earlier upload tests to green.
  Refactor only while preserving those results. Do not weaken assertions to
  match incorrect behavior or leave temporary scaffolding/stubs behind.
- Record red and green commands, results, and the behavior demonstrated in
  `tasks.md`. Expected development failures are not acceptance passes.
  Browser-only requirements retain separate manual verification.

### Composition and responsibilities

- Provisionally derive `BitBlazor.Form.BitUploadField` from
  `BitFormComponentBase<IReadOnlyList<IBrowserFile>?>`, with markup in
  `.razor` and logic/parameters in `.razor.cs`. Use its existing binding,
  field-validation, required, disabled, label, and helper-text facilities.
  `InputFile` does not itself bind a model field: wire selection and
  `EditContext` field notifications explicitly.
- Compose Blazor `InputFile`, existing `BitIcon` and `Icons` constants,
  `CssClassBuilder`, and bundled Bootstrap Italia classes. No existing progress
  component was found; render the small progress indicator locally.
- Keep the native input directly before its label, preserving Bootstrap
  Italia's adjacent-sibling label and keyboard-focus styling. Do not wrap the
  component in a form, nest forms, or add component-specific JavaScript.
- The component owns the current selection and its observation lifetime.
  The application owns streams, transport, limits, validation, and outcomes.
  Do not add a transport service or package dependency. No shared-base change
  is currently planned; if the existing base proves unsuitable, propose the
  smallest compatible alternative and obtain approval before changing the plan.

### Public component API

| Member | Type / default | Responsibility |
|---|---|---|
| `Label` | Inherited `string`, `"Carica file"` default | Customizable visible selector label; require nonblank text. |
| `Multiple` | `bool`, `false` | Enable native multiple selection. |
| `FilesSelected` | `EventCallback<UploadState>` | One callback for each non-empty selection; payload contains that batch's file entries and update methods. |
| `Value`, `ValueChanged`, `ValueExpression` | Inherited nullable `IReadOnlyList<IBrowserFile>` binding | Report user selections to a model and identify its `EditContext` field; binding is optional outside a form. |
| `For` | Inherited expression for the bound file-list field | Identify validation messages for the same model field. |
| `Required`, `Disabled` | Inherited `bool`, `false` | Forward native required/disabled state to the input; required also has an accessible state. |
| `AdditionalText`, `AdditionalTextId` | Inherited | Render optional associated help text and preserve its relationship alongside validation feedback. |
| `Id` | Inherited `string?` | File input ID; generate one stable instance ID when omitted. |
| `CssClass` | Inherited `string?` | Consumer CSS classes on the component wrapper, composed using `AddCustomCssClass()`. |
| `AdditionalAttributes` | Inherited attribute dictionary | Forward input attributes, including caller-provided ARIA descriptions and data attributes. Preserve required input classes and component-managed identity, type, multiplicity, and change handling. |

Use Italian default status text, consistent with the linked example and the
existing modal's Italian default label. Do not add a localization framework,
status-text customization API, or item templates in this increment. Document
the input/wrapper attribute targets and inherited form parameters.

### Selection-level state API

Add these public types in `BitBlazor.Form`, with XML documentation:

| Type / member | Contract |
|---|---|
| `UploadStatus` | Enum: `Selected`, `Uploading`, `Success`, `Error`. |
| `UploadFileState` | Read-only public properties: `IBrowserFile File`, `UploadStatus Status`, `double? Progress`, and `string? ErrorMessage`. Created/updated internally by its containing state. |
| `UploadState.Files` | `IReadOnlyList<UploadFileState>` exposing a non-mutable view of the selection in browser order. Entries start as Selected. The component creates a new `UploadState` for each selection. |
| `UploadState.ReportUploadingAsync(IBrowserFile file, double? progress = null)` | Set Uploading, clear a previous error, and report a finite percentage from 0 through 100, or null for indeterminate progress. |
| `UploadState.ReportSuccessAsync(IBrowserFile file)` | Set Success and clear obsolete progress/error information. |
| `UploadState.ReportErrorAsync(IBrowserFile file, string errorMessage)` | Set Error with nonblank explanatory text and clear obsolete progress information. |

- These methods return `Task` and notify the observing component, so consumers
  await updates without an `@ref`, status dictionary, or manual parent render.
  Use an internal awaitable notification hook, not a new public event API.
- Identify files by the exact `IBrowserFile` references in the callback,
  never by filename, size, or content type. Duplicate filenames remain separate.
- Reject null/foreign file arguments, invalid percentages, and blank error
  messages explicitly with standard argument exceptions before changing state.
  Do not clamp invalid values or report success after an invalid update.
- Serialize state mutations and provide coherent read-only entry snapshots
  for rendering; do not hold locks while awaiting a notification. Marshal
  component refreshes through `InvokeAsync`.
- Detach the prior state on replacement and detach the current state on
  component disposal. Guard queued notifications against stale selections
  and disposal. A retained old state remains usable by the application, but
  its updates cannot render or mutate the current selection.
- No aggregate batch status, aggregate percentage, retry policy, or public
  state constructor is needed. Per-file outcome reports are explicit;
  returning from the selection callback never implies success.

### Selection lifecycle

1. Ignore an empty selection notification without clearing the current list
   or invoking the application callback.
2. Read all selected browser-file handles without opening their streams.
   In multiple mode, pass the actual `InputFileChangeEventArgs.FileCount` to
   `GetMultipleFiles` instead of inheriting its default ten-file limit.
3. Detach the old state and establish/observe the new Selected state. Update
   the bound list, notify its `EditContext` field when present, and request
   rendering before awaiting `FilesSelected.InvokeAsync(newState)`. Both
   payloads describe the same batch in browser order.
4. Reflect application state reports independently for each file. Do not
   catch callback/transport exceptions and fabricate a successful outcome.
   Consumers handle expected upload failures and call `ReportErrorAsync`.
5. Replacement changes the displayed batch only. It does not cancel transport,
   buffer file contents, or preserve browser-file access across selections.
   Binding reports user selection; assigning or clearing the model does not
   programmatically select or reset the native input or displayed list.

### Form validation

- Support use with or without an `EditForm`. For an identified form field,
  invoke the bound-value callback and notify the `EditContext` after a
  non-empty selection. Render field messages and invalid state from actual
  validation results, not from upload error status.
- Associate field errors and optional help text with the native input without
  dropping caller-supplied descriptions. Expose invalid state programmatically;
  the existing base's message renderer alone does not establish this relation.
- Forward the native `required` and disabled states. Document that a null
  value can be checked with `[Required]`, but an empty collection needs an
  appropriate collection-validation rule. Browser constraint validation and
  Blazor model validation are distinct and require separate evidence.

### Markup, accessibility, and layout

- Render `ul.upload-file-list` below the selector and one keyed
  `li.upload-file` per current entry. Use `uploading`, `success`, and `error`
  classes where applicable; Selected must not look like a completed upload.
- Render filenames and error text as encoded text. Use non-interactive icons,
  including success/error indicators, rather than copying the example's
  cancel/remove buttons or disabled success button.
- Associate the visible label with the input's stable ID. Preserve native
  keyboard operation and the focus outline on the adjacent label.
- Give each entry stable text/status IDs. Expose status text and associate
  errors and a named progressbar with their file. A determinate progressbar
  exposes min 0, max 100, and its actual value; indeterminate progress omits
  `aria-valuenow`. Hide decorative SVGs from assistive technology.
- Keep a polite live region present from initial render. Announce selection
  changes and per-file status/error transitions without moving focus. Do not
  announce percentage-only updates or put the whole changing list in a live
  region.
- Use scoped CSS only for necessary filename/error wrapping, flex sizing,
  progress layout, and any verified focus gap. Account for `InputFile`'s
  child-rendered input when using CSS isolation. Do not edit vendor CSS.

## Components and files

| Area / file | Planned change | Requirement / criterion IDs |
|---|---|---|
| `src\BitBlazor\Form\UploadField\BitUploadField.razor`, `.razor.cs`, `.razor.css` | Selection, optional form binding and validation, notification lifetime, accessible list and progress, scoped layout. | REQ-001 through REQ-006, REQ-008; AC-001 through AC-009, AC-011, AC-012 |
| `src\BitBlazor\Form\UploadField\UploadState.cs`, `UploadFileState.cs`, `UploadStatus.cs` | Selection-level state and per-file updates. | REQ-003, REQ-004; AC-004 through AC-007 |
| `tests\BitBlazor.Test\Form\UploadField\` | Test-first selection, form validation, state-reporting, and behavior/rendering tests using existing xUnit/BunitContext patterns. Exercise state through captured callback payloads. | REQ-007, REQ-008; AC-001 through AC-008, AC-010 through AC-012 |
| `stories\BitBlazor.Stories\Components\Stories\Form\BitUploadField.stories.razor` | Default controls, single/multiple selection, form validation, consumer-driven determinate/indeterminate progress, success, error, and long filenames. Add a scoped helper alongside it only if needed for independent story state. | REQ-005 through REQ-008; AC-007 through AC-012 |
| `docs\form\upload-field.md`, `docs\README.md`, `docs\form\form-components.md` | API/state reference, form binding and validation, native reset limitations, usage and lifecycle caveats, and navigation entries. | REQ-007, REQ-008; AC-006, AC-010 through AC-012 |
| `specs\upload-file-list\tasks.md` | Record task outcomes and criterion-level verification evidence without erasing failures or limitations. | AC-001 through AC-010 |

## Risks and decisions

| ID | Question / risk | Decision, mitigation, or approval needed |
|---|---|---|
| Q-006 | Declarative dictionary or imperative component-reference API? | User proposed an `UploadState` class instead. Neither original option will be implemented. |
| Q-007 | One state object per file or one for the selection? | User requested discussion of both; the alternatives were compared for callback shape, notifications, and replacement. |
| Q-008 | Which state model follows that discussion? | User explicitly chose selection-level `UploadState` with per-file entries and update notifications. Retain the per-file-only alternative for future reconsideration, not implementation. |
| Q-009 | Default label/status language? | Proposed: Italian defaults and a customizable selection label, as described above; subject to plan approval. |
| Q-010 | Exact update mechanism and invalid progress handling? | Proposed: awaitable report methods, read-only entries, explicit argument exceptions, and private observation; subject to plan approval. |
| Q-011 | Which component base should be used? | Previously approved: `BitComponentBase` without form binding. On 2026-12-31 the user requested `BitFormComponentBase` or a suitable variant. The provisional plan uses `BitFormComponentBase<IReadOnlyList<IBrowserFile>?>`; review suitability before implementation, and seek approval for a material alternative. |
| Q-012 | Should tasks follow a test-first approach? | User requested this when reviewing the initial task-file write. Revised to explicit runnable red/green pairs with recorded evidence before each implementation step. |
| R-001 | Old async uploads and notifications may outlive selection or disposal. | Detach observers, guard queued refreshes, test same-name replacement and disposal. Document native stream lifetime; do not imply cancellation. |
| R-002 | Vendor styles truncate filenames and position progress absolutely. | Inspect the bundled CSS, use minimal scoped overrides, and verify long filenames/error text at narrow widths and enlarged text. |
| R-003 | bUnit cannot prove native dialog behavior or actual announcements. | Require browser, keyboard, and screen-reader checks; record unavailable checks as Unverified, not Passed. |
| R-004 | Test tooling/runtime availability may differ from the installed SDK. | The repository testing reference/CI uses .NET 10; planning found SDK 11.0.101 but no SDK 10. Check actual tool/runtime compatibility during implementation; do not change targets or dependencies just to bypass a failure. |

Q-001 through Q-005 and Q-013 remain recorded in the specification. The 2026-12-31
validation request changes an earlier exclusion; this revised plan remains
provisional until the revised specification and plan are approved.
Before changing the public library API, apply the required .NET compatibility
guidance; keep this additive and preserve existing callers.

## Verification approach

No implementation or verification check below has run yet.

| Criterion | Planned evidence |
|---|---|
| AC-001 | bUnit default/specified `multiple` markup and single/multiple selection cases. |
| AC-002 | bUnit initial list, filenames/browser order, encoded markup-like filenames, and Bootstrap classes; browser appearance. |
| AC-003 | bUnit successive batches and empty notification; browser selection followed by dialog cancellation with callback count and list unchanged. |
| AC-004 | bUnit callback count/payload, readable test-file content and metadata, a batch larger than ten, and a file double proving selection itself does not open streams. Confirm no component-owned transport; browser Network inspection excludes host-owned traffic. |
| AC-005 | Tests using captured UploadState payloads for initial Selected, independent per-file updates, and callback completion without implicit success. |
| AC-006 | Tests retaining old states across replacement, including identical filenames, queued refresh/disposal boundaries, and review of stream/cancellation documentation. |
| AC-007 | State validation tests through captured callback payloads and bUnit determinate/indeterminate progress, state classes/text, encoded errors, and absent action buttons. |
| AC-008 | bUnit IDs/label association, custom label/classes/attributes, status/error relationships, decorative icons, and live-region updates excluding percentage-only changes; browser keyboard/focus and screen-reader announcements. |
| AC-009 | Story-host browser checks at 320 CSS pixels and 200% text resize with long names/errors and all states; record browser, OS, assistive technology, conditions, and limitations. |
| AC-010 | Focused tests pass, stories compile and demonstrate the documented API, examples are reviewed against working story code, and documentation covers all specified caveats and exclusions. |
| AC-011 | bUnit form tests use an actual `EditContext`, invalid messages and subsequent valid selection; check bound browser order, field notification, associated error and invalid state, plus standalone selection. |
| AC-012 | bUnit asserts required and accessible attributes in both states; a real browser exercises native required-file constraint validation. |

Planned automated commands from the repository root:

```powershell
dotnet build src\BitBlazor\BitBlazor.csproj --configuration Release
dotnet test tests\BitBlazor.Test\BitBlazor.Test.csproj --configuration Release --filter "FullyQualifiedName~BitBlazor.Test.Form.UploadField"
dotnet build stories\BitBlazor.Stories\BitBlazor.Stories.csproj --configuration Release
git diff --check
```

Use existing compiler/analyzer checks; no new linting or browser-test tooling
is planned. Broaden testing only for failures or affected shared behavior.
Run the story host for browser checks and verify it responds before using it.
Record actual command outcomes and manual evidence per criterion in `tasks.md`.
Any missing required manual evidence leaves its criterion Unverified and
blocks a claim of full verification.

## Plan approval record

- **Status:** Pending
- **Decision date:** Not approved
- **Approved content:** Not approved for the requested validation change.
- **Decision:** Awaiting an approved revised specification, then a revised
  plan and explicit approval of its full contents and task dependencies.

### Previous approval (invalidated)

- **Decision date:** 2026-12-16
- **Approved content:** The complete plan presented to the user, including
  the component and selection-level UploadState API, composition,
  responsibilities, test-first approach, accessibility behavior, file scope,
  risks/decisions Q-006 through Q-012, criterion-level verification approach,
  and TASK-001 through TASK-009 with their dependencies in `tasks.md`.
- **Decision:** User explicitly selected "Approve this plan and task
  dependencies". This records plan approval; implementation has not started.
- **Invalidated:** 2026-12-31; the requested validation scope and base
  contradict the approved specification and plan.
