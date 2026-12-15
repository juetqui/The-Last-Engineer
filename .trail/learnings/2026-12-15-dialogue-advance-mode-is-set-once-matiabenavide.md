---
title: "Dialogue advance mode is set once per dialogue, not per line, and every existing dialogue waits for player input while blocking movement"
author: Matiabenavide
date: 2026-12-15
branch: feature/station-light-palette-color
cost: { minutes: 1, tokens: 1555 }
id: l-82991d72
scope: repo
status: active
src: agent
---

## Decided
Chosen by the user on 2026-12-15.
- The advance mode (manual or automatic) belongs to the whole dialogue, not to each line: the user does not want to set it line by line.
- All existing dialogues are meant to be manual, including the short fall lines, so the player always has to pass them.
- Dialogue triggers block player movement. Otherwise the player walks on with the text on screen and later dialogues pile up in the queue. Blocking also stops the gamepad advance button from opening Room Overview, which shares that button.

In the code: `_advanceMode` belongs on `DialogueData`, not `DialogueLine`; `_blockPlayerMovement` is set on the triggers of `Dialogos.prefab`.

## Tried and ruled out
Options not chosen, none was tried:
- Keeping the fall lines automatic and only the intro and tutorials manual: the user wants all of them manual.
- Keeping everything automatic and switching dialogues by hand later.
- Leaving movement free during manual dialogues.

## Watch out
- In manual mode the per-line delay is the time during which input is ignored, so delays tuned for automatic lines (up to 2.3 s) make the button feel dead. Keep it around 0.2 s.
- Disabling the skipping of automatic lines does not make lines wait for input; it only stops the player from skipping them.

In the code: `_delayBeforeAdvance` on `DialogueLine`, `_allowSkippingAutomaticLines` on `DialogueManager`.
