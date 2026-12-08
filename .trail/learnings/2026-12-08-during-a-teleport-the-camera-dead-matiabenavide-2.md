---
title: "During a teleport the camera dead zone is zero from confirming the teleport until the camera has re-centered the player after the move, then goes back instantl…"
author: Matiabenavide
date: 2026-12-08
branch: feature/teleport-camera-deadzone
cost: { minutes: 1, tokens: 18248 }
id: l-abf56c7d
scope: repo
status: active
replaces: l-2ccaef4e
src: agent
touches:
  - TheLastEngineer/Assets/Scripts/Core/Utilities/CameraDeadzoneOverride.cs
  - TheLastEngineer/Assets/Scripts/Player/MVC/PlayerController.cs
---

## Decided
- Dead zone collapses to (0, 0) when the teleport is confirmed (before the dissolve), so the camera starts catching up early.
- It comes back to the size it had before only once the camera has settled after the position move (slower than ~1 deg/s and 0.05 u/s for 3 frames, 1.5 s timeout). Changes are instant, no tween.
- The same camera that was suspended is restored, even if the live camera changes; death restores at once.

## Tried and ruled out
- Restoring exactly when the position tween ends: the composer's damping (0.25) still lags, and the restored dead zone freezes the player off-center.
- Zeroing only when the tween starts: the camera starts catching up too late.

## Watch out
- Every gameplay camera needs the component next to its RotationComposer, or the teleport keeps the dead zone and warns once.

In the code: CameraDeadzoneOverride (Suspend / RestoreWhenSettled / Restore), PlayerController.BeginTeleportCamera / Teleport / EndTeleportCamera, PlayerGrabState teleport branch, CM Camera in Assets/Prefabs/Level/CameraContainer.prefab.
