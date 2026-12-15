---
title: "Node-spawning cheat codes stay active in release builds, and drop the node in front of the player"
author: Matiabenavide
date: 2026-12-15
branch: feature/station-light-palette-color
cost: { minutes: 1, tokens: 23908 }
id: l-f453856c
scope: repo
status: active
src: agent
---

## Decided
- The cheat that spawns a node in a chosen glitch state works everywhere, final builds included. The user chose this explicitly; it is not a forgotten debug gate.
- The node appears loose at the player's drop point, so it also works with another node in hand.
- It lives in its own component beside the player controller, which already has too many responsibilities.

## Tried and ruled out
- Limiting it to the Editor and development builds (the recommended option) or to the Editor only: the user picked always on. No reason was given.
- Putting the node straight into the player's hand: not chosen; it would need a rule for when a node is already held.

## Watch out
- The keys are read outside the Player action map, so death, pause, cinematics and Room Overview have to be checked by hand.
- D also moves the player right, and AltGr may count as Ctrl+Alt on Spanish keyboards.
- This is a second caller allowed to set a glitch state, only on a node it has just spawned and before its Start.
- When saved, it compiled but had not been tried in Play Mode and the EditMode suite had not run.

In the code:
- Assets/Scripts/Player/Components/PlayerNodeCheats.cs: Ctrl+Alt+D Clean, Ctrl+Alt+I Intangible, Ctrl+Alt+G Glitched
- Wired in Assets/Prefabs/Level/NEW Player.prefab; spawns at PlayerNodeHandler.DropPosition; state set with GlitchComponent.SetState
