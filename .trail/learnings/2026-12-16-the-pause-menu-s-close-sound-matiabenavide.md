---
title: "The pause menu's close sound plays only when closing with Esc or Start; the Resume button keeps just its click"
author: Matiabenavide
date: 2026-12-16
branch: fix/block-inputs-while-loading
cost: { minutes: 4, tokens: 63562 }
id: l-15c5970f
scope: repo
status: active
src: agent
---

## Decided
- Closing the pause menu with Esc/Start plays a close sound as the shrink animation starts, matching the open sound. The Resume button plays only its usual click (user's choice).

## Tried and ruled out
- Resume playing only the close sound (removing its click), or click and close layered together: offered, the user preferred only the click.
- Playing the sound when the menu finishes closing: offered, the user preferred the start, so it answers the press at once.

## Watch out
- All menu sounds share one AudioSource and each new one replaces the previous. Resume closes the menu first and clicks second, so a close sound placed in the shared resume method would be cut off by the click.
- Compiled only; not yet heard in Play Mode when this was written.

In the code:
- Assets/Scripts/UI/PauseGameController.cs (OnPauseInput, not ResumeGame), Assets/Scripts/UI/UIButtonsManager.cs (PlaySoundCloseMenu, PlayTargetSound)
- closeMenuSound on Assets/Prefabs/Level/Pause Menu.prefab = close_tutorial_canvas.wav
