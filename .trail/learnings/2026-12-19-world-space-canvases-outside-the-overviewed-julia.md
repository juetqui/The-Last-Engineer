---
title: "World-space canvases outside the overviewed room are disabled, because hiding renderers and the fullscreen blackout both miss them"
author: Julián
date: 2026-12-19
branch: main
cost: { minutes: 5, tokens: 110403 }
id: l-047e1490
scope: repo
status: active
src: agent
---

## Decided
- When the overview is fully in, world-space canvases whose rect touches no room box are disabled, and enabled again when the exit starts, the same rule and timing as renderers. Reported for the cyan ring of the laser receptor on the floor above.
- Only canvases that were enabled are touched, so restoring never turns on one that was off.

## Tried and ruled out
- Relying on the blackout pass: a canvas writes no depth, so its pixels are judged by what is behind them, and a ring above the room projects over the room and counts as inside.

## Watch out
- A room box tall enough to reach the upper floor still counts that floor's canvases and renderers as inside; lower the box height.
- Compiled and checked against scene positions, not yet confirmed in Play Mode (2026-12-19).

In the code: RoomOverviewOutsideMask.cs HideCanvasesOutside / RestoreObjects; MNT_ReceptorLaser.prefab (Canvas, Render Mode World Space).
