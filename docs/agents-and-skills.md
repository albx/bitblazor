# Repository guidance and skills

BitBlazor is an accessible, reusable Blazor component library styled with
Bootstrap Italia. Repository guidance is tool-neutral and does not require AI
assistance, a particular model, or delegated agents.

## Shared guidance

- [`AGENTS.md`](../AGENTS.md) is the repository entry point and links to the
  relevant contributor workflows.
- [Copilot instructions](../.github/copilot-instructions.md) provide a concise
  repository-wide entry point for Copilot.
- [Blazor instructions](../.github/instructions/blazor.instructions.md) apply
  to library Razor component files.
- [Accessibility instructions](../.github/instructions/a11y.instructions.md)
  provide a short project-wide checklist.
- Detailed component and accessibility references are maintained with their
  portable skills to avoid divergent copies.

## Portable skills

Skills are independent workflows. Load only the relevant skill and references;
SDD is never required for ordinary component, issue, or review work.

| Skill | Responsibility |
|---|---|
| [`blazor`](../.agents/skills/blazor/SKILL.md) | Author, extend, or review library components, tests, stories, and documentation. |
| [`bunit`](../.agents/skills/bunit/SKILL.md) | Write component rendering and behavior tests using bUnit. |
| [`blazingstory`](../.agents/skills/blazingstory/SKILL.md) | Write component stories using BlazingStory. |
| [`accessibility`](../.agents/skills/accessibility/SKILL.md) | Apply or review accessibility for components, stories, and applications. |
| [`issue-reader`](../.agents/skills/issue-reader/SKILL.md) | Read and search issues in the current repository. |
| [`issue-writer`](../.agents/skills/issue-writer/SKILL.md) | Check for duplicates and create an issue only after explicit user approval. |
| [`bitblazor-review`](../.agents/skills/bitblazor-review/SKILL.md) | Conduct read-only, evidence-based reviews, including approved specifications when present. |
| [`sdd-specify`](../.agents/skills/sdd-specify/SKILL.md) | Clarify scope and create an approved, traceable specification. |
| [`sdd-plan`](../.agents/skills/sdd-plan/SKILL.md) | Decompose approved requirements into an approved approach and dependent tasks. |
| [`sdd-implement`](../.agents/skills/sdd-implement/SKILL.md) | Execute ready, approved tasks and maintain traceability. |
| [`sdd-verify`](../.agents/skills/sdd-verify/SKILL.md) | Verify each criterion and record evidence, failures, and limitations. |
| [`sdd-update`](../.agents/skills/sdd-update/SKILL.md) | Reconcile changed decisions and invalidate affected approvals/evidence. |
| [`sdd-archive`](../.agents/skills/sdd-archive/SKILL.md) | Archive verified work with explicit approval and safe draft retirement. |

The shared SDD lifecycle contract and templates are maintained under
[`sdd-specify`](../.agents/skills/sdd-specify/). Change records live under
`specs/`; see [the SDD README](../specs/README.md).

## Discovery and manual loading

The skill files follow the
[Agent Skills `SKILL.md` format](https://agentskills.io/specification). Whether a
tool automatically discovers `AGENTS.md`, `.github/instructions/`, or
`.agents/skills/` depends on that tool and its configuration; do not assume
uniform loading. Check the setup documented for the tool in use. As a manual
fallback, open `AGENTS.md`, the applicable instruction file, and the relevant
skill's `SKILL.md` and linked references directly.

## Adding or changing guidance

Keep the root entry point and instructions concise. Put detailed rules in one
canonical reference and link to it from skills and instructions. Update this
index and contributor onboarding when skill responsibilities or paths change.
Check skill metadata, local links, and lifecycle safeguards when changing them;
report any tool-specific discovery or behavior that remains unverified.
