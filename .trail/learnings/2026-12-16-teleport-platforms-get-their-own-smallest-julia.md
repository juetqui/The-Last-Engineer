---
title: "Teleport platforms get their own, smallest player detection radius as a third category, instead of a type check in the detectors"
author: Julián
date: 2026-12-16
branch: feature/teleport-interaction-radius
cost: { minutes: 8, tokens: 172294 }
id: l-dd6d816e
scope: repo
status: active
src: agent
---

## Decided
- The player now has three detection spheres feeding one list: wide (glitch objects), close (nodes, connections, props) and a smaller one only for teleport platforms. This extends the earlier two-radii decision.
- Teleport radius starts at 1.5. It is measured from the player's center to the edge of the platform's trigger box (3.45 from its center), not to the platform's pivot.
- The teleport particles follow the small radius too, because feedback and usability share one registration.

## Tried and ruled out
- Checking for the teleport type inside the detectors: the existing category already gives exclusivity, with no special cases.
- A second sphere on the same object: trigger events can't tell which own sphere fired.

## Watch out
- Destroying an interactable sends no trigger exit: the sweep must also remove it from the shared list, or the list keeps a dead reference. This was an older bug, found by a physics test and fixed here.
- The runtime radius comes from the player data asset and overwrites the sphere's radius in the prefab.
- Two platforms 12 units apart leave a gap of 5.1 between boxes; the old 4.5 radius reached almost the next one.

In the code: InteractionRange.Teleport (Enums.cs), PlatformTeleport.Range, PlayerData._teleportInteractionRadius, PlayerController._teleportInteractionDetector, PlayerInteractionDetector.Update, child "Teleport Interaction Detector" in NEW Player.prefab.
