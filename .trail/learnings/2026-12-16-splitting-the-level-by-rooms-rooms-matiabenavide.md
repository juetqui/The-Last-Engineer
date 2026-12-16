---
title: "Splitting the level by rooms: rooms must come back as the player left them, nodes travel between rooms, and only neighbour rooms need to be visible"
author: Matiabenavide
date: 2026-12-16
branch: main
cost: { minutes: 8, tokens: 130605 }
id: l-3dd69438
scope: repo
status: active
src: agent
---

## Decided
- Requirements set by the user: the main goal is fewer active lights, sounds, VFX and tweens at runtime so none of them drop out; memory, the load freeze, FPS and team work on one huge scene come with it. Target is Windows on modest PCs.
- The route is linear but the player can go back; a room must be found as it was left; carrying nodes between rooms is part of the game; only the current room and its neighbours must be visible.
- The work is done on a copy of the level, never on the original.
- Design NOT chosen yet. Proposed: stream each room's art, keep all puzzles loaded in one fixed scene and put far rooms to sleep, because state, travelling nodes and cross-room references then keep working without a save system.

## Tried and ruled out
- Nothing ruled out by the user yet. Alternatives offered: only putting rooms to sleep (doesn't help memory or the freeze), or one full scene per room (needs saved state, node hand-over and rewiring about 30 room-to-room references).
- Addressables, not recommended: rooms share almost all their assets, so it adds complexity for little gain.

## Watch out
- Counts come from parsing the scene and prefab files, not from the Profiler, and may include inactive objects: about 408 lights, 193 audio sources, 1204 particle systems.
- URP's 256 visible lights cap was already exceeded (257 in the Editor log). Real audio voices are 32.
- Splitting rooms does not fix the per-object light limit in Forward (8 Ultra, 3 Very High, 2 High, 1 Medium); Forward+ would, its cost is unmeasured.
- Textures are only about 50 MB (estimate) and shared, so unloading a room frees few of them. Static batching copies are probably the bigger memory cost, not measured.
- 25 of the 30 room-to-room references are inside the pairs 6-8, 3-9, 12-13 and 11a-11b.

In the code: Assets/Scenes/Build Scenes Tesis/DrillRooms.unity; per-object limits in Assets/Settings/*_PipelineAsset.asset and Assets/RenderPipeline/TheLastEngineerHQ.asset (m_AdditionalLightsPerObjectLimit); m_RenderingMode in the renderer assets; ProjectSettings/AudioManager.asset (m_RealVoiceCount).
