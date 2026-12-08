---
title: "Connection walls take their two shader colors from the glitch palette, the bright one boosted by a plain per-wall multiplier"
author: Matiabenavide
date: 2026-12-08
branch: feature/connection-indicator-view
cost: { minutes: 5, tokens: 51518 }
id: l-3cf31531
scope: repo
status: active
src: agent
touches:
  - TheLastEngineer/Assets/Scripts/Gameplay/Nodes/ParedFillConnection.cs
---

## Decided
- The wall fill shader's base color is the palette color for the connection's required glitch level; the alt color is that same color times a serialized multiplier (default 3), set per wall in the Inspector. The final emission is exactly that multiplier (user decision).
- The old corrupted/clean float was removed: the shader no longer has that property, two colors replaced it.

## Tried and ruled out
- Interpreting the "+3" as Unity HDR picker stops (x8): the user wanted a plain linear multiplier as a serialized field.
- Moving a stops-based helper into the palette: only this wall uses it.

## Watch out
- The multiplier is linear, so 3 matches the palette's own emission factor, not a +3 typed into the HDR color picker.

In the code: ParedFillConnection._altEmissionIntensity (3f) -> _ColorAlt = GlitchPalette.ColorFor(RequiredLevel) * it; _ColorDefault = ColorFor(RequiredLevel). Shader: S_ParedConnectionActive.shadergraph (_ColorDefault, _ColorAlt, _SliderFill).
