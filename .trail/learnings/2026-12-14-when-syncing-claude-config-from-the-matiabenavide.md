---
title: "When syncing Claude config from the shared skills template repo, merge by hand and keep the project's own CLAUDE.md and trail hook"
author: Matiabenavide
date: 2026-12-14
branch: chore/update-claude-skills-env
cost: { minutes: 1, tokens: 40117 }
id: l-a8ff9e62
scope: repo
status: active
src: agent
touches:
  - TheLastEngineer/CLAUDE.md
---

## Decided
Updates from the shared template repo (github.com/matiasbenavide/claude_unity_skills_env) are applied by diffing it against the project and copying only what changed upstream. Template-only files (skills, rules, agents, commands) are copied as-is; project-filled files get just the new lines merged in.

## Tried and ruled out
- Copying the whole template `.claude/` and `CLAUDE.md` over the project: that would wipe the stack info `/init-unity` filled in and drop the trail hook.

## Watch out
- `CLAUDE.md` in the template is all `<!-- team: -->` placeholders; never overwrite the project's filled copy.
- The project's `.claude/settings.json` has a SessionStart hook for trail that the template lacks; keep it.
- `.claude/launch.json` and `.claude/settings.local.json` exist only in the project.

In the code: compare with `diff -rq <clone>/.claude .claude` and `diff -u <clone>/CLAUDE.md CLAUDE.md`. Synced to template commit 680c8e6 (AskUserQuestion rule) on branch chore/update-claude-skills-env.
