---
title: "Cleaning feedback: the canvas cursor shrinks and spins and a radial filler fills per corruption hold; a cancelled hold reverses at cleaning speed, a removed co…"
author: Matiabenavide
date: 2026-12-08
branch: feature/inspection-cleaning-cursor-feedback
cost: { minutes: 12, tokens: 82757 }
id: l-7dace37d
scope: repo
status: active
replaces: l-d3ea3baa
src: agent
touches:
  - TheLastEngineer/Assets/Art-2/UI/Minigame_Buttons_BG.png
  - TheLastEngineer/Assets/Art-2/UI/Minigame_Buttons_BG.png.meta
  - TheLastEngineer/Assets/Art-2/UI/Minigame_Filler.png
  - TheLastEngineer/Assets/Art-2/UI/Minigame_Filler.png.meta
  - TheLastEngineer/Assets/Art-2/UI/Minigame_Filler_Completed.png
  - TheLastEngineer/Assets/Art-2/UI/Minigame_Filler_Completed.png.meta
  - TheLastEngineer/Assets/Prefabs/Level/InspectionSystem.prefab
  - TheLastEngineer/Assets/Scenes/TEST LEVELS/Mati/Mati_Testing.unity
  - TheLastEngineer/doc/ui/input-hud/InputHUD_Components.psd
  - TheLastEngineer/doc/ui/input-hud/InputHUD_PSD_Preview.png
---

## Decided
- The feedback tracks each corruption ("crystal") on its own: it goes 0→1 over one hold, not over the whole object's accumulated progress.
- A cancelled hold (released early) goes back at the cleaning speed, 1/HoldTimer per second, like the cleaning shader.
- A removed corruption goes back faster: it takes a fixed serialized time for the full 1→0, 0.15 s by default.
- At full progress the cursor is at scale 0.25 and rotated -360° on Z (both serialized).
- The radial filler is the HUD image "Clean Panel/Image/Image (1)" and stays in place.
- The canvas cursor is also used with mouse; the OS cursor is hidden during inspection.

## Tried and ruled out
- Animating only the gamepad virtual cursor: the OS cursor can't be scaled or rotated, so mouse players would get no feedback.
- Accumulated object progress for the cursor and filler: the user wanted each hold to read on its own.
- A speed multiplier for the fast reverse: the user preferred a fixed duration that doesn't depend on HoldTimer.

## Watch out
- On completion the remover fires OnCorruptionRemoved first. OnCorruptionHit(null) only comes later, when the button is released. That late release must not set the slow speed again, so Release is ignored once the hold has ended.
- Some scenes (2 - TUTO 2, 3 - HUB, NIVEL HUB EfectosVisuales) leave GamepadCursor._cursorTransform empty. With mouse those scenes keep the OS cursor.
- Removing the last corruption closes the inspection. The feedback resets instantly when IsInspecting goes false, because the canvas is hidden by disabling the Canvas component, so OnDisable never runs.

In the code: CleaningHoldProgress (UI.Rules: Press/Hold/Release/Complete/Tick/Reset), CleaningProgressFeedback on Clean Panel (_completeReverseDuration = 0.15), GamepadCursor.CursorTransform / FollowMouse; tests in CleaningHoldProgressTests.
