# Contributing to BitBlazor

Thank you for your interest in contributing to BitBlazor! We welcome contributions from the community to help improve and grow the project. Please follow the steps below to get started:

## 1. Fork the Repository
- Click the "Fork" button at the top right of the repository page to create your own copy.

## 2. Clone Your Fork
- Clone your forked repository to your local machine:
  ```pwsh
  git clone https://github.com/<your-username>/bitblazor.git
  ```

## 3. Create a Branch
- Create a new branch for your feature or bugfix:
  ```pwsh
  git checkout -b feature/your-feature-name
  ```

## 4. Set Up the Development Environment
- Ensure you have [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) installed.
- Open the solution file `BitBlazor.sln` in Visual Studio or your preferred IDE.
- Restore dependencies:
  ```pwsh
  dotnet restore
  ```

## 5. Make Your Changes
- Implement your feature, bugfix, or documentation update.
- Follow the existing code style and conventions.
- Add or update tests as needed in the `tests/BitBlazor.Test/` folder.

## Repository Guidance and Skills

Start with [`AGENTS.md`](AGENTS.md) for the repository map, contribution
expectations, and links to task-specific guidance. Copilot also has a concise
entry point in `.github/copilot-instructions.md`; the files under
`.github/instructions/` cover Blazor components and accessibility. Portable
workflows live under `.agents/skills/` in the
[Agent Skills format](https://agentskills.io/specification). For a component
change, use the `blazor` skill and its relevant references. Use the `bunit`
skill for component tests, `blazingstory` for component stories, and
`accessibility` when accessibility behavior is in scope. These skills are
optional and do not require an AI assistant.

Tool discovery and loading differ. Verify the setup documented by the tool
you use; if automatic discovery is unavailable or uncertain, open `AGENTS.md`,
the applicable instruction file, and the relevant skill's `SKILL.md` and
linked references directly. The repository does not require a particular
model or agent-delegation mechanism.

## Optional Spec-Driven Development

Contributors may use the repository-owned SDD skills under
`.agents/skills/sdd-*` to clarify, plan, implement, verify, update, and archive
a change. SDD is optional; ordinary contributions can follow the existing
workflow above without specification records or approval gates.

When SDD is selected, follow the shared lifecycle contract and templates in
`.agents/skills/sdd-specify/` and the naming and retention guidance in
[`specs/README.md`](specs/README.md). The user must explicitly approve the
current specification and implementation plan before implementation begins.
Material changes invalidate affected approvals and verification. When
approval state is unclear, stop and request approval again rather than infer
it. SDD workflows do not automatically commit, push, create issues, or mutate
pull requests.

Archiving is optional and requires completed required verification and the
user's explicit approval of both the self-contained summary and the exact
three working files to retire. The archive keeps a Markdown outcome summary;
full drafts are best-effort Git history and may not be recoverable, especially
when uncommitted. Do not treat Git history as a retention guarantee.

For code-review work, use the read-only `bitblazor-review` skill. A fresh
session may be used when independent review is desired, but the skill does not
enforce reviewer independence.

## 6. Run Tests
- Run all tests to ensure your changes do not break anything:
  ```pwsh
  dotnet test
  ```

## 7. Commit and Push
- Commit your changes with a clear message:
  ```pwsh
  git add .
  git commit -m "Describe your changes"
  git push origin feature/your-feature-name
  ```

## 8. Create a Pull Request
- Go to your fork on GitHub and click "Compare & pull request".
- Fill out the PR template, describing your changes and referencing any related issues.
- Submit the pull request to the `main` branch.

## 9. Review Process
- Your pull request will be reviewed by maintainers.
- You may be asked to make changes or provide additional information.
- Once approved, your changes will be merged.

## 10. Code of Conduct
- Please be respectful and follow the [Code of Conduct](CODE_OF_CONDUCT.md) when interacting with others.

## Additional Notes
- For major changes, please open an issue first to discuss what you would like to change.
- Make sure your code passes all checks and tests before submitting a PR.
- Documentation improvements are always welcome!

Thank you for contributing to BitBlazor!
