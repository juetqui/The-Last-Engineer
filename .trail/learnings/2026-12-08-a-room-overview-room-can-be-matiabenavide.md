---
title: "A Room Overview room can be several freely rotated boxes, each on its own child object, up to 8 per room"
author: Matiabenavide
date: 2026-12-08
branch: feature/room-overview-multi-box
cost: { minutes: 14, tokens: 207008 }
id: l-bb3d580e
scope: repo
status: active
src: agent
touches:
  - TheLastEngineer/Assets/Art-2/AssetsFer/FBXs/Reemplazar/Prefabs/ModulosRocas/Individuales/Object019.prefab
  - TheLastEngineer/Assets/Scenes/Build Scenes Tesis/DrillRooms.unity
  - TheLastEngineer/Assets/Scripts/Core/Utilities/Rules/RoomOverviewFramingRules.cs
  - TheLastEngineer/Assets/Scripts/Gameplay/RoomOverview/RoomOverviewBox.cs
  - TheLastEngineer/Assets/Scripts/Gameplay/RoomOverview/RoomOverviewConfig.cs
  - TheLastEngineer/Assets/Scripts/Gameplay/RoomOverview/RoomOverviewController.cs
  - TheLastEngineer/Assets/Art-2/Shaders/Sub-Graphs/FloorDither.hlsl
  - TheLastEngineer/Assets/Art-2/Shaders/ShaderScript/S_RoomOverviewBlackout.shader
  - TheLastEngineer/Assets/Tests/EditMode/RoomOverviewFramingRulesTests.cs
  - TheLastEngineer/doc/room-overview-mode.md
---

## Decided
- A room's overview volume is the union of oriented boxes. Each box is a child GameObject with a small box component; it follows that child's position, rotation and scale, so it is edited with Unity's normal Move/Rotate/Scale tools. Each box rotates freely (diagonal corridors, irregular rooms).
- Max 8 boxes per room: the dither node and the fullscreen blackout test every slot per pixel. Extra boxes are ignored with a warning.
- Unused shader slots get a matrix that maps every point to (2,2,2), outside the unit box and above its mid-plane, so the shaders loop over all 8 with no count uniform.
- A room with no box children keeps using its old single Room Center / Room Size box, so existing scenes work untouched. A context menu converts that box into a child.
- Picking between overlapping rooms compares summed box volume (overlap counted twice); only matters for nested rooms.
- Boxes of a nested config belong to that config, not to the parent room.

## Tried and ruled out
- A box list inside the config with custom Scene handles: needs a custom editor; child objects get handles for free.
- Boxes aligned to the room's rotation only: same shader cost as free rotation, less coverage.

## Watch out
- Unity fixes a global array's size the first time it is set: always pass the full 8-element matrix array.
- C# MaxRoomBoxes and the shaders' OVERVIEW_MAX_BOXES must match.

In the code: RoomOverviewFramingRules (OrientedBox, MaxRoomBoxes, Union*), RoomOverviewBox, RoomOverviewConfig.CollectBoxes / GetVisibleArea / ConvertRoomBoxToChild, RoomOverviewOutsideMask (_OverviewBoxesWorldToLocal, UnusedSlot), FloorDither.hlsl and S_RoomOverviewBlackout.shader (OVERVIEW_MAX_BOXES).
