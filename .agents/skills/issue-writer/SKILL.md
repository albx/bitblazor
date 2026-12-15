---
name: issue-writer
description: "Draft and, only after explicit user approval, create a GitHub issue in the current repository. Use for bug reports, feature requests, or project tasks that the user asks to file."
compatibility: "Requires Git and GitHub CLI (gh) authenticated with write access to the current repository."
---

# Create GitHub issues safely

Only use when the user asks to create an issue. Issue creation is a remote
mutation and requires explicit confirmation after the duplicate check and a
preview of the exact title, body, labels, and repository.

## 1. Establish repository and access

Before any `gh` command, run `git remote get-url origin` and derive the
workspace's `owner/repo`. Pass `--repo owner/repo` to every subsequent command.
If there is no valid origin, stop instead of targeting another repository.
Check `gh auth status` when needed; never ask for or handle credentials.

## 2. Clarify and check for duplicates

Classify the request as a bug, feature, or task. Ask only for required details
that are missing: what is wrong and how to reproduce it; what feature is wanted
and its acceptance criteria; or what task and completion criteria are needed.

Search all issue states before drafting:

```sh
gh issue list --repo owner/repo --state all --search "<2-3 representative keywords>" --json number,title,state,url
```

Show plausible matches and ask whether to proceed as a new issue. Do not create
anything until the user resolves a possible duplicate. If there are no
plausible matches, continue to the confirmation step.

## 3. Preview and obtain explicit confirmation

Use `.github/ISSUE_TEMPLATE/bug_report.md` for bugs and
`.github/ISSUE_TEMPLATE/new-feature.md` for new features. For tasks or chores
without a matching template, draft a concise blank issue. A bug report needs a
description, reproduction steps, and expected behavior; include environment
details requested by the template when known. A feature issue needs a brief
description, requirements, and acceptance criteria. Draft concise,
specific requirements and observable acceptance criteria. Check labels with
`gh label list --repo owner/repo`; do not assume a suggested label exists.

Show the exact repository, title, body, and labels to the user. Ask for explicit
confirmation to create this issue. A general request to help, a duplicate-check
answer, or approval of a draft is not approval to submit unless the user
explicitly confirms creation. If the user declines or scope changes, do not
submit; revise and obtain fresh confirmation.

## 4. Create only the approved issue

After explicit confirmation, run `gh issue create` with the approved title,
body, verified labels, and `--repo owner/repo`. Prefer a temporary body file
when multiline quoting is error-prone. Do not add unapproved content or perform
additional remote mutations. Report the resulting issue URL and any command
failure accurately.

Never create an issue without the duplicate check and explicit confirmation.
This skill does not implement the issue or grant approval for other remote
actions.
