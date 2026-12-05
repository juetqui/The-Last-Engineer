---
title: "Room Overview Mode holds the player with an owner-keyed gameplay blocker in the input handler, not SetCanMove, and only raises a dedicated static camera's prio…"
author: Julián
date: 2026-12-04
branch: feature/room-overview-mode
cost: { minutes: 32, tokens: 592565 }
id: l-3c02c1e0
scope: repo
status: active
src: agent
touches:
  - TheLastEngineer/Assets/Scripts/Core/Insfrastructure/Services/Inputs/PlayerInputs.inputactions
  - TheLastEngineer/Assets/Scripts/Core/Insfrastructure/Services/Inputs/PlayerInputs.cs
  - TheLastEngineer/Assets/Scripts/Core/Utilities/InputPromptDatabase.cs
  - TheLastEngineer/Assets/Scripts/Player/Components/InputHandler.cs
  - TheLastEngineer/Assets/Scripts/Player/MVC/PlayerController.cs
  - TheLastEngineer/Assets/Scripts/Core/Utilities/Rules/RoomOverviewStateMachine.cs
  - TheLastEngineer/Assets/Scripts/Core/Utilities/Rules/RoomOverviewFramingRules.cs
  - TheLastEngineer/Assets/Scripts/Gameplay/RoomOverview/RoomOverviewConfig.cs
  - TheLastEngineer/Assets/Scripts/Gameplay/RoomOverview/ShadowsOnlyRendererOverride.cs
  - TheLastEngineer/Assets/Scripts/Gameplay/RoomOverview/RoomOverviewController.cs
---

## Decided
- Room Overview Mode (toggle Triangle/Y/Q) holds the player through InputHandler.AddGameplayBlocker/RemoveGameplayBlocker (a set keyed by owner). Movement, dash, interact, set, take, cancel and debug are swallowed while any blocker exists; the action maps stay enabled, so the toggle itself keeps working.
- A dedicated static CinemachineCamera is moved to the room's shot and raised above the live camera's priority (min 15, or live + 1 after a cinematic left gameplay at 20); exit drops it to 0. Gameplay cameras are never modified.
- Per-room duration and curve go through CinemachineCore.GetBlendOverride, chained like RoomCameraSwitcher, with a pending override valid for 2 frames.
- Rooms are found on press by point-in-box over a static registry of RoomOverviewConfig (smallest containing volume wins), not with triggers: there is no room system any more since the confiner triggers were removed.
- Ceilings are hidden by switching their renderers to ShadowsOnly, so lighting doesn't change.
- Two layers: shaders with the shared floor-dither node discard pixels outside the room box (globals _OverviewBoxWorldToLocal / _OverviewClip, faded with the camera blend curve); every other renderer whose bounds are fully outside goes ShadowsOnly at a transition threshold (0.5 by default).
- The shadow caster pass ignores the clip (SHADERPASS == SHADERPASS_SHADOWCASTER) so the outside keeps shadowing the room and its lighting doesn't change. This differs on purpose from floor dither, where hidden floors stop casting shadows.
- The overview publishes its own globals from the overview controller, separate from FloorDitherManager's floor/volume globals; unset = 0 = no clip.

## Tried and ruled out
- PlayerController.SetCanMove / InputHandler.DisableInputs: single shared flags; cinematic exit, respawn and the dialogue relay turn them back on unconditionally, and turning them on ourselves would release a lock owned by dialogue or inspection.
- Disabling individual InputActions: UpdateActionMap(Player) after pause re-enables every action in the map.
- Orthographic as default: the Brain has Lens Mode Override off and CM snaps projection mid-blend; perspective with a narrow FOV is the default, orthographic is opt-in per room.
- Tab binding: already bound to Debug (scene jump when the player's debug flag is on); Q is used instead.
- Fullscreen depth-based blackout: outside geometry above the room (beams, ceilings) would cover the room instead of revealing it, and transparents break.
- UI mask around the projected box: only a rectangle, still shows lower floors inside it.

## Watch out
- Incompatible states (dead, CanMove false, teleport/dissolve/cinematic state, cinematic playing, dialogue blocking, dashing, airborne) refuse entry; if one appears mid-overview the mode blends back. Death and level load force an instant cut.

In the code: Assets/Scripts/Gameplay/RoomOverview/ (RoomOverviewController, RoomOverviewConfig, RoomOverviewHud, ShadowsOnlyRendererOverride), Scripts/Core/Utilities/Rules/RoomOverview{StateMachine,FramingRules}.cs, InputHandler gameplay blockers, PlayerInputs.inputactions action ToggleRoomOverview.
- URP Lit objects crossing the box edge stay fully visible; move them to S_Objects to clip them.
- Restore order matters: the outside mask must restore before the manual ceiling list, or a ceiling outside the box stays ShadowsOnly.
- The object query runs once per transition (FindObjectsByType<Renderer>), not per frame; dedupe uses a HashSet because scenes have thousands of renderers.

In the code: Art-2/Shaders/Sub-Graphs/FloorDither.hlsl (FloorDither_OverviewFade), Scripts/Gameplay/RoomOverview/RoomOverviewOutsideMask.cs, RoomOverviewController.UpdateOutsideMask, RoomOverviewStateMachine.OverviewAmount.
