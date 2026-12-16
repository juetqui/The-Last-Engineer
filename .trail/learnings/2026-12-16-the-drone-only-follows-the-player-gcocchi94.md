---
title: "The drone only follows the player when it gets farther than a fixed horizontal distance, at a fixed height above them, and never rotates"
author: Gcocchi94
date: 2026-12-16
branch: feature/dron-follow
cost: { minutes: 3, tokens: 62744 }
id: l-89a1f95b
scope: repo
status: active
src: agent
touches:
  - TheLastEngineer/Assets/Art-2/Gabi/DronController.cs
---

## Decided
- The drone hovers in place while the player is within a max horizontal (XZ) distance; past it, it eases (SmoothDamp) back to the edge of that range.
- Height is always the player's Y plus a fixed offset; distance is measured horizontally only.
- The follow script does not touch rotation (left to animation / other code).

## Tried and ruled out
- Fixed offset that moves the drone all the time: the user preferred it to stay still inside the range.
- Hard clamp (snap to the range edge, no smoothing): looked abrupt.
- Free 3D distance keeping the spawn height: replaced by a fixed height over the player.
- Facing the player or the movement direction: the user chose no rotation.

## Watch out
- On respawn the player teleports and the drone flies across the map at max speed to catch up; snapping it on PlayerController.OnRespawned was proposed and left out on purpose for now.

In the code: TheLastEngineer/Assets/Art-2/Gabi/DronController.cs (defaults: _maxDistance 3, _heightOffset 2, _smoothTime 0.3, _maxSpeed 10; player from PlayerController.Instance; moves in LateUpdate).
