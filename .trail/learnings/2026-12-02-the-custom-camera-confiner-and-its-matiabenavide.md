---
title: The custom camera confiner and its room triggers were removed; wall occlusion is now handled by dithering the wall instead of confining the camera
author: Matiabenavide
date: 2026-12-02
branch: main
cost: { minutes: 7, tokens: 64689 }
id: l-7f55aea0
scope: repo
status: active
replaces: l-c450e187
src: agent
---

## Decided
- The union-of-convex-volumes camera confiner (and the room trigger that switched room cameras) was obsolete: no scene or prefab used it anymore. It was deleted on 2026-12-01.
- Walls between the camera and the player are now handled by DitherVolume + FloorDitherManager (the wall dithers out) instead of keeping the camera inside a volume.

## Watch out
- RoomCameraSwitcher was kept: the checkpoint respawn still calls ActivateWithCut, and PlayerController/CheckPointController/RespawnPosition reference it. But no scene places it and nothing calls Activate anymore, so it may be dead too; removing it touches serialized fields on the player and checkpoints.
- CameraYawRules and the Camera.Rules asmdef stay (FollowController and CameraYawRulesTests use them).

In the code: deleted Assets/Scripts/Core/Utilities/{UnionConfiner3D,ConfinerVolumeSet,ConfinerAssigner,ColliderGizmos,DirectionGizmos}.cs, Rules/CameraConfinerRules.cs, Assets/Tests/EditMode/CameraConfinerRulesTests.cs (with .meta files).
