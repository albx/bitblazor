---
name: accessibility
description: "Apply or review WCAG 2.2 AA accessibility guidance for BitBlazor components, stories, and applications. Use for semantic markup, keyboard and focus behavior, names and states, validation, perceptible content, or accessibility reviews."
---

# Accessibility

BitBlazor is an accessible, reusable Blazor component library styled with
Bootstrap Italia. Read [the canonical accessibility reference](references/accessibility.md)
for applicable requirements, exceptions, review checks, and the distinction
between library and host-application responsibilities.

1. Identify whether the requested scope is a library component, story, sample,
   or consuming application, and what behavior the code controls.
2. Check applicable semantics, accessible names and states, keyboard behavior,
   focus, forms, dynamic announcements, media, and visual presentation against
   the reference and the relevant WCAG/ARIA pattern.
3. Prefer native HTML and preserve consumer-provided attributes. Do not infer
   behavior from a source pattern alone; inspect and test the actual component.
4. For reviews, report evidence, impact, applicable criteria, and limitations
   without editing files. Automated scans identify candidates, not proof.
5. For implementation requests, change only the requested scope and verify
   behavior using appropriate automated checks, browser and keyboard testing,
   and assistive technology where practical. State what was not tested.

A checklist or component alone cannot establish page-level or legal
conformance. This skill is independent of the optional SDD workflow.
