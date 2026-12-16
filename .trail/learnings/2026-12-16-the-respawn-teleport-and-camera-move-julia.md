---
title: "The respawn teleport and camera move are hidden: they wait until the death effect fully covers the screen, and the effect waits for them"
author: Julián
date: 2026-12-16
branch: fix/death-glitch-covers-respawn
cost: { minutes: 12, tokens: 40274 }
id: l-741ef837
scope: repo
status: active
replaces: l-718c839e
src: agent
---

## Decided
- The death effect has phases (in, covered, out) and the respawn waits on it instead of on fixed delays: teleport only after a fully covered frame was rendered, reveal only once the player landed and the camera was recomputed (1 s timeout each), controls back when the effect ends. Why: both used to run on separate clocks, so the move showed at 50% opacity.
- The camera cuts under cover. The user chose this over the earlier visible respawn pan.
- Full coverage means both material levels at exactly 1: opacity is a noise-driven blend between them, so one alone at 1 lets the scene through.

## Tried and ruled out
- A longer effect: no duration covers both the teleport and the pan.
- A force-coverage shader property or a backup layer: redundant with both levels at 1.

## Watch out
- The respawn must cancel dash, platform teleport tween and fall speed; the old 1 s delay used to mask them.
- The material is a shared asset: the effect resets it when disabled, or a level load mid-death leaves the next scene covered.
- Only the Ultra quality renderer draws the effect; Web defaults to High, so there it covers nothing.
- The material's noise mask texture was deleted on 2026-10-02; the effect probably renders as a uniform veil.

In the code: GlitchDeathController (_inRatio, _holdRatio, IsFullyCovered), DeathGlitchCoverage, PlayerController.RespawnPlayer / WaitUntilReady, PlayerModel.SetRespawnPos, FollowController.IsSettled, _respawnPanDuration = 0 in CameraContainer.prefab, TheLastEngineerHQ_Renderer "GlitchError", mask removed in 45c878583.
