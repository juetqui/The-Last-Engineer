---
title: Running the test suites in batchmode deletes the performance-test files in Resources; restore them afterwards
author: Matiabenavide
date: 2026-12-02
branch: fix/platform-fixed-trip-tween
cost: { minutes: 1, tokens: 6110 }
id: l-448ff87d
scope: repo
status: active
src: agent
touches:
  - TheLastEngineer/.claude/commands/run-tests.md
---

## Watch out
- After a batchmode test run, the Performance Testing package deletes its run info and run settings files (and their .meta) from Resources. They are tracked in git, so restore them; don't commit the deletion.
- A batchmode run with a relative project path once exited at startup with code 1 and no results; the same run with absolute paths worked.

In the code:
- Assets/Resources/PerformanceTestRunInfo.json, PerformanceTestRunSettings.json (+ .meta): `git restore` them after `/run-tests`
- Pass -projectPath, -testResults and -logFile as absolute paths
