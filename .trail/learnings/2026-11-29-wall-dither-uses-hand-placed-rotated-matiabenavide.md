---
title: "Wall dither uses hand-placed rotated boxes that turn on while they cross the camera-to-player line, sharing the floor dither globals"
author: Matiabenavide
date: 2026-11-29
branch: feature/wall-dither
cost: { minutes: 7, tokens: 79811 }
id: l-9f57eb10
scope: repo
status: active
src: agent
---

## Decided
- Walls between camera and player are dithered by hand-placed rotated boxes (OBB). A box turns on by itself while the segment camera -> player center crosses it; no separate trigger.
- Up to 4 boxes dithered at once (fixed shader array, like the 4 floors).
- Opacity, ease and duration are global, in the floor dither manager, which stays the only publisher of dither globals.
- Per pixel, floor and volume fades combine as max: the more hidden wins.
- X-Ray treats dithered walls like dithered floors (discarded in the occluder pass).
- No exclusions: anything inside an active box dithers, player and carried nodes included. Authors keep boxes tight to the wall.

## Tried and ruled out
- Dynamic volume rebuilt each frame between camera and player: dropped in favor of authored boxes.
- Axis-aligned boxes: diagonal walls need rotation.
- Per-volume opacity/transition: kept global for simplicity.
- Per-material "ignore volume dither" toggle, or skipping pixels near the player: user chose no exclusions.
- Checking several body points (feet/center/head): user chose center only.

## Watch out
- Status: planned, not implemented yet (2026-11-29).
- A segment grazing a box face may flicker on/off; add a deactivation margin only if the transition doesn't hide it.

In the code:
- Planned globals: _DitherVolumeWorldToLocal (float4x4[4], SetGlobalMatrixArray), _DitherVolumeFade (float4).
- Only Assets/Art-2/Shaders/Sub-Graphs/FloorDither.hlsl changes on the shader side; fade = max(floor, volume).
- Segment/box test and slot logic go in Floor.Rules (noEngineReferences) so EditMode tests cover them.
