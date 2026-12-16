---
title: Player input is held from the moment a scene load is requested until the new scene has finished fading in
author: Matiabenavide
date: 2026-12-16
branch: fix/block-inputs-while-loading
cost: { minutes: 6, tokens: 133374 }
id: l-cd6cee21
scope: repo
status: active
src: agent
---

## Decided
While a scene loads asynchronously the player has no input at all: gameplay, camera, pause and UI. It is held as soon as the load is requested (before the fade to black) and given back only when the new scene has fully faded in. The user chose the end of the fade so nobody moves or pauses blind.

The whole action maps are switched off by their owner, and map changes requested meanwhile (a dialogue in the new scene, for example) are remembered and applied on release. The new scene's input manager starts held if the load is still running.

In the code: LevelLoader.LoadingStarted / LoadingFinished; InputManager.HoldInputs / ReleaseInputs; InputHandler.StopMovement; LevelLoader.BlockUIInput.

## Tried and ruled out
- Giving input back when the new scene activates: the screen is still black and fading.
- Relying on the existing loading event that unhooks the player's actions: it fires after the fade to black, leaves movement, camera, pause and Room Overview active, and a respawn hooks the actions again. It is kept as is because respawn and Room Overview need that timing.
- Disabling the EventSystem to block UI: EventSystem.current becomes null and the menus use it. Only its input module is disabled.

## Watch out
- Switching the Player map off doesn't clear the last movement direction; it has to be zeroed or the player keeps walking.
- Legacy UnityEngine.Input reads (LevelSelector's number keys) bypass the maps and need their own check of LevelLoader.IsLoading.
- A scene name that can't be loaded is rejected before holding the input, otherwise it would never come back.
- When saved, this had not been compiled or checked in Play Mode.
