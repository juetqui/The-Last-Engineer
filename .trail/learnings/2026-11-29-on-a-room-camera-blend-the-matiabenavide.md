---
title: "On a room camera blend the player must end centered (deadzone shrinks with blend progress) and movement keeps the old camera's direction for the whole blend, t…"
author: Matiabenavide
date: 2026-11-29
branch: main
cost: { minutes: 14, tokens: 84266 }
id: l-5d74435e
scope: repo
status: active
src: agent
touches:
  - TheLastEngineer/Assets/Scripts/Core/Utilities/UnionConfiner3D.cs
---

## Decided
- Planned, not implemented yet (2026-11-29). When a room trigger switches cameras with a blend, the incoming camera's composer deadzone and damping shrink to 0 with blend progress (reaching 0 a bit before the end), so the player is exactly at screen center when the blend ends; then the authored values are restored (no jump: center is inside the deadzone).
- Centering wins over the confiner. Nothing needs disabling: the union confiner corrects position at the Body stage and the rotation composer aims after it, so a zero deadzone centers the player whatever the confinement.
- Center on both screen axes.
- Movement/dash basis: during the whole blend always use the previous camera's direction (regardless of stick released or turned); when the blend ends, interpolate to the live camera's direction over a configurable duration. A second room switch mid-blend keeps the original direction; a switch during the ease-out starts from the interpolated one. Cuts (respawn) switch immediately.
- This replaces the earlier rule "keep the old basis while the input stays held, release on stick release or big direction change".

## Tried and ruled out
- Deadzone at 0 for the whole blend: works but feels glued to the player; user chose the progressive shrink.
- Recentering after the blend ends: centered a moment late, not at the end.
- Keeping the old hold rule alongside the blend hold: user chose to replace it.
- Instant basis switch at blend end: can turn the player around mid-step; user chose interpolation.

## Watch out
- The Brain creates the blend on its next update after the priority change, so for one frame "no active blend" is visible; the switcher needs a pending flag or the hold releases early.
- A cinematic (priority 20) interrupting the blend must end the hold (check ActiveBlend's CamB is still the room camera), or it gets stuck.
- Damping must also go to 0, otherwise the composer lags and leaves a residual offset at t=1.
- Advance the basis interpolation once per frame (a Tick in Update), not inside Resolve, which movement and dash both call.

In the code: Assets/Scripts/Core/Utilities/RoomCameraSwitcher.cs (add IsBlendingToActive, isCut on ActiveCameraChanged), new BlendCenteringExtension (CinemachineExtension, PrePipelineMutateCameraStateCallback) + BlendCenteringRules, Assets/Scripts/Player/Rules/CameraBasisHold.cs (Live/Holding/BlendingOut), PlayerController.ResolveCameraBasis/HandleCameraChanged, PlayerData (CameraBasisBlendOutDuration; drop CameraHoldReleaseThreshold/RetargetAngle). Room camera composer: deadzone 0.6x0.7, damping 0.25, CenterOnActivate in Assets/Prefabs/Level/CameraContainer.prefab.
