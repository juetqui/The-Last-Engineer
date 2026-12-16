---
title: "Bridges follow their connection's current state instead of firing animation triggers"
author: Julián
date: 2026-12-16
branch: main
cost: { minutes: 12, tokens: 218075 }
id: l-127eb2ed
scope: repo
status: active
src: agent
---

## Decided
- A bridge keeps one progress value that chases whatever its connection says right now. The last change always wins and the bridge turns back from where it is, at the same speed.
- The animator is frozen and only used to pose the lowering clip, so the artist's curve is kept and no prefab, scene or animator controller had to change.
- The bridge now reacts at once; before, it could wait up to a second for the idle clip's exit time.

## Tried and ruled out
- Opposite "lower" and "raise" triggers: an unconsumed trigger stays latched and repeated ones don't add up. Connect, disconnect, connect quickly left the bridge raised with the node plugged (49 of 100 runs of 51 fast interactions), and later slow reconnections kept failing.
- Only resetting the opposite trigger (discarded by analysis, not tested): a "raise" sent while idle would still stay latched, and exit times would still block turning back.

## Watch out
- Renaming the lowering state in the animator controller stops the bridge from moving.
- The tutorial signs use the same pair of opposite triggers and can get stuck the same way (seen in the code, not reproduced).
- Verified in an isolated Unity project with a stub connection, not yet in the real level with the player and physics.

In the code:
- PlatformBridgeController, AC_PlatformBridge.controller (state PlatformBridge_Set), TutorialAnimController
