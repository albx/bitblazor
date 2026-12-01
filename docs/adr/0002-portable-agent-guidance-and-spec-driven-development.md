# ADR 0002 — Portable agent guidance and optional spec-driven development

- **Status**: Accepted
- **Date**: 2026-11-30
- **Scope**: Repository instructions, skills, custom agents, contributor documentation, and spec-driven change records
- **Amendment**: Accessibility guidance lives in a dedicated portable skill,
  rather than under the Blazor skill, so it can also support non-component work.

## Context and problem space

BitBlazor is an open-source library of accessible, reusable Blazor components
styled with Bootstrap Italia. Contributors use different development tools and
may choose whether to use AI assistance.

The repository currently has three skills, two instruction files, and four
Copilot-specific custom agents. Guidance is repeated across these files; the
agents pin models and sometimes require unrelated references or issue workflows.
The accessibility instructions are comprehensive but long enough to make
always-loaded context costly. There is no shared `AGENTS.md` or repository-owned
spec-driven development (SDD) workflow.

We need a starting point for agentic contributions that provides project context
and reliable workflows without tying contributors to one assistant, model, or
specification framework. Accessibility and existing contribution practices
remain important regardless of the tool or workflow used.

### Decision drivers

- Make it easy for contributors to start with their preferred tool.
- Keep always-loaded project guidance short and relevant.
- Retain detailed component and accessibility guidance without duplicating it.
- Make SDD available, but not mandatory.
- Preserve useful architectural and review responsibilities without requiring
  tool-specific agents.
- Keep completed change records useful without accumulating full working drafts.

## Options considered

### Project context and technical guidance

1. **Instructions only**: keep tool-specific instructions as the primary source.
   This avoids a new file, but makes discovery less portable.
2. **Description and links only**: minimize startup context, but require further
   reading before an agent learns basic project expectations.
3. **Short `AGENTS.md` and concise instructions, backed by references**
   (**chosen**): provide enough context to start while loading detailed guidance
   only when relevant. The concise files and references must be kept consistent.
4. **Detailed always-loaded instructions**: reduce follow-up reads but increase
   context cost, duplication, and the risk of stale examples.

### Reusable workflows and agents

1. **Keep the four agents**: preserve Copilot role selection, at the cost of
   tool-specific maintenance and duplicated workflows.
2. **Keep a reviewer agent only**: retain a convenient separate review role, but
   leave a tool-specific entry point to maintain.
3. **Use portable skills instead of repository custom agents** (**chosen**):
   retain focused workflows and remove model pins and mandatory delegation.
   A skill alone does not provide an independent review context; a contributor
   can use a fresh session when independence is desired.

### Spec-driven workflow and retention

1. **Adopt an external SDD framework**: use an established implementation, but
   add a framework dependency and constrain the repository's workflow.
2. **Create repository-owned skills** (**chosen**): define a portable,
   optional workflow and its artifacts explicitly, at the cost of maintaining it.
3. **Archive full drafts**: retain complete records, but grow the repository
   with all working artifacts.
4. **Archive self-contained summaries** (**chosen**): keep the final rationale
   and outcome accessible while retiring working drafts. Full drafts are only
   best-effort Git history and may not remain recoverable.

## Decision

### Project guidance and references

Add a short root `AGENTS.md` as the shared project entry point. It describes
BitBlazor at a high level, maps the repository, states essential contribution
expectations, and points to relevant skills, technical references, and
contributor documentation.

Keep the existing instruction files, but shorten them. Each instruction file and
`AGENTS.md` must include a high-level project description. Instructions contain
a small scope-appropriate checklist and links, not extensive technical examples.
Accessibility expectations remain explicit, including semantic controls,
keyboard and focus behavior, accessible names and states, validation feedback,
and perceptible content.

Keep detailed component guidance in `.agents\skills\blazor\references` and
the canonical accessibility reference in
`.agents\skills\accessibility\references`. The portable `accessibility` skill
supports component, story, and application accessibility work. Skills and
instructions link to these canonical references rather than maintaining
independent copies.
Review existing examples and conflicting claims during migration; distinguish
library responsibilities from those of consuming applications.

Use portable Markdown and the [Agent Skills specification](https://agentskills.io/specification)
for reusable skills. Automatic discovery and invocation differ between tools:
document verified setup and a manual fallback rather than assuming that every
tool loads `AGENTS.md`, `.github\instructions`, or `.agents\skills` identically.
Do not require a particular model or mandatory agent delegation.

### Skills and existing agents

Retain and simplify the existing `blazor`, `issue-reader`, and `issue-writer`
skills, and add the `accessibility` skill. Component authoring, review, and
issue workflows must remain usable without SDD. Issue lookup is optional; issue
creation includes duplicate checking and explicit user confirmation before a
remote mutation.

Add a portable `bitblazor-review` skill. It reviews a requested scope against
relevant project and accessibility references, reports evidence and limitations,
and checks an approved specification when one exists. Review is read-only and
does not automatically start implementation.

After their useful responsibilities have been preserved in skills, remove the
four repository custom agents: `developer`, `software-architect`,
`code-reviewer`, and `projectmanager`. The architecture and requirements work
they provided becomes available through the SDD skills; standalone workflows
remain available through the domain, issue, and review skills.

### Optional spec-driven development

Provide six repository-owned skills, without requiring OpenSpec or another SDD
framework:

| Skill | Responsibility |
| --- | --- |
| `sdd-specify` | Clarify the change and define scope, requirements, and observable acceptance criteria. |
| `sdd-plan` | Turn an approved specification into an implementation plan and dependency-aware tasks. |
| `sdd-implement` | Execute approved tasks and keep progress traceable to requirements. |
| `sdd-verify` | Check delivered behavior against acceptance criteria and record evidence and limitations. |
| `sdd-update` | Reconcile specification, plan, and tasks when decisions or requirements change. |
| `sdd-archive` | Produce an approved completion summary and safely retire working drafts. |

SDD is optional for every contribution. When selected, the user must approve
the specification and implementation plan before implementation. Material
changes invalidate affected approvals and verification. Skills must be able to
resume existing work without overwriting it, make failed or unverified criteria
visible, and avoid automatic commits, pushes, issue creation, or PR mutations.

An active change has this layout:

```text
specs\<change>\spec.md
specs\<change>\plan.md
specs\<change>\tasks.md
```

Use a stable, collision-checked change name; reserve `archive` for archived
records. A shared lifecycle contract and templates are maintained under
`sdd-specify` and referenced by the other SDD skills. Requirement identifiers,
approval status, task dependencies, and verification evidence provide traceability.
Existing ADRs remain independent of change-specific SDD records.

### Archive policy

After verification and explicit user approval, a change may be archived before
or after merge. The permanent record is a self-contained Markdown summary at
`specs\archive\<year>\<change>.md`, organized by archival year. Folder
navigation and search replace a central index.

The summary records the final scope and substantive requirements, important
decisions and deviations, outcome, verification evidence and limitations, merge
state, and relevant links when available. It must stand alone without a Git
commit or external link.

Before retiring drafts, the archive workflow must check verification and
destination collisions, show the summary and exact files to be retired, obtain
explicit approval, and write and read back the summary. Failed or missing
required verification blocks archiving. Only the approved
`spec.md`, `plan.md`, and `tasks.md` are retired; unrelated files are preserved.
Partial failures must be reported. Warn when uncommitted drafts may have no
recoverable Git version.

Full drafts are best-effort Git history, not a retention guarantee: uncommitted
drafts, squash merges, and branch deletion can make them unrecoverable. Archive
records are not automatically deleted. Year folders improve navigation, not
bounded repository size; any future retention policy requires a separate
maintainer decision.

## Consequences

### Benefits

- Contributors can use ordinary development or opt into structured SDD,
  independently of their assistant.
- Short entry-point instructions provide project context without loading the
  entire accessibility and component reference for every task.
- Shared references reduce duplicated rules and make updates easier to maintain.
- Skills preserve useful roles without pinned models or required subagents.
- Approved plans, traceable requirements, and verification evidence improve
  continuity across sessions.
- Compact summaries retain the important outcome and rationale in the repository.

### Costs and risks

- Skill discovery and instruction precedence are tool-dependent; onboarding must
  explain verified setup and manual loading.
- Contributors must maintain the skills, shared references, and SDD templates.
- Summary archives do not preserve full drafts. Information omitted from the
  summary may be unrecoverable.
- Removing custom agents removes Copilot-specific role selectors. A fresh
  session can provide separation, but the review skill does not enforce it.
- Optional SDD means some changes will not have specification records; normal
  contribution and review expectations still apply.

## Implementation starting point

1. Add `AGENTS.md`, consolidate detailed references, and shorten the instruction
   files without weakening essential accessibility guidance.
2. Refactor the existing skills and establish the shared SDD contract,
   templates, approval rules, and `specs` documentation.
3. Add the six SDD skills and portable review skill; then remove the four
   custom agents after migrating their useful responsibilities.
4. Update contributor onboarding and verify links, metadata, discovery guidance,
   standalone workflows, approval gates, resume/update behavior, and archive
   safety including collisions and partial failures.

This decision concerns repository guidance and workflows, not changes to
BitBlazor runtime behavior. The concrete implementation may refine file contents
and tool setup without changing the decisions above.
