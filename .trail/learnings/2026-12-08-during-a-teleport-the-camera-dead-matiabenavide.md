---
title: "During a teleport the camera dead zone is zero from confirming the teleport until the position move ends, then goes back instantly to the camera's previous size"
author: Matiabenavide
date: 2026-12-08
branch: feature/teleport-camera-deadzone
cost: { minutes: 7, tokens: 90212 }
id: l-2ccaef4e
scope: repo
status: active
src: agent
touches:
  - TheLastEngineer/Assets/Scripts/Core/Utilities/CameraDeadzoneOverride.cs
  - TheLastEngineer/Assets/Scripts/Player/MVC/PlayerController.cs
  - TheLastEngineer/Assets/Scripts/Player/StateMachine/PlayerGrabState.cs
---

## Decided
- The gameplay camera's dead zone collapses to (0, 0) when the teleport is confirmed (before the dissolve), so the camera starts recentering during the 0.25 s dissolve.
- It goes back to the size it had before when the position tween ends (before the player rematerializes), not at the end of the whole teleport.
- Both changes are instant: composer damping already smooths the recenter, and growing the dead zone back doesn't move the camera.
- The previous size is read at runtime and restored on the same camera that was suspended, even if the live camera changes mid-teleport. Death and disabling the camera also restore it.
- A small component on the camera owns the dead zone; the player only calls begin/end on the camera it gets from ActiveFollow.

## Tried and ruled out
- Zeroing only when the position tween starts: the camera would start catching up only once the player is already moving.
- Restoring after rematerialization: the user wanted the normal framing back as soon as the move ends.
- Tweening the dead zone size: unnecessary given the damping.

## Watch out
- Every gameplay camera needs the component next to its RotationComposer (added to CM Camera in the camera container prefab). Room camera copies made in scenes need it too, or the teleport keeps the dead zone and logs a warning once.

In the code: Assets/Scripts/Core/Utilities/CameraDeadzoneOverride.cs (Suspend/Restore), PlayerController.BeginTeleportCamera / EndTeleportCamera (called in Teleport() before OnTeleported and in RespawnPlayer), PlayerGrabState.HandleInteraction teleport branch, Assets/Prefabs/Level/CameraContainer.prefab (CM Camera).
