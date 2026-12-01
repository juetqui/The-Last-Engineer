---
title: "Node outlines fade out with horizontal distance from the player and hide on any floor other than the player's, in the shader"
author: Matiabenavide
date: 2026-12-01
branch: main
cost: { minutes: 3, tokens: 40362 }
id: l-ecbc4c93
scope: repo
status: active
src: agent
---

## Decided
- Hide far outlines in the outline fill shaders, not by toggling the Outline component: a fade of alpha by horizontal (XZ) distance to the player, 25 m start -> 40 m gone, tunable in the Inspector.
- Applies to every QuickOutline user, not only nodes.
- Outline is hidden whenever the object is on a floor other than the player's current floor (instant, not following the floor dither opacity).
- The player's position is published as a shader global by a component on the player prefab; the current floor comes from the floor dither manager (the floor set by the floor triggers, not the player's Y, so jumping near a cut doesn't flicker).
- Fade is evaluated at the object origin, so an outline never gets cut in half by a floor height.
- Nodes keep the "OutlineAll" mode (visible through walls when near).

## Tried and ruled out
- Toggling Outline.enabled by distance: OnEnable/OnDisable rebuild the renderer's material array (allocations, new material instance) and would fight NodeController.Attach and OutlineController, which already toggle it.
- CPU width-to-0 per node, room-based visibility, CullingGroup: more C# per node or authoring per room; the shader global is free on the CPU.
- 3D sphere distance only: a floor right above/below stays inside the radius.
- Switching nodes to OutlineVisible: would lose seeing nearby nodes behind walls.

## Watch out
- The floor rule only works in scenes with the Floor Dither Manager prefab (on 2026-12-01 only Floors_Testing); build scenes get distance-only until it is added.
- Unset globals are 0: encode "no manager / no player" so 0 means "rule off" (current floor stored as index + 1).

In the code: Assets/Art/Store Meshes/QuickOutline/Resources/Shaders/OutlineFill.shader, OutlineFillSoft.shader (4 passes), new OutlineDistanceFade.hlsl; Assets/Scripts/Gameplay/Floors/FloorDitherManager.cs publishes _FloorCurrent; globals _OutlineFadeOrigin, _OutlineFadeRange, existing _FloorCutHeights; player prefab Assets/Prefabs/Level/NEW Player.prefab.
