---
description: Review the current branch and prepare a pull request into main (title, description, push)
argument-hint: [optional extra context for the description]
allowed-tools: Bash(git status:*), Bash(git log:*), Bash(git diff:*), Bash(git push:*), Bash(git branch:*), Bash(gh pr:*)
---

Prepare a pull request for the current branch. Extra context from the user: $ARGUMENTS

1. Run `git status`. If there are uncommitted changes, stop and tell the user. Do not commit for them.
2. Run `git log main..HEAD --oneline` and `git diff main...HEAD --stat` and read the diff to understand the change as a whole.
3. If the branch changes code (not only `.md` files), delegate to the `code-reviewer` agent first. Report its "Must fix" items and stop if there are any.
4. Run `dotnet build SmtOrders.slnx` and `dotnet test`. Stop and report failures.
5. Write the PR:
   - **Title**: Conventional Commit style (`feat:`, `fix:`, `chore:`, `test:`, `docs:`), under 70 characters, describing the whole branch rather than the last commit.
   - **Description**: a short "Summary" (2-4 bullets on what and why) and a "Test plan" checklist. End with the line `🤖 Generated with [Claude Code](https://claude.com/claude-code)`.
6. Show the title and description to the user and ask for confirmation before pushing.
7. After confirmation: `git push -u origin <branch>`. Then, if `gh` is installed, run `gh pr create --base main` with the title and description. If it is not installed, print the GitHub compare URL (`https://github.com/GeorgiosDimopoulos/SmtOrders/pull/new/<branch>`) with the title and description ready to paste.

Never merge the PR, never force-push, and never push to `main`.
