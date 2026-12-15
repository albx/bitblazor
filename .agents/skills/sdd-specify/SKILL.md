---
name: sdd-specify
description: "Clarify a proposed BitBlazor change and create or update its optional specification with traceable requirements and observable acceptance criteria. Use when the user chooses spec-driven development; do not make SDD mandatory."
---

# Specify a change

This skill starts or clarifies an optional, repository-owned SDD change. It
does not approve its own work or begin implementation. Read the shared
[lifecycle contract](references/lifecycle.md) and use the
[specification template](assets/spec-template.md).

1. Establish the user's requested scope, constraints, and desired outcome.
   Ask focused questions for material ambiguity. Separate in-scope,
   out-of-scope, assumptions, and constraints; do not turn guesses into
   requirements.
2. Select a stable lowercase, hyphen-separated change name. Check
   `specs\<change>` and `specs\archive` for collisions first. `archive` is
   reserved. If a record exists, inspect and resume it without replacing it;
   ask before reconciling materially different work.
3. Write at least one substantive, uniquely identified requirement
   (`REQ-001`, ...) and one observable, testable acceptance criterion
   (`AC-001`, ...). Cover each requirement with one or more criteria and link
   each criterion to its requirement. Keep criteria within the agreed scope.
   Do not present an empty or vague draft as ready for approval.
4. Create `specs\<change>\spec.md` from the template with approval pending.
   Show the complete specification and request explicit user approval of its
   current contents. Record approval only after it is given; do not infer
   approval from the task request, a plan, or an existing file.
5. If the user declines or leaves material questions unresolved, preserve the
   draft, record its state accurately, and stop before planning or implementing.

Do not silently rewrite an existing specification, approve it yourself, or
perform commits, pushes, issue creation, or PR mutations.
