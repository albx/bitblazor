---
name: accessibility
description: "Apply or review WCAG 2.2 AA accessibility guidance for BitBlazor components, stories, and applications. Use for semantic markup, keyboard and focus behavior, accessible names and states, validation, perceptible content, and accessibility reviews."
---

# Accessibility

BitBlazor is a library of accessible, reusable Blazor components styled with
Bootstrap Italia. Read [accessibility.md](references/accessibility.md) for
the applicable guidance, review checks, and distinction between library and
host-application responsibilities.

1. Establish the requested scope and whether it is a component, story, or page.
2. Inspect applicable semantics, interactions, focus, forms, and presentation
   against the reference and the relevant WCAG and ARIA patterns.
3. Use native HTML where possible; preserve accessible names, states, keyboard
   behavior, and consumer-provided attributes.
4. Verify behavior using appropriate automated checks, browser and keyboard
   testing, and assistive technology where practical. Report what was not tested.
5. For a review request, report evidence and impact without modifying files.
   For an implementation request, follow the applicable component guidance and
   verify changed behavior.

No checklist or component alone proves page-level or legal compliance.
