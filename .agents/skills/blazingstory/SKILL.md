---
name: blazingstory
description: "Write or update BitBlazor component stories using BlazingStory, including controls, variants, interactive examples, and form state."
---

# Write component stories with BlazingStory

Use this skill when writing or updating BitBlazor stories. Inspect the
component's parameters, behavior, and nearby stories first. Use the
[accessibility skill](../accessibility/SKILL.md) when accessibility behavior is
in scope.

## Location and structure

Every component must have a corresponding story file under
`stories/BitBlazor.Stories/Components/Stories/<Namespace>/BitXxx.stories.razor`.
The folder and `[Stories(...)]` path follow the component namespace segment:
for example, `Components/BitButton` or `Form/BitCheckbox`. Utilities use
`Utilities/`. Use `<Stories TComponent="BitXxx">` to group the component's
stories.

Include a `Default` story with `@attributes="context.Args"` on the component
so the controls panel can supply its parameters. Declare `<ArgType>` controls
for enum or selectable parameters, and use `<Arguments>` and `<Arg>` for
appropriate initial values. Set `DefaultValue` on an `<ArgType>` when a
specific initial control value is appropriate.

For example, following `BitButton.stories.razor`:

```razor
@attribute [Stories("Components/BitButton")]

<Stories TComponent="BitButton">
    <ArgType For="_ => _.Color" Control="ControlType.Select" />
    <ArgType For="_ => _.Size" Control="ControlType.Select" DefaultValue="Size.Default" />

    <Story Name="Default">
        <Arguments>
            <Arg For="_ => _.Color" Value="Color.Primary" />
        </Arguments>
        <Template>
            <div class="py-2 px-2">
                <BitButton @attributes="context.Args">Default</BitButton>
            </div>
        </Template>
    </Story>
</Stories>
```

## Coverage and interactions

- Add clearly named stories for meaningful supported states and variants,
  such as sizes, colors, disabled states, icons, or validation. Do not invent
  parameters or variants absent from the component.
- Provide consistent preview padding, normally `py-2 px-2`, unless the
  example needs a different layout.
- Supply bound state for interactive and form components. Use an `EditForm`
  when demonstrating form submission or `EditContext` validation; simple
  standalone interactions need not require one. Keep state for distinct
  examples independent where their interactions could otherwise interfere.
- Make examples usable and understandable: use semantic controls, accessible
  names, labels, and appropriate grouping. Model actual component behavior
  rather than implying accessibility or functionality that is not present.
- Refer to existing examples:
  `stories/BitBlazor.Stories/Components/Stories/Components/BitButton.stories.razor`,
  `stories/BitBlazor.Stories/Components/Stories/Components/BitModal.stories.razor`,
  and `stories/BitBlazor.Stories/Components/Stories/Form/BitCheckbox.stories.razor`.

## Verify

Build the stories project with the installed .NET SDK:

```powershell
dotnet build stories\BitBlazor.Stories\BitBlazor.Stories.csproj
```

When feasible, run the project and open the story:

```powershell
dotnet run --project stories\BitBlazor.Stories\BitBlazor.Stories.csproj
```

Check discovery, controls, variants, and interactions in the browser. Check
keyboard, focus, and other relevant accessibility behavior in context. State
which browser, keyboard, and assistive-technology checks were not performed;
a successful build alone does not verify them.
