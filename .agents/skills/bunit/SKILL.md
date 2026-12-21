---
name: bunit
description: "Write or update bUnit tests for BitBlazor components, including generated markup, interactions, callbacks, and form behavior."
---

# Test BitBlazor components with bUnit

Use this skill when writing or updating component tests. Inspect the component
and nearby tests first; test the requested behavior rather than assumptions
about the component's implementation.

## Required files

Component tests live under `tests/BitBlazor.Test/`, organized by component or
form area. When writing tests for `MyComponent`, both files MUST exist in the
appropriate component directory:

- `MyComponentTest.Rendering.razor` MUST contain tests of generated markup,
  including relevant elements, attributes, classes, and accessible names and
  states.
- `MyComponentTest.Behaviors.cs` MUST contain tests of component behavior,
  including relevant interactions, state changes, bindings, and callbacks.

Create either file if it is missing, including when adding tests to an
existing component. Put each new test in the appropriate file. A behavior test
may assert resulting markup to verify an interaction; a rendering test may
set parameters to exercise markup. Do not invent tests for nonexistent
behavior or migrate unrelated existing tests solely to satisfy this layout.

## Test conventions

- Use xUnit and bUnit's `BunitContext`. For rendering tests, use a Razor test
  file with `@inherits BunitContext`, `Render(@<MyComponent ... />)`, and
  `MarkupMatches` where comparing relevant markup. See
  `tests/BitBlazor.Test/Components/Button/BitButtonTest.Rendering.razor`.
- For behavior tests, create and dispose a `BunitContext`, render the component
  with `ctx.Render<TComponent>(...)`, trigger the relevant event through the
  rendered element, and assert the observable result. See
  `tests/BitBlazor.Test/Components/Button/BitButtonTest.Behaviors.cs` and
  `tests/BitBlazor.Test/Form/Checkbox/BitCheckboxTest.Behaviors.cs`.
- Cover meaningful parameter combinations, event callbacks, custom classes,
  and attribute forwarding when relevant. Use focused cases that would fail
  if the requested behavior were broken.
- For forms, establish an actual invalid state using the relevant `EditContext`
  and validation messages before asserting feedback. Calling
  `NotifyValidationStateChanged()` alone does not create an error.
- Assert accessible names, states, and relationships that the component
  actually implements. Do not assume form bases expose invalid state or
  automatically associate validation messages.

## Verify

Run the smallest relevant test selection, broadening when warranted. For
example:

```powershell
dotnet test tests\BitBlazor.Test\BitBlazor.Test.csproj --filter "FullyQualifiedName~BitButtonTest"
```

The test project targets .NET 10; the library targets .NET 9. bUnit can verify
rendered markup and callbacks but cannot establish full keyboard, visual, or
assistive-technology behavior in a real browser. Perform appropriate
browser/manual checks when needed and report what was not verified.
