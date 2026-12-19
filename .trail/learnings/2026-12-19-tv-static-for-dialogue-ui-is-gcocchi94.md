---
title: "TV static for dialogue UI is a Canvas-only shader that blends sprite to static with a slider and keeps the sprite's silhouette"
author: Gcocchi94
date: 2026-12-19
branch: feature/dialogue-style
cost: { minutes: 6, tokens: 54605 }
id: l-fcdaeffe
scope: repo
status: active
src: agent
touches:
  - TheLastEngineer/Assets/Scripts/Dialogue/Examples/UITVStatic.shader
  - TheLastEngineer/Assets/Scripts/Dialogue/Data/DialogueData.cs
  - TheLastEngineer/Assets/Scripts/Dialogue/UI/DialogueUI.cs
---

## Decided
- The TV static effect targets UGUI Images only (Canvas), like the other dialogue shaders, with stencil/RectMask2D support.
- One slider blends from the sprite (0) to pure black/white static (1); the sprite's alpha is always kept so the shape never changes.
- Grain is sized in screen pixels so it never stretches with the Image (Sliced/Tiled safe) and needs no helper script, unlike the glitch panel which needs a script for panel size.
- Written in HLSL with URP includes (project shader rule), even though the older dialogue glitch shaders are CG.
- No extras (scanlines, rolling bar, flicker): the user wanted only the animated dots.
Chosen by the user on 2026-12-19.
- A dialogue asset has two more optional style fields: portrait background sprite and portrait background material. Empty = what the prefab already has.
- The material goes through the portrait background's own glitch component, same as the dialogue panel: glitch materials keep animating, any other shader (e.g. the TV static one) is applied as-is with the glitch paused.
- The dialogue UI gets an explicit reference to the portrait background Image (wired in the prefab); if empty, the portrait background is simply not restyled.

## Tried and ruled out
- SpriteRenderer / world-space version: not needed, dialogue is Canvas UI.
- Static-only (sprite just as silhouette) and additive-over-sprite modes: covered by the blend slider instead.
- Assigning the material straight to the Image: the glitch would keep animating its old copy and the new material wouldn't show.
- Material only, no sprite: the user asked for the sprite too.
- Leaving the prefab reference for the user to drag by hand: wired in the prefab instead.

## Watch out
- Not yet verified in the Editor at creation time (2026-12-19): check the console on import.

In the code:
- Shader "UI/TVStatic" in TheLastEngineer/Assets/Scripts/Dialogue/Examples/UITVStatic.shader; example material UI_TVStatic.mat. Props: _Blend, _GrainSize, _Speed (frames/sec, default 24), _Contrast.
- Tests not run when added (Editor was open); no compile errors in the Editor log.

- DialogueData._portraitBackgroundSprite / _portraitBackgroundMaterial.
- DialogueUI._portraitBackgroundImage / _portraitBackgroundGlitch (empty glitch = UIGlitchPanel on that Image); shared static ApplyMaterial(image, glitch, custom, fallback) replaces ApplyDialoguePanelMaterial.
- Prefabs/Level/DialogueSystem.prefab: DialogueUI wired to BG_Portrait's Image and UIGlitchPanel. DialogueSystemCreator does not create BG_Portrait.
