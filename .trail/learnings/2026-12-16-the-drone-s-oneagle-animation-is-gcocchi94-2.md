---
title: "The drone's OnEagle animation is on whenever the player stands in a room where the room overview is available, whatever the player is doing"
author: Gcocchi94
date: 2026-12-16
branch: feature/dron-follow
cost: { minutes: 8, tokens: 29475 }
id: l-62a9b401
scope: repo
status: active
replaces: l-47247d4a
src: agent
touches:
  - TheLastEngineer/Assets/Scripts/Gameplay/RoomOverview/RoomOverviewController.cs
  - TheLastEngineer/Assets/Art-2/Gabi/DronOverviewAnimator.cs
---

## Decided
- OnEagle (drone Animator bool) only reflects position: true while the player is inside the volume of a room whose overview is available, false elsewhere or in scenes without the overview. Airborne, dashing, dialogue, cinematic or death don't matter, and it stays true during the overview and its transitions (the player doesn't leave the room).
- The drone finds the overview through a static RoomOverviewController.Instance (same pattern as PlayerController, CinematicManager, DialogueManager), so nothing is assigned by hand; the Animator comes from the same GameObject.
- Checked every 0.1 s by default, in its own component next to the follow script.

## Tried and ruled out
- "Can the toggle act right now" (player free to enter, or fully in the overview): the user wanted the drone to signal the zone, not the player's state.
- Serialized references to the Animator and controller: the user didn't want manual wiring per scene.
- Polling every frame: the room lookup calls GetComponentsInChildren on every room.

## Watch out
- IsPlayerInOverviewRoom says where the overview exists, not whether a press would enter it; the toggle still refuses entry while airborne, dashing, in a dialogue, etc.

In the code: RoomOverviewController.Instance / IsPlayerInOverviewRoom, Art-2/Gabi/DronOverviewAnimator.cs (on prefab Dron 1, field _checkInterval), DronAcontroller parameter OnEagle.
