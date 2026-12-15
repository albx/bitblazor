---
name: issue-reader
description: "Read, search, list, and summarize GitHub issues in the current repository using gh. Use when the user asks for issue context or issue lookup; this read-only skill does not create, edit, or close issues."
compatibility: "Requires Git and GitHub CLI (gh) authenticated with access to the current repository."
---

# Read GitHub issues

Use this skill only when issue context is requested or useful for the task.
Issue lookup is optional; do not search issues for unrelated work or treat an
issue as approved implementation scope without checking the user's request.

## Select repository

Detect the current workspace's `origin` before running `gh`:

```sh
git remote get-url origin
```

Convert the returned HTTPS or SSH origin to `owner/repo`, then pass it using
`--repo owner/repo` to every GitHub CLI command. If there is no usable origin,
stop and explain that issue lookup needs a repository context. Do not silently
query another repository.

Check `gh auth status` if the command reports an authentication problem; tell
the user how to authenticate rather than requesting or handling credentials.

## Retrieve

- For a number, run `gh issue view <number> --repo owner/repo`.
- For a topic, search all states with
  `gh issue list --repo owner/repo --state all --search "<keywords>"`.
- For an overview, list with `gh issue list --repo owner/repo`.
- Use `--json` for structured output when it helps; request only needed fields.

Summarize relevant issue numbers, titles, states, labels, URLs, requirements,
and acceptance criteria. Mention if no match was found. Distinguish issue
statements from the user's currently approved scope.

This skill is read-only. Do not create, edit, comment on, close, or otherwise
mutate a remote issue.
