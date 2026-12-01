# Accessibility reference

BitBlazor is a library of reusable Blazor components styled with Bootstrap
Italia. Aim for WCAG 2.2 AA in the behavior and content a component controls.
Conformance depends on the complete page, its content, and its use; a component
or checklist alone cannot establish page or legal compliance.

Use the [WCAG 2.2 Recommendation](https://www.w3.org/TR/WCAG22/) for normative
criteria and exceptions, and the [ARIA Authoring Practices Guide](https://www.w3.org/WAI/ARIA/apg/)
for widget patterns. Legal obligations depend on the product, jurisdiction, and
circumstances; this reference is not legal advice.

## Scope and review

- **Library:** provide semantic markup, accessible names and state, keyboard
  interactions, focus management, validation feedback, and perceivable component
  content as applicable. Preserve consumer-provided attributes and support
  accessible composition.
- **Consuming application:** owns page language, title, landmarks, heading
  hierarchy, skip navigation, route behavior, form submission, actual content,
  and page-level contrast and layout. Stories and sample pages also have these
  responsibilities. A library component can affect them but cannot guarantee them.
- **CRITICAL:** a severe barrier prevents users from accessing or operating
  important functionality; fix before merge. **IMPORTANT:** a significant
  barrier or conformance issue; address promptly. **SUGGESTION:** a best-practice
  improvement, not necessarily a WCAG failure. Assign severity from actual
  impact, not from a regex match or the criterion alone.
- Automated scans and source searches identify candidates, not proof. Verify
  keyboard behavior, accessible names/states, focus, layout, and announcements
  in a browser and with assistive technology where relevant. Report untested
  behavior and test conditions.

## WCAG 2.2 AA quick reference

This is a task-oriented summary, not an exhaustive substitute for WCAG.
Requirements apply where relevant and include exceptions in the standard.

| Principle | Criteria and practical checks |
|---|---|
| Perceivable | 1.1.1 text alternatives; 1.2.1/1.2.2 alternatives and prerecorded captions; 1.3.1 structure and relationships; 1.3.2 meaningful sequence; 1.3.3 instructions not based solely on sensory characteristics; 1.3.4 orientation; 1.3.5 input purpose and autocomplete. |
| Perceivable | 1.4.1 do not use color alone; 1.4.3 text contrast; 1.4.4 text resize to 200%; 1.4.10 reflow; 1.4.11 non-text contrast; 1.4.12 text spacing; 1.4.13 hover/focus content dismissible, hoverable, and persistent when required. |
| Operable | 2.1.1 keyboard; 2.1.2 no keyboard trap; 2.2.1 adjustable timing; 2.2.2 pause, stop, or hide applicable moving or auto-updating content; 2.3.1 flashing limits. |
| Operable | 2.4.1 bypass repeated blocks; 2.4.2 descriptive page title; 2.4.3 focus order; 2.4.4 link purpose; 2.4.6 headings and labels; 2.4.7 visible focus; 2.4.11 focus not entirely obscured. |
| Operable | 2.5.1 alternatives to multipoint/path gestures; 2.5.2 pointer cancellation; 2.5.3 visible label in accessible name; 2.5.4 alternative to motion actuation; 2.5.7 alternative to dragging; 2.5.8 minimum target size or a defined exception. |
| Understandable | 3.1.1 page language; 3.1.2 language of parts; 3.2.1/3.2.2 no unexpected context changes on focus or input; 3.2.6 consistent help; 3.3.1 error identification; 3.3.2 labels or instructions; 3.3.3 error suggestions where known. |
| Understandable | 3.3.4 error prevention for specified transactions; 3.3.7 redundant entry; 3.3.8 accessible authentication, with the criterion's exceptions. |
| Robust | 4.1.2 name, role, value, and states; 4.1.3 status messages programmatically exposed without moving focus. |

WCAG 2.2 removed 4.1.1 Parsing. Reduced motion is a useful practice and
2.3.3 Animation from Interactions is AAA, not an AA requirement. Avoid
presenting a suggested technique as the only way to satisfy a criterion.

## Semantic HTML and ARIA

Prefer native HTML. Use ARIA only when needed and permitted by the element.
ARIA does not implement keyboard behavior. Keep the visible label in the
accessible name, and ensure role, state, and accessible name reflect reality.

| Review concern | Detection and correction | Reference |
|---|---|---|
| S1 page language | Inspect the document root; consuming applications set the correct `lang`, and mark language changes where needed. | 3.1.1, 3.1.2 |
| S2/S3 headings | Check page heading structure in context. A single `h1` and no skipped levels are useful conventions, not universal standalone WCAG tests. | 1.3.1, 2.4.6 |
| S4/S5/S6 structure | Use landmarks and lists when appropriate, CSS for layout, and real table headers/associations for data. A layout table, if unavoidable, must not be presented as a data table. | 1.3.1, 2.4.1 |
| S7 link purpose | Inspect link text and its programmatic context; avoid ambiguous labels without sufficient context. | 2.4.4 |
| S8/BL1 interactive element | Use native buttons, links, or inputs. If a custom control is unavoidable, implement its full role, name, state, focus, and expected keyboard behavior. | 2.1.1, 4.1.2 |
| A1/A5 redundant ARIA | Do not add a redundant or conflicting role to a native element; do not rebuild a native control without a valid reason. | ARIA best practice |
| A2 hidden focus | Do not leave a focusable element under `aria-hidden="true"`. Use `hidden`, `inert`, removal, or appropriate disabling/focus removal according to the intended behavior. | 4.1.2 |
| A3/A4 required or invalid ARIA | Check role validity and role-specific required properties, states, and relationships against ARIA and the relevant widget pattern. | 4.1.2 |
| A6 icon-only control | Supply an accessible name, e.g. visible text, `aria-label`, or `aria-labelledby`; hide decorative icons from assistive technology as appropriate. | 4.1.2 |
| A7 presentation role | Do not rely on `role="presentation"` to hide a focusable control; browsers may ignore it. | ARIA best practice |
| A8 status messages | Where a dynamic update is a status message, expose it with an appropriate pre-existing live region; use assertive alerts sparingly for urgent content. Test actual announcements. | 4.1.3 |

Example of a named native control:

```html
<button type="button" aria-label="Close dialog">
  <svg aria-hidden="true"><!-- decorative icon --></svg>
</button>
```

## Keyboard, focus, and interactive widgets

| Review concern | Detection and correction | Reference |
|---|---|---|
| K1/K6 mouse-only interaction | Operate all functionality with a keyboard. Prefer native controls; support keyboard focus as well as hover for content triggered by hover. | 2.1.1, 1.4.13 |
| K2 focus order | Avoid positive `tabindex`; use DOM order, `0` for normal tab order, and `-1` for programmatic focus when appropriate. | 2.4.3 |
| K3/K7/BL4 dialogs | Modal dialogs need appropriate initial focus, focus containment, a way to leave, and focus restoration to the trigger or a logical alternative. Escape is generally expected unless an essential confirmation requires otherwise. Native `dialog.showModal()` supplies useful behavior but still requires testing. | 2.1.2, 2.4.3 |
| K4 skip navigation | Consuming applications provide a bypass mechanism for repeated blocks; a visible-on-focus skip link is one common technique. | 2.4.1 |
| K5 focus indicator | Never remove the focus outline without a visible replacement; check the indicator against its adjacent colors. | 2.4.7, 1.4.11 |
| BL6 conditional content | Manage focus when the interaction warrants it, particularly dialogs and when removing the focused element. Do not move focus merely because any content appears. | 2.4.3 |
| Popups | Test hover/focus-triggered content for dismissibility, hoverability, and persistence, including applicable WCAG exceptions. | 1.4.13 |
| Targets and gestures | Test target dimensions/spacing and provide single-pointer alternatives to dragging or multipoint gestures when required. | 2.5.1, 2.5.7, 2.5.8 |

For content that must receive focus after conditional rendering, request focus
after the element has actually rendered, such as in `OnAfterRenderAsync` with
an explicit pending-focus flag. `StateHasChanged()` plus `Task.Yield()` is not a
guarantee that the browser DOM has been updated. `ElementReference.FocusAsync()`
requires an available interactive renderer and an existing element; static SSR
cannot execute interactive focus or event behavior.

| Widget | Enter with Tab | Within widget | Typical exit |
|---|---|---|---|
| Tabs | Active tab | Left/Right; Home/End when supported; activation may be automatic or manual | Tab |
| Menu | Trigger, then menu item | Up/Down, Home/End as applicable; Enter/Space activate | Escape |
| Dialog | Initial focus inside | Tab/Shift+Tab stay within a modal dialog | Escape or explicit close |
| Combobox | Input | Arrow keys navigate options; Enter selects as applicable | Escape closes popup |
| Tree | Current tree item | Arrow keys navigate/expand; Home/End as applicable | Tab |

Use the relevant ARIA Authoring Practices pattern for orientation, selection,
activation, and exceptions rather than applying one keyboard table universally.

## Forms and validation

| Review concern | Detection and correction | Reference |
|---|---|---|
| F1/F6 label | Associate an input with a visible label when feasible; a placeholder is not a label. Provide instructions when necessary. | 1.3.1, 3.3.2 |
| F2/BL5 errors | Identify errors in text and programmatically associate applicable feedback with the input, e.g. `aria-describedby`; expose invalid state when appropriate. Preserve existing help-text IDs when adding error IDs. | 3.3.1, 4.1.2 |
| F3 required | Convey requirements in text or instructions as well as programmatically, e.g. native `required`; do not rely on color alone. | 1.4.1, 3.3.2 |
| F4 submission | An error summary or focusing an invalid field is a useful form-level technique; ensure errors are discoverable and described, rather than assuming either technique is mandatory in every form. | 3.3.1, 3.3.3 |
| F5 authentication | Avoid inaccessible cognitive-function tests unless a permitted exception or accessible alternative applies; do not block paste or password managers. | 3.3.8 |
| Input purpose | Provide suitable `autocomplete` values for information about the user where applicable. | 1.3.5 |

```html
<label for="email">Email address</label>
<input id="email" type="email" aria-invalid="true"
       aria-describedby="email-help email-error">
<span id="email-help">Use your work email.</span>
<span id="email-error">Enter a valid email address.</span>
```

This illustrates the intended relationship, not an existing BitBlazor API.
`BitFormComponentBase<T>` currently supplies `Id`, `AdditionalTextId`,
`CurrentEditContext`, `ValueExpression`, `For`, and
`RenderValidationMessage()`, but does **not** supply `FieldId` or `IsInvalid`.
Do not assume it automatically exposes or links validation errors to the input.
Check the actual component and test its behavior; record missing accessibility
behavior as a gap instead of presenting it as already implemented.

## Visual presentation and media

| Review concern | Detection and correction | Reference |
|---|---|---|
| V1 text contrast | Measure actual foreground/background colors: normally at least 4.5:1 for normal text and 3:1 for large text, subject to WCAG exceptions. | 1.4.3 |
| V2 color alone | Add text, shape, icon, pattern, or another non-color distinction when color communicates meaning. | 1.4.1 |
| V3/V4 resizing and reflow | Test text resize to 200%, text-spacing overrides, and reflow at the equivalent of 320 CSS pixels where applicable; pixel units alone do not prove failure. | 1.4.4, 1.4.10, 1.4.12 |
| Non-text contrast | Check relevant UI boundaries, states, and meaningful graphics against adjacent colors at 3:1, subject to exceptions. | 1.4.11 |
| V5 motion | Respect `prefers-reduced-motion` for non-essential animation as a best practice; check applicable pause/stop and flashing requirements separately. | 2.2.2, 2.3.1; 2.3.3 AAA |
| D1/D2 images | Give informational and functional images meaningful alternatives; use empty `alt` for decorative images, and hide decorative SVGs appropriately. | 1.1.1 |
| D3 prerecorded media | Provide captions for prerecorded synchronized video and required alternatives for audio-only/video-only content. | 1.2.1, 1.2.2 |
| D4 autoplay audio | Avoid automatically playing audio; if audio plays for more than three seconds, provide the required pause/stop or independent volume control. | 1.4.2 |

## Blazor-specific application concerns

- **BL2:** Routable application pages should provide a descriptive `PageTitle`
  or equivalent title management. A component library cannot set every host
  page's title.
- **BL3:** Evaluate how route changes and new page context are communicated to
  assistive technology in the host application's navigation and focus strategy.
  Do not assume a live region is universally required or that JavaScript
  `document.title` can be read directly as a C# expression. Test the actual
  router, render mode, browser, and assistive technology.
- Components using event handlers or JS require an interactive render mode for
  those behaviors. Describe static SSR limitations instead of claiming every
  behavior works in all modes.

## Review checklist

- **Perceivable:** meaningful alternatives and captions; semantic structure;
  contrast and non-color state cues; reflow, resize, spacing, and accessible
  hover/focus content.
- **Operable:** keyboard and pointer access; logical focus, visible focus,
  appropriate modal behavior and restoration; applicable timing, flashing,
  gesture, and target-size requirements.
- **Understandable:** descriptive labels and instructions; required-field and
  error feedback; appropriate input purpose; no unexpected context changes;
  accessible authentication where relevant.
- **Robust:** correct name, role, value, states, and relationships; no hidden
  focusable controls; appropriate status announcements. Test with assistive
  technology and record what was not verified.
- **Host application:** page language/title, headings, landmarks, bypass
  mechanism, route focus/announcements, form-level error handling, and actual
  content are evaluated in context.
