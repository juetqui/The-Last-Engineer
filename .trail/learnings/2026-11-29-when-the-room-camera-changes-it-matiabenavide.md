---
title: "When the room camera changes, it aims along the entrance trigger's forward (respawn: the checkpoint's forward), not behind the player"
author: Matiabenavide
date: 2026-11-29
branch: feature/room-camera-blend
cost: { minutes: 14, tokens: 52563 }
id: l-95bf4f3b
scope: repo
status: active
replaces: l-7cb35cf4
src: agent
touches:
  - TheLastEngineer/Assets/Scripts/Core/Utilities/Rules/CameraYawRules.cs
  - TheLastEngineer/Assets/Tests/EditMode/CameraYawRulesTests.cs
  - TheLastEngineer/Assets/Scripts/Core/Utilities/FollowController.cs
  - TheLastEngineer/Assets/Scripts/Core/Utilities/RoomCameraSwitcher.cs
  - TheLastEngineer/Assets/Scripts/Core/Utilities/ConfinerAssigner.cs
  - TheLastEngineer/Assets/Scripts/Player/MVC/PlayerController.cs
---

## Decided
- Every room trigger aims the incoming room camera along its own blue axis (transform.forward, horizontal only); designers rotate the trigger to choose the view per entrance. Applies to all triggers, no opt-in.
- Respawn (same room or another room) aims along the forward of the checkpoint's root GameObject.
- The yaw is set only when the live camera changes; entering a trigger of the already-active room does not re-aim, so free orbit inside the room is not overridden.
- The yaw is set before raising the priority, so the Brain's default blend (or the respawn pan) does the visible turn. The player keeps free orbit afterwards.
- Each trigger draws an always-visible gizmo arrow with the view direction.

## Tried and ruled out
- Recentering behind the player's facing (previous decision, l-7cb35cf4): replaced; the user wants authored per-entrance views.
- An assignable child Transform for the direction: the trigger's own rotation is enough.
- Opt-in toggle per trigger with behind-player fallback: user chose one behaviour for all.
- Re-aiming when re-entering a trigger of the active room: would fight free orbit and need a manual yaw tween.

## Watch out
- Existing triggers/checkpoints were authored without caring about rotation: they must be rotated in the Editor or the camera will face world +Z.
- Checkpoints set without a direction (level selector) pass a zero vector, which keeps the current yaw.
- A trigger pointing straight up/down has no horizontal direction and keeps the current yaw.
- With BlendHint 0, large yaw changes blend position in a straight line; CylindricalPosition may be needed.

In the code (planned): ConfinerAssigner (transform.forward + OnDrawGizmos), RoomCameraSwitcher.Activate/ActivateWithCut(viewDirection), FollowController.AimAlong (was CenterBehind), PlayerController.SetCheckPoint(..., viewDirection) / PanCameraToCheckpoint, CheckPointController, RespawnPosition, Rules/CameraYawRules.YawBehind, DirectionGizmos.
