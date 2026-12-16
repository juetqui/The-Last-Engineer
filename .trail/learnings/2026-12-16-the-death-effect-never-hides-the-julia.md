---
title: The death effect never hides the respawn because it and the teleport run on separate clocks; it only covers the screen when both of its levels are at 1
author: Julián
date: 2026-12-16
branch: main
cost: { minutes: 1, tokens: 2149 }
id: l-718c839e
scope: repo
status: active
src: agent
---

## Decided
- Root cause (read from code, not checked in Play Mode): the respawn teleports a fixed 1 s after the effect starts, ignoring the effect's duration and coverage. With a 1 s effect, the teleport and the camera pan happen while it is held at 50% opacity.
- The effect's opacity is a blend between its two levels driven by noise, so full coverage is guaranteed only with both at 1, whatever the noise. No shader change is needed.
- Proposed to the user, not a settled decision: the effect gets phases (in, covered, out); the respawn waits for a covered frame that was already rendered, then teleports, waits for the player to land and the camera to be recomputed (with a timeout), then reveals. It would hide the respawn camera pan, the opposite of the earlier decision to keep it visible.

## Tried and ruled out
- Changing only the effect's duration: covering the teleport needs about 1.25-1.67 s and covering the pan needs over 3.1 s, so no value does both.
- A new force-coverage shader property or a backup layer: redundant, both levels at 1 already cover everything.

## Watch out
- The fixed 1 s wait also masks motion: a dash (0.3 s), a platform teleport tween (0.25 s) and leftover fall speed can move the player after the respawn if the wait gets shorter. Cancel them before teleporting.
- The material is a shared asset and a level load stops the respawn midway: reset the effect when its component is disabled, or it stays on in the main menu.
- Only the Ultra quality renderer has the effect; Web defaults to High, so there it covers nothing.
- The material's noise mask texture was deleted on 2026-10-02, so the effect probably renders as a uniform veil (not confirmed).

In the code: GlitchDeathController.cs, PlayerController.RespawnPlayer, PlayerModel.SetRespawnPos, FollowController.PanToTarget, M_ErrorGlitchDeath.mat (_FullScreenColor, _NoGlitchInScreen, _Alpha; texture removed in 45c878583), TheLastEngineerHQ_Renderer "GlitchError", glitchDuration override = 1 in DrillRooms. Camera recomputed signal: CinemachineCamera.PreviousStateIsValid back to true.
