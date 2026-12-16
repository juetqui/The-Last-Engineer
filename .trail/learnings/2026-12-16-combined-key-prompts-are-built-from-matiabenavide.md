---
title: "Combined key prompts are built from the icon pack's own vector letters, except the vintage style, which is shrunk from its finished images"
author: Matiabenavide
date: 2026-12-16
branch: main
id: l-99a43e65
scope: repo
status: active
src: agent
touches:
  - TheLastEngineer/Assets/Scripts/Core/Utilities/InputPromptDatabase.asset
---

## Decided
- The WASD prompt exists in all five lettered keyboard styles, at the same canvas size as the single keys, as four separate keys. The Move action uses the Alt style, like the other keyboard prompts.
- Letters come from the pack's vector sheets so the typeface matches, and are drawn 20% larger relative to the key so they read at small sizes.
- Vintage is the exception: it is reduced from the finished single-key images and keeps the original letter proportion, because a larger W would touch the metal ring.

## Tried and ruled out
- Rendering Vintage from its vector sheet in a browser: the metal ring comes out flat white.

## Watch out
- Vintage is the least readable of the five at small sizes.
- The blank-key folder was left out on purpose: those keys have no letters.
- Not yet checked in Play Mode when this was written.

In the code: `TheLastEngineer/Assets/Art-2/Input Prompts/Keyboard_Mouse/<Style>/T_WASD_Key_<Style>.png` (128x128, 40 px keys), sources `T_Keyboard_Mouse_Key_*Sprite.svg` in each style folder, assigned in `TheLastEngineer/Assets/Scripts/Core/Utilities/InputPromptDatabase.asset` (action 0, keyboardMouse). Rendered with headless Edge; generator scripts were not kept.
