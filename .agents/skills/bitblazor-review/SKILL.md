---
name: bitblazor-review
description: "Perform a read-only, evidence-based review of BitBlazor components, changes, tests, stories, documentation, and accessibility. Use when asked to review code or an approved specification; never implement findings automatically."
---

# Review BitBlazor changes

This is a read-only review workflow. It does not create an issue, change files,
or begin implementation. A contributor may use a fresh session for independent
review, but this skill does not claim to enforce reviewer independence.

## Review process

1. Establish the exact requested scope and review only relevant files and
   behavior. For a diff, distinguish changed code from necessary nearby context.
2. Read the applicable project guidance and references:
   - Components: [Blazor skill](../blazor/SKILL.md) and its relevant references.
   - Accessibility: [accessibility skill](../accessibility/SKILL.md) and its
     canonical [accessibility reference](../accessibility/references/accessibility.md).
   - Issue requirements: [issue-reader](../issue-reader/SKILL.md) only when
     the user supplies or requests issue context.
3. If the user identifies a change-specific specification, inspect its
   `spec.md`, `plan.md`, and `tasks.md`, and verify that the approval and
   verification records explicitly cover the content being reviewed. Treat
   missing, changed, or ambiguous approval as unapproved; do not infer approval
   from file presence or from an issue. Compare delivered behavior against
   observable acceptance criteria when an approved specification exists.
4. Report only actionable findings supported by source evidence. Include
   severity, file and line, impact, and the applicable project rule or
   accessibility criterion. Do not report style preferences as defects.
5. State important areas not inspected and checks not run. Automated searches
   are evidence leads, not proof; do not claim browser, keyboard, or
   assistive-technology behavior was verified unless it was.

## Output

Start with a short overall assessment, followed by findings ordered by impact.
For each finding, include a precise location, the observed behavior, why it
matters, and a concise recommendation. If no actionable findings are
substantiated, say so and identify meaningful verification limits.

Stop after the review. Do not edit files or automatically hand findings to an
implementation workflow.
