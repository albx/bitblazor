# Specification: upload-file-list

## Change identity

- **Name:** `upload-file-list`
- **Status:** Draft
- **Spec approval:** Pending
- **Related issue:** [#36 - Add Upload component](https://github.com/albx/bitblazor/issues/36)
- **Design reference:** [Bootstrap Italia: Upload con lista di file](https://italia.github.io/bootstrap-italia/docs/form/upload/#upload-con-lista-di-file)

## Problem and outcome

BitBlazor has no upload component. Introduce `BitUploadField` for selecting
files, listing them below the selector, and notifying the consuming application
so it can upload them. The application controls transport and reports per-file
progress and outcomes. This is a deliberately limited first increment of #36,
not completion of the entire issue.

## Scope

### In scope

- File-dialog selection, configurable as single or multiple, defaulting to single.
- A Bootstrap Italia styled file list below the selector.
- A selection callback exposing readable browser files.
- Consumer-controlled Selected, Uploading, Success, and Error states per file,
  optional upload percentage, and error text.
- Optional binding of the selected browser-file list to a form model, Blazor
  `EditForm` validation, and native browser required-file validation.
- Accessible labels, keyboard interaction, status feedback, responsive layout,
  focused tests, documentation, and stories.
- A question and decision register preserving deferred topics.

### Out of scope

- Drag-and-drop, image previews, avatar upload, and gallery variants.
- Accepted-type filtering and component-enforced maximum file size or count.
- Built-in HTTP transport, storage, server endpoints, and security validation.
- Cancel, remove, retry, and append-selection actions.
- Dedicated progress, completion, and error callbacks; the application already
  owns these operations and supplies their states.
- Custom icon APIs and item templates.
- Programmatic selection or reset of the native file input and displayed list
  by assigning or clearing the bound model value.

## Requirements

| ID | Requirement | Rationale / notes |
|---|---|---|
| REQ-001 | Provide `BitUploadField` with configurable single/multiple native file selection, single by default. | Preserve native file-dialog and keyboard behavior. |
| REQ-002 | Display the current selection below the selector, with one entry per selected file showing its filename. A new selection replaces the previous selection rather than appending. | Simplest selection model; no accumulated queue. |
| REQ-003 | Invoke an asynchronous selection callback once per non-empty selection, exposing every file in that selection with its metadata and a way to open its content stream. Establish the current selection before invoking the callback. | The consuming application performs upload; the component does not read or upload file contents automatically. |
| REQ-004 | Allow the consumer to report Selected, Uploading, Success, and Error independently for each current file, with optional percentage while Uploading and explanatory text for Error. | Newly selected files start as Selected. Callback completion alone must not imply successful upload. |
| REQ-005 | Use the applicable Bootstrap Italia file-list appearance, including upload/file icons and distinct upload, success, and error feedback. | Use the basic list variant, without nonfunctional cancel/remove/retry controls. |
| REQ-006 | Provide a customizable visible selection label, semantic file-list markup, keyboard-operable selection, visible focus, and accessible per-file states, progress, and errors. | Component-owned behavior targets WCAG 2.2 AA; color or icons alone must not convey status. |
| REQ-007 | Document and demonstrate the public API, selection replacement, consumer-owned upload lifecycle, interactive-rendering requirements, and deferred restrictions. Add focused behavioral tests. | Examples must distinguish file selection from successful upload. |
| REQ-008 | Support optional binding of the current selection as `IReadOnlyList<IBrowserFile>?`, integration with `EditForm` field validation, and native required-file validation. Associate validation feedback with the input. | Selection is form input; upload progress and outcomes remain application-controlled and separate from form validity. |

## Acceptance criteria

| ID | Requirement IDs | Observable criterion |
|---|---|---|
| AC-001 | REQ-001 | With default settings, the native file input does not enable multiple selection. Enabling multiple selection allows a batch of files in one dialog operation. |
| AC-002 | REQ-002, REQ-005 | Initially no file entries appear. Selecting files produces a semantic list below the selector using `upload-file-list`, with one `upload-file` entry per file and filenames rendered as text, not markup. |
| AC-003 | REQ-002, REQ-003 | Selecting batch B after batch A leaves only B in the current list and emits one callback containing only B. Dismissing the dialog without changing its selection does not clear the list or emit a new callback. |
| AC-004 | REQ-003 | For both a single file and a multiple-file batch, the callback runs once per selection and supplies all selected files, including names, sizes, content types, and stream access. Selection does not trigger built-in network requests or automatic content reads. |
| AC-005 | REQ-004 | Each new entry starts as Selected. Consumer updates can independently show Uploading, Success, or Error for a file. Returning from the selection callback without a state update does not mark any file successful. |
| AC-006 | REQ-002, REQ-004 | After replacing batch A with B, a late progress or outcome update associated with A cannot change B's entries. Documentation explains that replacement does not cancel application-owned uploads and that native browser-file stream lifetimes must be respected. |
| AC-007 | REQ-004, REQ-005, REQ-006 | A reported Uploading percentage, such as 40%, is reflected visually and programmatically by a named progress indicator. Uploading without a known percentage is indeterminate and does not expose a fabricated numeric value. Success and Error have distinguishable styling and text; consumer-supplied error text is rendered as text. No cancel/remove/retry control is rendered. |
| AC-008 | REQ-006 | The visible selection label is programmatically associated with the file input and can be customized. Keyboard users can focus and activate selection without a trap, retain visible focus, and receive state changes without unexpected focus movement. Decorative icons are hidden from assistive technology; per-file status and errors are discoverable, and meaningful status changes are announced without announcing every percentage tick. |
| AC-009 | REQ-005, REQ-006 | In the story host, the selector and list remain usable with long filenames at 320 CSS pixels and 200% text resize, without component-induced horizontal scrolling or obscured content. Check keyboard behavior and screen-reader status announcements in a browser; record environment and any unverified checks. |
| AC-010 | REQ-007 | Focused tests cover single/multiple selection, replacement, callback payloads, independent state rendering, late updates, and accessible markup. Documentation and stories demonstrate single and multiple selection plus consumer-driven progress, success, and error; they explain host-owned transport, stream limits/security validation, and interactive-rendering requirements. |
| AC-011 | REQ-008 | In an `EditForm`, a non-empty user selection updates the bound nullable list in browser order and notifies the correct model field. An invalid field shows associated validation feedback and invalid state; after a valid replacement and revalidation the feedback and invalid state update. Selection and `FilesSelected` also work without an `EditForm`. |
| AC-012 | REQ-008 | When required is enabled, the native file input exposes `required` and an accessible required state; when required is false, it does not. A real-browser check exercises the browser's required-file constraint independently of Blazor model validation. |

## Constraints and assumptions

- Follow existing BitBlazor component/base-class, parameter, CSS composition,
  test, documentation, and story conventions. Do not change unrelated components.
- Use Blazor browser-file facilities; file-content access and callbacks require
  an interactive render mode. Static SSR alone cannot perform this workflow.
- Deferring component restrictions does not remove browser, framework, stream,
  or server limits. Do not silently truncate a multiple-file selection.
- Consumers own stream-read limits, validation of untrusted file metadata and
  contents, upload transport, exception handling, and reporting upload errors.
- Replacing the list does not promise to cancel active uploads or preserve
  access to files from earlier native input selections.
- The nullable bound file list reports user selections; assigning or clearing
  the model does not programmatically populate or reset the native input or
  displayed selection. A native file input cannot be populated from model data.
- A null initial model value can be validated as required; consumers requiring
  validation of an empty collection need an appropriate collection rule.
- The default label language, exact API signatures, state-update mechanism,
  and percentage-input validation will be settled during planning and must
  preserve the behaviors specified here.
- This specification does not claim whole-page accessibility conformance.

## Decisions and open questions

All questions raised during specification are retained below. Deferred topics
are future considerations, not requirements for this increment.

| ID | Question | Decision / disposition |
|---|---|---|
| Q-001 | Include only selection/list/callback, or also lifecycle states? | User chose consumer-controlled progress, success, and error states. Drag-and-drop is deferred. |
| Q-002 | Include accepted types, maximum size, and maximum count now? | User deferred all three. Revisit in a later increment of #36. |
| Q-003 | Replace or append when files are selected again? | User requested the simplest behavior and asked to track every question. Use replacement; retain append as a future consideration. |
| Q-004 | Is single/multiple selection configurable, and what is the default? | User chose configurable selection with single-file selection by default. |
| Q-005 | How are upload states controlled, and are cancel/remove/retry actions included? | User accepted Selected initially, application-reported Uploading with optional percentage, Success, and Error with text. Callback return does not imply success. Cancel/remove/retry controls are deferred. |
| Q-013 | What form validation and binding should file selection support? | On 2026-12-31 the user requested native validation and `BitFormComponentBase` inheritance, or a suitable form-base variant if necessary. The user chose both `EditForm` model validation and native required-file validation, bound to `IReadOnlyList<IBrowserFile>?`; programmatic reset is deferred. |

The requested validation change is a material scope change. The revised
requirements, criteria, and scope above are a draft pending explicit approval.

## Spec approval record

- **Status:** Pending
- **Decision date:** Not approved
- **Approved content:** Not approved for the requested validation change.
- **Decision:** Awaiting explicit approval of the complete revised
  specification, including REQ-008 and AC-011 through AC-012.

### Previous approval (invalidated)

- **Decision date:** 2026-12-16
- **Approved content:** The complete specification presented to the user:
  REQ-001 through REQ-007, AC-001 through AC-010, the defined scope and
  exclusions, constraints and assumptions, and decisions Q-001 through Q-005.
- **Decision:** User explicitly selected "Approve this specification".
  Approval covers the specification only; an implementation plan requires
  separate explicit approval before coding.
- **Invalidated:** 2026-12-31; the requested form validation changes the
  previously approved scope and requires a revised specification.
