---
title: "The drone's OnEagle animation is on whenever the room overview button would do something, including while already in the overview"
author: Gcocchi94
date: 2026-12-16
branch: feature/dron-follow
cost: { minutes: 9, tokens: 69405 }
id: l-47247d4a
scope: repo
status: active
src: agent
touches:
  - TheLastEngineer/Assets/Scripts/Gameplay/RoomOverview/RoomOverviewController.cs
  - TheLastEngineer/Assets/Art-2/Gabi/DronOverviewAnimator.cs
---

## Decided
- OnEagle (drone Animator bool) is true when pressing ToggleRoomOverview would act: in Normal, when the player is free to enter and stands in an available room; in Overview, always (the press leaves). False during the enter/exit transitions and whenever entry is refused.
- The drone reads RoomOverviewController.CanToggle, polled every 0.1 s by default, in its own component, not inside the follow script.

## Tried and ruled out
- OnEagle false during the overview (only "can enter"): the user chose to keep it on while the button still has an effect.
- An event from the overview controller: the condition changes as the player walks between rooms and states, not only when the overview state changes, so it has to be polled.
- Polling every frame: the room lookup calls GetComponentsInChildren per room.

## Watch out
- The toggle and CanToggle share the same entry check; a new refusal condition added to CanEnter updates both.
- Refusal reasons must stay constant strings: CanToggle is polled, and an interpolated reason would allocate.

In the code: RoomOverviewController.CanToggle / TryFindEnterableRoom, Art-2/Gabi/DronOverviewAnimator.cs (fields Animator, RoomOverviewController, check interval), DronAcontroller parameter OnEagle.
