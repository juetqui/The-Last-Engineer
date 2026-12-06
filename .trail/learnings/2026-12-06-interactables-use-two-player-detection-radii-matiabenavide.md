---
title: "Interactables use two player detection radii: a close one for most, the wider one only for Glitcheable and Intangible"
author: Matiabenavide
date: 2026-12-06
branch: main
cost: { minutes: 6, tokens: 72632 }
id: l-321d1fbe
scope: repo
status: active
src: agent
touches:
  - TheLastEngineer/Assets/Scripts/Player/Components/PlayerInteractionDetector.cs
  - TheLastEngineer/Assets/Scripts/Player/Components/InteractableHandler.cs
  - TheLastEngineer/Assets/Scripts/Player/MVC/PlayerController.cs
---

## Decided
- Two player trigger spheres feed the same interactable list. Close radius (1.5, new PlayerData field) for nodes, teleport platforms, connections and HUB props; the existing wider radius (2.5) only for Glitcheable and Intangible.
- The radius category is per type, in code (default "near" on the interactable interface, overridden to "far" by Glitcheable and Intangible), not per instance in the Inspector.
- Proximity feedback (node range anim, teleport particles) fires at the same radius as list membership, so feedback never promises an interaction the button can't do.
- Implementation plan: reuse the existing detector twice (two child objects), each filtering by category; player routes Forget/Rescan by the interactable's category and resets both on respawn.

## Tried and ruled out
- Keeping proximity feedback on the wide radius: would need splitting proximity from registration in the detector; the user preferred feedback = usable.
- Per-instance Inspector setting: more prefab/scene work, no case needs it.
- Two sphere colliders on one GameObject: OnTriggerEnter can't tell which own collider fired.

## Watch out
- Forget on a detector that doesn't track the interactable still removes it from the shared handler list: always route by category.
- Status on 2026-12-06: planned and agreed, not implemented yet.

In the code: Assets/Scripts/Player/Components/PlayerInteractionDetector.cs, InteractableHandler.cs, Assets/Scripts/Player/MVC/PlayerController.cs (_interactionDetector, RemoveInteractable, RescanInteractable, RespawnPlayer), Assets/Scripts/Interfaces/IInteractable.cs, Scriptable Objects/PlayerData.cs (interactionRadius = 2.5), Assets/Prefabs/Level/NEW Player.prefab.
