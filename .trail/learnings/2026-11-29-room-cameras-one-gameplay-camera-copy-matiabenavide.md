---
title: "Room cameras: one gameplay camera copy per room switched by priority with the Brain's default blend; input keeps the old camera's direction until released; res…"
author: Matiabenavide
date: 2026-11-29
branch: feature/camera-union-confiner
cost: { minutes: 1, tokens: 2226 }
id: l-351c518f
scope: repo
status: active
src: agent
---

## Decided
- Each room gets a copy of the gameplay camera (orbital follow + composer) with its own angle and its own union confiner with a fixed volume set; the room trigger only changes priorities.
- The active room camera is owned by a scene-level switcher component, not a singleton: it lowers the current one to 0 and raises the new one to a priority set per trigger (default 10, the level gameplay uses, so cinematics at 20 still win).
- Transition is the Brain's default blend (EaseInOut ~1 s), not per-pair custom blends nor per-trigger durations.
- The new room camera uses its own authored yaw (no Inherit Position).
- Camera-relative movement keeps the previous camera's basis while the input stays held; it switches when the stick is released or the input direction changes a lot.
- Respawn in a checkpoint of another room: the checkpoint knows its room camera; the camera cuts to it and the respawn pan goes from the frozen death pose to that camera.

## Tried and ruled out
- Reading the current camera from the Brain's active camera: during a cinematic it returns the cinematic camera.
- Each trigger knowing the previous room's camera: breaks with more than one entrance.
- Following the blended Brain camera, or switching the input basis instantly: the player turns around when crossing a door.
- Letting the Brain blend on respawn: fights the fixed-duration respawn pan.

## Watch out
- Cinematics end with the sequence's gameplay camera at priority 20, which overrides room cameras.
- Every follow controller stops following on death; inactive ones must resume on respawn or they stay without a target.
- The respawn pan must take the frozen pose from the camera active at death, not from the new one.
- Cancelling the Brain blend from code depends on the Cinemachine 3 API (ActiveBlend setter); the fallback is a Cut blend for that switch.

In the code: Assets/Scripts/Core/Utilities/ConfinerAssigner.cs, FollowController.cs (GetCameraBasis, PanToTarget), Assets/Scripts/Player/MVC/PlayerController.cs (Update, OnDashPressed, RespawnPlayer, SetCheckPointPos), Assets/Scripts/RespawnPosition.cs, Assets/Scripts/Cinematics/CinematicManager.cs (SetCameraPriorities), Assets/Prefabs/Level/CameraContainer.prefab.
