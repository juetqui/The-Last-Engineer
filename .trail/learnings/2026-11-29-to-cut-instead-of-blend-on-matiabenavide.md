---
title: "To cut instead of blend on a specific camera switch, override CinemachineCore.GetBlendOverride for that target camera, chaining the previous override"
author: Matiabenavide
date: 2026-11-29
branch: feature/room-camera-blend
cost: { minutes: 7, tokens: 60098 }
id: l-fb90857c
scope: repo
status: active
src: agent
touches:
  - TheLastEngineer/Assets/Scripts/Core/Utilities/RoomCameraSwitcher.cs
  - TheLastEngineer/Assets/Scripts/Core/Utilities/ConfinerAssigner.cs
  - TheLastEngineer/Assets/Scripts/Core/Utilities/FollowController.cs
  - TheLastEngineer/Assets/Scripts/Player/Rules/CameraBasisHold.cs
  - TheLastEngineer/Assets/Scripts/Scriptable Objects/PlayerData.cs
  - TheLastEngineer/Assets/Tests/EditMode/CameraBasisHoldTests.cs
  - TheLastEngineer/Assets/Scripts/Player/MVC/PlayerController.cs
  - TheLastEngineer/Assets/Scripts/Player/CheckPointController.cs
  - TheLastEngineer/Assets/Scripts/RespawnPosition.cs
---

## Decided
- The respawn switch to another room's camera must cut (the respawn pan already does the transition). The switcher marks the target camera and a CinemachineCore.GetBlendOverride handler returns a Cut blend once for that camera and only for our Brain, then clears the mark.
- The handler chains whatever override was registered before and restores it on disable, because GetBlendOverride is a single static delegate shared by the whole project.

## Tried and ruled out
- Cancelling the Brain's ActiveBlend right after changing priorities: the Brain only starts the blend on its next update, so there is nothing to cancel yet.

## Watch out
- Any other code that assigns CinemachineCore.GetBlendOverride without chaining will silently disable the respawn cut.

In the code: Assets/Scripts/Core/Utilities/RoomCameraSwitcher.cs (ActivateWithCut, OverrideBlend, OnEnable/OnDisable).
