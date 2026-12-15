---
title: "Dialogues are passed with the player's own Interact action, and a dialogue that holds the player blocks every gameplay action, not just walking"
author: Matiabenavide
date: 2026-12-15
branch: feature/station-light-palette-color
cost: { minutes: 10, tokens: 72695 }
id: l-996ce835
scope: repo
status: active
src: agent
---

## Decided
Chosen by the user on 2026-12-15.
- The player passes dialogue lines with the same Interact action used in gameplay, not with a separate dialogue action. If Interact is rebound, dialogues follow it.
- While a dialogue holds the player, walking, dash, interact, set and take are all blocked. Interact then only passes the line. Without this, one press would pass the line and also grab a node or play the empty-hand error.
- The block uses the owner-keyed gameplay blocker that Room Overview introduced, so a respawn or a cinematic ending cannot lift it early.
- The separate dialogue input asset is removed instead of being kept unused.

In the code: `InputManager.Instance.interactInput` (E / gamepad South) read by `DialogueManager`; `InputHandler.AddGameplayBlocker` / `RemoveGameplayBlocker` for the hold; `DialogueInputs.inputactions` is the asset to remove.

## Tried and ruled out
Options not chosen, none was tried:
- Blocking only Interact and leaving dash, set and take free during dialogues.
- Keeping the old dialogue input asset in the project without using it.
- Pointing the dialogue at the Interact action through an asset reference: the input manager creates its own copy of the actions, so the reference would be a different instance from the one gameplay and pause enable and disable.

## Watch out
- `SetCanMove(false)` alone only stops walking: interact and dash do not check it.
- A dialogue whose trigger does not block movement gets both effects from one Interact press: it passes the line and interacts.
- Interact belongs to the Player action map, so dialogues cannot be passed while the pause menu or an inspection has that map disabled.

In the code: `PlayerController.OnInteractPressed` and `OnDashPressed` do not read `_canMove`; `InputManager.UpdateActionMap` switches the maps.
