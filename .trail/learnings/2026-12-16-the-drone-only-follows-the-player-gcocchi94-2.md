---
title: "The drone only follows the player when it gets farther than a fixed horizontal distance, at a fixed height above them, never rotates, and hides on death to rea…"
author: Gcocchi94
date: 2026-12-16
branch: feature/dron-follow
cost: { minutes: 1, tokens: 0 }
id: l-70993bd2
scope: repo
status: active
replaces: l-89a1f95b
src: agent
---

## Decided
- The drone hovers in place while the player is within a max horizontal (XZ) distance; past it, it eases (SmoothDamp) back to the edge of that range.
- Height is always the player's Y plus a fixed offset; distance is measured horizontally only.
- The follow script does not touch rotation (left to animation / other code).
- On player death the drone hides (GameObject inactive); on respawn it is placed right above the player (height offset, no horizontal offset), velocity reset, and shown again.

## Tried and ruled out
- Fixed offset that moves the drone all the time: the user preferred it to stay still inside the range.
- Hard clamp (snap to the range edge, no smoothing): looked abrupt.
- Free 3D distance keeping the spawn height: replaced by a fixed height over the player.
- Facing the player or the movement direction: the user chose no rotation.
- Letting it fly to the checkpoint after respawn, or snapping only on OnRespawned while visible: the flight/jump could be seen. Snapping by distance threshold: could trigger in normal play.

## Watch out
- OnRespawned fires only after the death effect has faded out, so the drone appears the frame control returns, not while the screen is covered.
- Hiding uses SetActive(false): its Animator pauses and restarts on reappear. C# events still reach the inactive object, which is what brings it back.

In the code: TheLastEngineer/Assets/Art-2/Gabi/DronController.cs (defaults: _maxDistance 3, _heightOffset 2, _smoothTime 0.3, _maxSpeed 10; player from PlayerController.Instance; moves in LateUpdate; HandleDied / HandleRespawned on PlayerController.OnDied / OnRespawned).
