# BitBlazor contributor guidance

BitBlazor is an accessible, reusable Blazor UI component library styled with
Bootstrap Italia. It targets .NET 9+ and contains the library, tests, stories,
and component documentation.

## Repository map

- `src/BitBlazor/` — component library
- `tests/BitBlazor.Test/` — bUnit and xUnit tests
- `stories/BitBlazor.Stories/` — component stories
- `docs/` — component documentation and architecture decision records
- `.agents/skills/` — portable, task-focused contributor workflows
- `.github/instructions/` — concise, path-scoped coding and accessibility guidance
- `specs/` — optional, approved spec-driven change records

## Contribution essentials

- Follow the existing component patterns and Bootstrap Italia styling; do not
  change library runtime behavior without a task that calls for it.
- Accessibility is a first-class component requirement. Use semantic controls,
  preserve accessible names and states, support keyboard interaction and
  appropriate focus behavior, and provide understandable validation feedback.
  Evaluate page-level responsibilities in the host, story, or sample context.
- Run the relevant tests and checks for changes, and report behavior that was
  not verified.
- Spec-driven development is optional. When selected, use the SDD skills and
  require explicit approval of the specification and plan before implementation.
  Do not overwrite or archive existing change records without the required
  review and approval.

## Guidance and workflows

- For Blazor component authoring, read
  [the Blazor skill](.agents/skills/blazor/SKILL.md) and its references.
- For writing or updating component tests, use
  [the bUnit skill](.agents/skills/bunit/SKILL.md).
- For writing or updating component stories, use
  [the BlazingStory skill](.agents/skills/blazingstory/SKILL.md).
- For accessibility work or reviews, read
  [the accessibility skill](.agents/skills/accessibility/SKILL.md) and its
  canonical [accessibility reference](.agents/skills/accessibility/references/accessibility.md).
- For GitHub issue lookup or creation, use the focused
  [issue-reader](.agents/skills/issue-reader/SKILL.md) and
  [issue-writer](.agents/skills/issue-writer/SKILL.md) skills. Remote issue
  creation requires explicit user confirmation.
- For a read-only review, use
  [bitblazor-review](.agents/skills/bitblazor-review/SKILL.md).
- For optional spec-driven work, begin with
  [sdd-specify](.agents/skills/sdd-specify/SKILL.md); its shared contract and
  templates are the source of truth for the lifecycle.
- Read [contributor setup and workflow](CONTRIBUTING.md) and
  [the repository documentation](docs/README.md) for additional context.

Tooling differs in how it discovers repository guidance. Check the setup
documented by the tool in use; when automatic discovery is unavailable or
uncertain, open the relevant `SKILL.md` and instruction files directly. These
files do not require a particular assistant, model, or delegation mechanism.
