# BitBlazor component patterns

## Base classes and composition

Library components derive from `BitComponentBase` or a specialized base.
`BitComponentBase` provides `Id`, `CssClass`, `AdditionalAttributes`, and
`AddCustomCssClass()`. Use `BitFormComponentBase<T>` for form components and
`BitInputFieldBase<T>` for text-like input fields. See the existing components
under `src/BitBlazor/Components/` and `src/BitBlazor/Form/` for concrete patterns.

Keep non-trivial component logic in the `.razor.cs` partial class, with markup
in the `.razor` file. Document public parameters and apply `[EditorRequired]`
where the caller must supply a value. Forward `AdditionalAttributes` to the
appropriate element: in form components this may be the input rather than the
outer wrapper. Use native HTML and see the
[accessibility reference](../../accessibility/references/accessibility.md).

## Forms

`BitFormComponentBase<T>` supplies `Id`, `Value`, `ValueChanged`,
`ValueExpression`, `For`, `CurrentEditContext`, `AdditionalTextId`,
`AddValidationCssClass()`, and `RenderValidationMessage()`. Derived components
override `FieldIdPrefix` and `SupportedTypes`. For an actual composition, see
`src/BitBlazor/Form/Checkbox/BitCheckbox.razor` and its code-behind.

The base class does not expose `FieldId` or `IsInvalid`, and its validation
message rendering does not by itself establish an error association with the
input. Design and test accessible invalid-state and error relationships
explicitly; preserve any existing help-text association. Do not copy the
current markup as evidence that the desired accessibility behavior is present.

## CSS class composition

Use `CssClassBuilder` and add consumer classes with `AddCustomCssClass()` before
building the appropriate element's classes:

```csharp
var builder = new CssClassBuilder("btn")
    .Add("btn-sm", Size == Size.Small);
AddCustomCssClass(builder);
return builder.Build();
```

Prefer Bootstrap Italia classes and utilities. Use component-scoped CSS where
necessary rather than duplicating existing framework utilities.

## Render modes, performance, and JS interop

- Document which behaviors require an interactive render mode. Event handlers
  and JS interop do not execute in static SSR; component state need not be
  entirely stateless.
- Use `EventCallback` for component events. Consider `@key` for lists where
  stable element/component identity matters.
- Measure a rendering problem before overriding `ShouldRender`; an incorrect
  override can prevent required updates. Virtualization is generally a
  consuming-application decision.
- Prefer async `IJSRuntime` calls and collocated modules for component-specific
  JS. Follow `docs/adr/0001-collocated-js-modules-for-tooltip-and-popover.md`
  and the existing tooltip and popover implementations when applicable.
- DOM-dependent interop requires a rendered element and an interactive
  renderer. Initial DOM setup belongs in `OnAfterRenderAsync`; interop can also
  run in later event handlers when its prerequisites are met. Release module
  and instance resources and handle disposal during pending initialization.
