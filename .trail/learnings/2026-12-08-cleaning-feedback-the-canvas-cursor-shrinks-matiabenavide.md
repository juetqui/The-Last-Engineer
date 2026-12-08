---
title: "Cleaning feedback: the canvas cursor shrinks and spins and a radial filler fills per corruption hold, reversing at fill speed, also with mouse"
author: Matiabenavide
date: 2026-12-08
branch: main
cost: { minutes: 4, tokens: 77180 }
id: l-d3ea3baa
scope: repo
status: active
src: agent
---

## Decided
- The cleaning feedback is per corruption (0→1 over the hold), not the whole object's accumulated progress. On release or when the corruption is removed, it goes back to its starting values at the same speed it filled (rate 1/HoldTimer), like the cleaning shader does.
- The cursor goes down to scale 0.25 and rotates -360° on Z at full progress. Both values are serialized.
- The radial filler is the HUD image "Clean Panel/Image/Image (1)" (Filled Radial 360). It stays in place; it doesn't follow the cursor.
- The canvas cursor is used with mouse too (the OS cursor is hidden during inspection), so the animation shows with both control schemes.

## Tried and ruled out
- Animating only the gamepad virtual cursor: with mouse the OS cursor can't be scaled or rotated, so mouse players would see no feedback on the cursor.
- Accumulated object progress for the cursor/filler: the user wanted each hold to read on its own.

## Watch out
- Some scenes (2 - TUTO 2, 3 - HUB, NIVEL HUB EfectosVisuales) leave GamepadCursor._cursorTransform empty. Keep the OS cursor visible when it's null, or those scenes lose their cursor.
- Removing the last corruption closes the inspection, so that last reverse can't be seen. Reset the feedback instantly when the canvas closes.

In the code: CorruptionRemover events OnCorruptionHit / OnHittingCorruption / OnCorruptionRemoved; GamepadCursor.RefreshCursorVisibility; CleaningProgressShader is the pattern to mirror (unscaled time, MoveTowards).
