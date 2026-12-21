---
name: blazor
description: "Author, extend, or review BitBlazor library components, including Razor markup, parameters, accessibility behavior, bUnit tests, stories, and documentation. Use for work on the BitBlazor component library, not for building an application that consumes it."
compatibility: "BitBlazor targets .NET 9+ and uses Bootstrap Italia for styling."
---

# BitBlazor component workflow

BitBlazor is an accessible, reusable Blazor UI library styled with Bootstrap
Italia. Apply this skill to component-library work; use the accessibility
skill as well when accessibility is a focus. SDD is optional: this workflow
works directly from the user's task or an issue.

## Before editing

1. Establish the requested scope and acceptance criteria. If the task is
   ambiguous, ask focused questions rather than inventing behavior.
2. Inspect relevant components, base classes, tests, stories, and docs for
   existing patterns. For an issue number, use the `issue-reader` skill only
   when issue context is requested or needed to resolve requirements.
3. Read the relevant references below. Do not load unrelated material.

## Implement and review

- Choose `BitComponentBase`, `BitFormComponentBase<T>`, or
  `BitInputFieldBase<T>` as appropriate; never inherit directly from
  `ComponentBase`.
- Keep markup in `.razor` and non-trivial logic and parameters in `.razor.cs`.
  Document public parameters and use project enums rather than raw strings.
- Use `CssClassBuilder`, add consumer classes with `AddCustomCssClass()`
  before `Build()`, use Bootstrap Italia classes, and forward
  `AdditionalAttributes` where appropriate.
- Prefer native semantic HTML. Ensure interactive controls expose their name
  and state, support the expected keyboard behavior, and preserve visible
  focus. Check labels, error relationships, focus behavior, and live status
  updates where applicable; do not assume the base class supplies behavior
  that is not present in the source.
- Keep changes within the requested scope. Add or update relevant component
  tests, story coverage, and component documentation.
- Report findings with file and line evidence for review-only requests. Do not
  change files during a review-only task.

## References

- [Component patterns](references/patterns.md) — base classes, parameters,
  CSS composition, render modes, and JS interop
- [Anti-patterns](references/anti-patterns.md) — common implementation errors
- [bUnit skill](../bunit/SKILL.md) — required component test layout and conventions
- [BlazingStory skill](../blazingstory/SKILL.md) — component story conventions
- [Documentation template](references/docs-template.md)
- [Accessibility skill](../accessibility/SKILL.md) and its canonical
  [accessibility reference](../accessibility/references/accessibility.md)

## Verify

Run the smallest relevant build and test commands, then check the rendered
behavior and changed accessibility attributes as appropriate. For a component
change, normally verify the library build and its targeted bUnit tests. State
any browser, keyboard, screen-reader, or render-mode checks that were not run.
