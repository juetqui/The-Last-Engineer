---
title: "The mouse pointer shows only in pause and the main menu while playing with keyboard and mouse; using a gamepad hides it, and Esc only closes an inspection"
author: Matiabenavide
date: 2026-12-16
branch: fix/block-inputs-while-loading
cost: { minutes: 14, tokens: 149398 }
id: l-42a002f6
scope: repo
status: active
src: agent
---

## Decided
Rules set by the user (hidden always means hidden and centered):
- Using a gamepad hides the pointer. "Using" is a button or stick, not just being plugged in.
- With keyboard and mouse it hides on resume, when a scene load starts and when a level finishes loading; it shows while paused and stays visible when clicking outside the pause buttons.
- When the scene that finishes loading is the main menu, it shows with keyboard and mouse.
- During an inspection Esc only closes the inspection; a second press pauses. Start on the gamepad still pauses there.

## Tried and ruled out
Options the user was offered and didn't pick:
- Hiding after every load, main menu included: the player would have no pointer for its buttons.
- Showing it in the main menu only after the mouse moves.
- Hiding whenever a gamepad is connected: it punishes mouse players with one plugged in.
- Esc only pausing during an inspection (needs another cancel key), or leaving Esc as it is.

## Watch out
- Inspection is the exception to centering: a locked pointer freezes the mouse position and the player can't aim.
- Esc is bound to both cancel and pause in the UI map. Don't remove the pause binding: dialogues use it.
- Why clicking outside the pause buttons hides the pointer is not confirmed; the suspect is the control scheme change.
- When saved, this was agreed but not implemented; the implementation plan was awaiting approval.

In the code: GamepadCursor.RefreshCursorVisibility and OnControlsChanged; PauseGameController (PauseGame, RestoreCursor, GoToScene); InputDeviceDetector; PlayerInputs.inputactions (UI/Cancel, UI/Pause).
