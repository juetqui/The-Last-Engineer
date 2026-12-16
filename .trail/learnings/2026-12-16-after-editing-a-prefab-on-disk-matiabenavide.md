---
title: "After editing a prefab on disk while Unity is open, check again that Unity did not save its old version over it"
author: Matiabenavide
date: 2026-12-16
branch: fix/audio-mixer-routing
cost: { minutes: 1, tokens: 1287 }
id: l-c8e47bf6
scope: repo
status: active
src: agent
---

## Decided
- Before editing a prefab or scene outside the Editor, ask the user to close it there, as its own message and not as a line inside a plan.
- After Unity recompiles, check the file again before saying the change is applied.

## Tried and ruled out
- Checking the file only right after writing it: it was correct then, and Unity replaced it about two minutes later, so the user found the sliders unchanged.

## Watch out
- The overwrite is silent: the diff just goes back to what it was before the edit.
- Likely cause, not confirmed: the prefab was open in the Editor and was saved from memory after the recompile. Another prefab edited at the same moment kept its change.
- A scene that only holds an instance of a prefab needs no edit of its own; check the prefab.

In the code:
- The lost change was the script swap to `OptionsSlider` (Assets/Scripts/UI/Menus/OptionsSlider.cs), used by `OptionsPanel` (Assets/Scripts/UI/Menus/OptionsPanel.cs).
- Overwritten: Assets/Prefabs/Level/Pause Menu.prefab. Kept: Assets/Prefabs/Level/Main Menu Options.prefab, used by Assets/Scenes/BUILD SCENES/0 - MAIN MENU.unity
- Check: grep -c "<script guid>" "<prefab>"
