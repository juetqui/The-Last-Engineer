---
title: "The overview's fullscreen blackout keeps a pixel when its view ray crosses the room box, not when its depth point is inside it"
author: Julián
date: 2026-12-06
branch: main
cost: { minutes: 36, tokens: 761704 }
id: l-8e7ea681
scope: repo
status: active
src: agent
touches:
  - TheLastEngineer/Assets/Scenes/Build Scenes Tesis/DrillRooms.unity
  - TheLastEngineer/Assets/Art-2/Shaders/Sub-Graphs/FloorDither.hlsl
  - TheLastEngineer/Assets/Scenes/Build Scenes Tesis/DrillRooms Juli.unity
  - TheLastEngineer/Assets/Scripts/Core/Insfrastructure/Services/Inputs/PlayerInputs.cs
  - TheLastEngineer/Assets/Scripts/Core/Insfrastructure/Services/Inputs/PlayerInputs.inputactions
  - TheLastEngineer/Assets/Scripts/Core/Utilities/InputPromptDatabase.asset
  - TheLastEngineer/Assets/Scripts/Core/Utilities/InputPromptDatabase.cs
  - TheLastEngineer/Assets/Scripts/Core/Utilities/Rules/RoomOverviewFramingRules.cs
  - TheLastEngineer/Assets/Scripts/Core/Utilities/Rules/RoomOverviewFramingRules.cs.meta
  - TheLastEngineer/Assets/Scripts/Core/Utilities/Rules/RoomOverviewStateMachine.cs
---

## Decided
- The Room Overview blackout pass reconstructs the near-plane point and the depth hit point of each pixel and runs a slab test of that segment against the room box; only pixels whose ray never crosses the box fade to the outside color.
- Whole renderers outside the room box go ShadowsOnly only when the state is Overview (fully in) and come back as the exit starts. Before, a 0.5 threshold made them pop in the middle of the zoom; the fullscreen blackout pass already fades them to black progressively, so switching at the ends is invisible.
- The blackout keeps a pixel when its hit point is inside the box OR the near->hit segment exits through the box's bottom face.
- The blackout pass's inside test uses the box footprint (local xz) for the hit point, ignoring height, plus the existing "ray leaves through the bottom face" rule. In a top-down view, anything over the room's floor plan reads as the room; the 3D test blacked out strips inside the cyan square in DrillRooms (box 141.5 x 217.2 x 153.6).
- Pixels with depth: inside if the hit point's local xz is within the box footprint. Pixels at far depth (sky, void, transparents over them): inside if the ray crosses the box's mid-height plane within the footprint.

## Tried and ruled out
- Testing only the reconstructed depth point: everything inside the room that doesn't write depth (laser beams, glows, the fog seen under the room's open floor) reads the far background depth, so it was blacked out together with the outside.
- "Ray intersects the box anywhere": with a tall box (~96 units) and a perspective camera, rays entering through the top and leaving through a side counted as inside, leaving a wide halo of visible level around the room.
- "Ray leaves through the bottom face": the DrillRooms box reaches ~93 units under the floor, so with the perspective overview camera rays through floor gaps left it through a side, and the void inside the room went to the outside color (seen by setting Outside Color to red).

## Watch out
- Use step() for the component-wise sign; the vector ternary isn't accepted by DXC (HLSL 2021).

In the code: Art-2/Shaders/ShaderScript/S_RoomOverviewBlackout.shader (SegmentHitsUnitBox), used by a Full Screen Pass Renderer Feature on TheLastEngineerHQ_Renderer.
- Without the Full Screen Pass feature installed, outside URP Lit objects still pop at the start/end of the transition.
- The box bottom should sit slightly below the floor, or the floor itself is darkened.

In the code: RoomOverviewOutsideMask.SetAmount(amount, bool hideObjects); RoomOverviewController.UpdateOutsideMask passes State == Overview; S_RoomOverviewBlackout.shader SegmentCrossesBottomFace.
- The real cause of those strips was not confirmed in Play Mode. If they persist, set the controller's Outside Color to red: strips that turn red come from this pass; strips that stay black come from elsewhere (kept outside shadows, wall caps, the floor dither hiding upper geometry).

In the code: S_RoomOverviewBlackout.shader IsInsideFootprint.
- Black strips across the room that stay black with a red Outside Color are interior wall tops (art), not this pass.

In the code: S_RoomOverviewBlackout.shader CrossingAtMidPlane, FAR_DEPTH_EPSILON.
