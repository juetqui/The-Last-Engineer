---
title: "When the room camera changes, its yaw recenters behind the player inside the Brain blend; the player keeps free orbit afterwards"
author: Matiabenavide
date: 2026-11-29
branch: feature/room-camera-blend
cost: { minutes: 5, tokens: 67507 }
id: l-7cb35cf4
scope: repo
status: active
src: agent
---

## Decided
- On every switch to a room camera (room trigger, returning to a visited room, respawn in another room) and on respawn in the same room, the incoming camera's horizontal axis is set to the yaw behind the player's facing BEFORE its priority is raised, so the Brain's default blend does the turn from the old orientation.
- The player can still orbit freely (Look Orbit X) inside the room; recentering only happens on those events.
- This supersedes "the new room camera uses its own authored yaw" from the earlier room-cameras learning (l-351c518f); the rest of that learning still holds.
- Only applies to levels with a room camera switcher; single-camera levels keep their behaviour.

## Tried and ruled out
- Per-room authored yaw (axis Center) and per-entrance angle: user wants the camera behind the player instead.
- Recentering after the blend (Cinemachine Recentering): user wants the turn to happen inside the blend.
- Locking the yaw / auto-recenter on input release: user wants free orbit to stay.

## Watch out
- Set the yaw before raising priority: the Brain starts the blend on its next update.
- Respawn does not reset the player's rotation, so "behind the player" at respawn uses the facing at death.
- BlendHint is 0 on the room cameras: large yaw changes interpolate position in a straight line; CylindricalPosition may be needed.

In the code (planned): Rules/CameraYawRules.YawBehind, FollowController.CenterBehind, RoomCameraSwitcher.Activate/ActivateWithCut take a facing, ConfinerAssigner passes player.transform.forward, PlayerController.PanCameraToCheckpoint.
