---
title: "A manual dialogue switches to the UI input map and is passed with Click, so the player is always held and pause listens to that map too"
author: Matiabenavide
date: 2026-12-15
branch: feature/station-light-palette-color
cost: { minutes: 3, tokens: 19513 }
id: l-a27a3052
scope: repo
status: active
replaces: l-996ce835
src: agent
---

## Decided
Chosen by the user on 2026-12-15, replacing the earlier idea of passing lines with Interact.
- A dialogue that holds the player turns the gameplay input map off and the UI map on. Lines are passed with the UI Click action (left mouse button, gamepad South). It is the same lock the reactor cleaning sequence uses.
- A manual dialogue always holds the player, whatever its trigger says: Click only exists in the UI map, so without the switch the text would stay on screen forever. The trigger's block option only matters for automatic dialogues.
- The pause menu also listens to Pause in the UI map, so the player can pause during a dialogue and return to it.

In the code: `InputManager.UpdateActionMap(ActionMaps.UI)`, `InputManager.click`, `ReactorCleaningController.LockInput`, `PauseGameController`; `DialogueInputs.inputactions` is removed.

## Tried and ruled out
Neither was built:
- Passing lines with Interact plus a gameplay blocker: the user preferred switching maps.
- No pausing during dialogues.

## Watch out
- Switching maps does not stop the player by itself: the last movement value is kept while the gameplay map is off, so movement has to be zeroed and locked too.
- The camera look input is in the gameplay map, so the camera does not turn during a dialogue.

In the code: `InputHandler.Update` returns early when the Player map is disabled; `PlayerController._move` keeps its value.
