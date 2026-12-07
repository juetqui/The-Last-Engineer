---
title: "The pause button can't close the pause menu because pausing switches to an action map without a Pause action; the menu animates its inner panel in unscaled time"
author: Matiabenavide
date: 2026-12-07
branch: main
cost: { minutes: 12, tokens: 57670 }
id: l-588dec38
scope: repo
status: active
src: agent
---

## Decided
- Closing the pause menu with the same button needs a Pause action (Esc / Start) added to the PauseUI action map; the user chose this over reusing PauseUI/Cancel.
- The open/close transition scales the root Canvas's single child panel (holds background, Menu and buttons), not the root.
- On resume, the game stays frozen (timeScale 0, PauseUI map, free cursor) until the shrink animation ends; pause input is ignored while a transition is running (user's choice, not reversing mid-tween).
- Reuse the existing UIScaleTween helper, adding an opt-in unscaled-time flag.

## Watch out
- Pause only lives in the Player map; UpdateActionMap(PauseUI) disables Player, so a second press never arrives.
- The root of the Pause Menu prefab is a Canvas: Unity drives its RectTransform scale, so tweening it does nothing.
- Time.timeScale is 0 while paused: PrimeTween tweens must use useUnscaledTime or they freeze.
- Config (ScreenPause system) also subscribes to pauseInput; check it isn't in gameplay scenes or two menus react.

In the code:
- Assets/Scripts/UI/PauseGameController.cs (PauseGame, SetTimescale), Assets/Scripts/Player/InputManager.cs (UpdateActionMap, OnEnable)
- Assets/Scripts/UI/UIScaleTween.cs, Assets/Scripts/UI/Screen Manager/Config.cs
- PlayerInputs.cs is generated from the .inputactions asset; edit the asset, not the class.
