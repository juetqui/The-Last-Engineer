---
title: After a platform teleport the player gets the controls back only after a short configurable delay; pause and camera stay free the whole time
author: Matiabenavide
date: 2026-12-16
branch: main
cost: { minutes: 6, tokens: 113471 }
id: l-17aed5ca
scope: repo
status: active
src: agent
---

## Decided
Chosen by the user on 2026-12-16; the delay was planned but NOT yet implemented when this was saved.
- The delay counts from the moment the player has fully reappeared, on top of the ~0.75 s effect.
- One global value in the player's data asset, starting at 0.25 s.
- Camera look stays free during the teleport and the delay, as does pause.

In the code: planned field `_teleportControlDelay` in PlayerData; the wait goes in PlayerDissolvingState, holding the player with InputHandler.AddGameplayBlocker and releasing it when the state exits.

## Tried and ruled out
Options offered and not picked by the user (no reason given):
- Blocking the camera too.
- Counting the delay from arrival, overlapping the reappearance.
- A delay per teleport platform.
- Starting at 0.5 s or 0 s.

Rejected in the design: delaying the call that restores everything (SetCollisions(true)). It also restores gravity, so the player would float above the platform during the delay.

## Watch out
- Controls restored at the end of a teleport use shared flags that dialogue, cinematics and respawn also write; the owner-keyed blocker avoids overwriting them.
- Found by reading the code, not tested: dying mid-teleport lets the effect keep running, which can turn interact and Set/Take back on before the respawn ends.
- Old scripts that read the keyboard directly (LevelSelector, SceneTransition, PauseMenu) ignore these blocks.
