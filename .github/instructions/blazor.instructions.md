---
description: 'Concise Blazor component guidance for the BitBlazor UI library'
applyTo: 'src/BitBlazor/**/*.razor,src/BitBlazor/**/*.razor.cs,src/BitBlazor/**/*.razor.css'
---

## Project context

BitBlazor is an accessible, reusable Blazor component library styled with
Bootstrap Italia. These conventions apply to library components, not to
applications consuming the library.

## Component checklist

- Use the appropriate BitBlazor base class; do not inherit directly from
  `ComponentBase`. Keep non-trivial logic in the code-behind.
- Use semantic HTML and forward consumer attributes through
  `AdditionalAttributes`. Use `CssClassBuilder` and Bootstrap Italia classes.
- Use documented project enums and XML summaries for public component
  parameters. Preserve existing public API and behavior unless the task calls
  for a change.
- Ensure interactive controls have accessible names, correct states, and
  keyboard behavior. Prefer native elements. Keep focus visible and manage
  focus when dialogs or other interactions require it.
- Associate validation feedback with its input where applicable. Do not assume
  form base classes expose invalid state or error relationships without checking
  the actual API.
- Add or update relevant bUnit tests, stories, and documentation for component
  changes. Run the smallest relevant build and test commands.

Read the [Blazor skill](../../.agents/skills/blazor/SKILL.md) and its linked
references for implementation patterns. Use the canonical
[accessibility skill](../../.agents/skills/accessibility/SKILL.md) and
[accessibility reference](../../.agents/skills/accessibility/references/accessibility.md)
for detailed requirements and review practices.
