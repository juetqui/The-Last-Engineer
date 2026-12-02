---
title: "Proximity shake/rumble zone scales from the entry trigger's distance to the objective, closer is stronger, shaken with continuous impulses"
author: Matiabenavide
date: 2026-12-02
branch: main
cost: { minutes: 11, tokens: 59209 }
id: l-9878acb8
scope: repo
status: active
src: agent
---

## Decided
- Intensity goes from a serialized minimum to a serialized maximum, and it is stronger the closer the player is to the objective (hot/cold).
- The reference distance for the minimum is fixed: the distance from the entry trigger's position to the objective. It is not recalculated on each entry, and there are no authored min/max distances.
- Camera shake uses a CinemachineImpulseSource that emits continuously, with force scaled by distance. It does not raise Perlin noise on the live camera.
- Effects fade out on the exit trigger, on death and on pause (rumble). On respawn they resume if the player is inside the room bounds.
- A public stop method is the hook for a future singleton (objective found). Nothing more is scaffolded for now.

## Tried and ruled out
- Authored min/max distances per room: the user preferred the entry trigger as the reference.
- Recalculating the reference on every entry: replaced by the fixed entry-trigger position.
- Adding amplitude on top of the active camera's Perlin: the user chose impulses. Some cameras already use Perlin for idle sway (base amplitude 0.1).

## Watch out
- Impulses only show on cameras with a CinemachineImpulseListener on the same channel (CameraContainer uses ChannelMask 1).
- Other systems (GlitchTransferHandler, CorruptionRemover) call RumblePulse/StopRumble and can cut a continuous rumble, so re-apply it every frame while the zone is active.
- PauseMenu only sets Time.timeScale = 0 and raises no event, so one has to be added for rumble to stop on pause.

In the code: InputManager.RumblePulse/StopRumble, PlayerController.OnDied/OnRespawned, PauseMenu.PauseGame/ResumeGame, Assets/Prefabs/Level/CameraContainer.prefab.
