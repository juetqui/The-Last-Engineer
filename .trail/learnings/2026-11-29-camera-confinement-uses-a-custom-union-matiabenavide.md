---
title: "Camera confinement uses a custom union-of-convex-volumes extension instead of Cinemachine's Confiner3D, smoothing only jumps in the correction"
author: Matiabenavide
date: 2026-11-29
branch: feature/camera-union-confiner
cost: { minutes: 5, tokens: 53450 }
id: l-c450e187
scope: repo
status: active
src: agent
touches:
  - TheLastEngineer/Assets/Scenes/TEST LEVELS/Mati/Mati_Testing.unity
  - TheLastEngineer/Assets/Scripts/Core/Utilities/ConfinerAssigner.cs
  - TheLastEngineer/Assets/Scripts/Core/Utilities/ConfinerAssigner.cs.meta
  - TheLastEngineer/Assets/Scripts/Core/Utilities/Rules/CameraConfinerRules.cs
  - TheLastEngineer/Assets/Scripts/Core/Utilities/Rules/Camera.Rules.asmdef
  - TheLastEngineer/Assets/Scripts/Core/Utilities/ColliderGizmos.cs
  - TheLastEngineer/Assets/Scripts/Core/Utilities/ConfinerVolumeSet.cs
  - TheLastEngineer/Assets/Scripts/Core/Utilities/UnionConfiner3D.cs
  - TheLastEngineer/Assets/Tests/EditMode/CameraConfinerRulesTests.cs
---

## Decided
- Cinemachine's Confiner3D takes a single collider and ClosestPoint only works on primitives and convex meshes, so concave rooms (L, U, pillars) can't be described, and swapping its volume snaps the camera. It is replaced by a custom extension that confines to the union of several convex colliders.
- Only jumps in the correction are smoothed (room swap, or the nearest piece changing at a concave corner): a jump above a threshold goes into a residual that decays exponentially. Steady confinement against a wall stays rigid, so the camera never pokes through walls by damping lag.
- A cut/respawn (PreviousStateIsValid = false, deltaTime < 0) or a target warp clears the residual, so the respawn pan is not disturbed.
- Pure math lives in a Rules class with EditMode tests; the volume set draws its pieces as gizmos.

## Tried and ruled out
- Damping the whole correction every frame: the camera lags out through walls while pushing against a boundary.
- Concave MeshCollider as volume: ClosestPoint doesn't support it; split it into convex pieces.

## Watch out
- Volume pieces must be triggers on a layer that doesn't collide with the player; the set warns in OnValidate otherwise.
- Replacing Confiner3D in the camera prefabs and wiring ConfinerAssigner (field types changed) is manual in the Editor.

In the code: Assets/Scripts/Core/Utilities/UnionConfiner3D.cs, ConfinerVolumeSet.cs, ColliderGizmos.cs, ConfinerAssigner.cs, Rules/CameraConfinerRules.cs (Camera.Rules asmdef), Assets/Tests/EditMode/CameraConfinerRulesTests.cs.
