# BitBlazor anti-patterns

| Anti-pattern | Better approach |
|---|---|
| Inheriting `ComponentBase` directly for a library component | Use `BitComponentBase` or the appropriate specialized base to retain shared parameters and behavior. |
| Hand-building component CSS class strings | Use `CssClassBuilder` and call `AddCustomCssClass()` for the appropriate element before `Build()`. |
| Using raw strings for existing color or size tokens | Use the applicable project enum; do not assume every component has the same enum or parameters. |
| Omitting XML summaries or required-parameter annotations | Document public parameters and use `[EditorRequired]` when a caller must provide one. |
| Dropping consumer attributes | Forward `AdditionalAttributes` to the appropriate element; that may be a form input rather than the outer wrapper. |
| Assuming the form base exposes `IsInvalid` or links validation errors | Inspect the actual base/component APIs and implement and test the required state and error associations. See [patterns.md](patterns.md) and the [accessibility reference](../../accessibility/references/accessibility.md). |
| Using a non-semantic interactive element or inaccessible focus treatment | Prefer native controls and apply the relevant keyboard, focus, naming, and state guidance in the accessibility reference. |
| Suppressing renders without measuring or checking updates | Optimize only when justified; test that changing parameters and state still render. |
| Accessing DOM elements during prerender or before they exist | Perform DOM-dependent setup after interactive rendering and dispose JS resources appropriately. Later event handlers may also call JS. |
| Keeping non-trivial component state and logic in markup | Place it in the partial code-behind; keep trivial render helpers in markup when appropriate. |
