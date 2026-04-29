# Claude + GitHub: Superpowers Research

A survey of the ways Claude integrates with GitHub today, spanning the official
Anthropic tooling, the GitHub MCP server, and the community "Superpowers"
plugin ecosystem.

## 1. Claude Code GitHub Action (`anthropics/claude-code-action`)

The official GitHub Action that brings Claude into pull requests and issues.

- **Trigger surfaces.** Activates on `@claude` mentions in PR/issue comments,
  on issue assignments, and on explicit prompts inside other workflows. The
  action auto-detects whether to run in interactive (responding to a human)
  or automation (cron/CI-driven) mode.
- **Unified configuration (v1).** All prompts flow through a single `prompt`
  input; all CLI options flow through `claude_args`, mirroring the Claude
  Code SDK exactly. This replaces the v0 grab-bag of inputs.
- **Runner-side execution.** The action runs on your own GitHub runner.
  Anthropic API calls go to whichever provider you configure (Anthropic API,
  Bedrock, or Vertex), so code never leaves your infrastructure
  unintentionally.
- **Setup.** `claude` -> `/install-github-app` walks you through the GitHub
  App install and the required `ANTHROPIC_API_KEY` secret.
- **Built-in automation patterns.**
  - *Documentation Sync* - keep docs aligned with code changes.
  - *Security-Focused Reviews* - OWASP-aligned analysis on every PR.
  - *Progress Tracking* - the action posts a sticky comment that updates
    as Claude works.

A sibling action, `anthropics/claude-code-security-review`, layers a focused
security audit on top of the same primitives.

## 2. GitHub MCP Server (`github/github-mcp-server`)

GitHub's official Model Context Protocol server. This is the bridge that
gives Claude (and any other MCP-aware client) typed tool access to a real
GitHub account.

- **Two deployment modes.**
  - *Remote* - hosted by GitHub, zero local setup, OAuth-based.
  - *Local* - Docker image or Go binary, full env control, useful for
    enterprise / self-hosted GHES.
- **Default toolsets.** Issues, pull requests, repository browsing, code
  search, commits, branches, releases, labels, and the authenticated user.
- **PR review tooling specifically.** Read diffs and changed files, submit
  reviews, add review comments, reply to review-comment threads, resolve /
  unresolve review threads, and check whether every thread on a PR is
  resolved - all callable as discrete tools rather than as raw API calls.
- **Why it matters for Claude.** With this server attached, Claude Code can
  triage issues, open PRs, push commits, request Copilot review, merge, and
  enable auto-merge from inside a normal coding session, without shelling
  out to `gh`.

## 3. Superpowers (`obra/superpowers`)

Community plugin (MIT-licensed, by Jesse Vincent) that landed in the
official Anthropic Claude Code plugin marketplace on 2026-01-15. It is not
a GitHub integration per se, but it materially changes how Claude *uses*
GitHub.

- **Methodology.** Forces Claude through a five-phase loop -
  *clarify -> design -> plan -> code -> verify* - instead of jumping
  straight to codegen. Reported effects: ~40% lift in first-attempt
  quality, ~30% drop in token spend, because the clarify phase catches
  misreads before any expensive generation runs.
- **Skill library.** Composable skills for TDD, systematic debugging,
  brainstorming, subagent-driven development with built-in review, and
  authoring new skills.
- **`using-git-worktrees` skill.** After a design is approved, Superpowers
  spawns an isolated git worktree on a fresh branch, runs project setup,
  and verifies a clean test baseline before any code is written. This is
  the piece that touches GitHub workflow most directly: it keeps work
  isolated per task, which maps cleanly onto a one-branch-per-PR habit.
- **Ecosystem.** `obra/superpowers-marketplace` curates plugins,
  `obra/superpowers-lab` ships experimental skills, and
  `obra/superpowers-developing-for-claude-code` is the meta-toolkit for
  authoring new Superpowers skills.

## 4. How the pieces compose

A realistic "Claude + GitHub" stack in 2026 typically layers:

1. **Claude Code CLI** as the local driver.
2. **GitHub MCP Server** attached so Claude can manipulate issues/PRs as
   first-class tools.
3. **Superpowers plugin** (or a curated subset of its skills) to enforce
   discipline and worktree isolation per task.
4. **`claude-code-action`** wired up in the repo so the same Claude can be
   summoned via `@claude` from any PR or issue, and so scheduled
   automations (doc sync, security review) run on their own.

The net effect: a single agent that can be invoked locally or remotely,
keeps work isolated per branch, follows a clarify-first workflow, and
treats GitHub as a tool surface rather than as a thing to be scraped.

## Sources

- [anthropics/claude-code-action](https://github.com/anthropics/claude-code-action)
- [claude-code-action usage docs](https://github.com/anthropics/claude-code-action/blob/main/docs/usage.md)
- [claude-code-action setup docs](https://github.com/anthropics/claude-code-action/blob/main/docs/setup.md)
- [anthropics/claude-code-security-review](https://github.com/anthropics/claude-code-security-review)
- [github/github-mcp-server](https://github.com/github/github-mcp-server)
- [obra/superpowers](https://github.com/obra/superpowers)
- [obra/superpowers-marketplace](https://github.com/obra/superpowers-marketplace)
- [obra/superpowers-lab](https://github.com/obra/superpowers-lab)
- [Superpowers - Claude Plugin (Anthropic)](https://claude.com/plugins/superpowers)
- [Superpowers for Claude Code: Complete Guide 2026](https://www.pasqualepillitteri.it/en/news/215/superpowers-claude-code-complete-guide)
