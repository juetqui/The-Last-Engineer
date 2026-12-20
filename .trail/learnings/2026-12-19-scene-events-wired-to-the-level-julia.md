---
title: "Scene events wired to the level's own loading screen do nothing when the player came from the main menu"
author: Julián
date: 2026-12-19
branch: main
cost: { minutes: 3, tokens: 94167 }
id: l-64fd75b0
scope: repo
status: active
src: agent
---

## Watch out
- Symptom: the final dialogue of the level doesn't load the main menu in a build, with no error in the player log. Pressing Play directly in the level works.
- Cause: the loader that survives is the main menu's. The level's copy destroys itself as a duplicate, so a UnityEvent wired to it in the Inspector has a destroyed target and Unity skips the call silently. Starting from the menu in the Editor should fail the same way.
- Found by reading code and scene data; not reproduced in Play Mode yet.
- Calls that go through the static instance (the pause menu's Menu button) are not affected.

## Decided
- Nothing applied yet. Proposed, waiting for the user's approval: deactivate the duplicate instead of destroying it, and have it forward load requests to the surviving loader. No scene edit needed.

## Tried and ruled out
- Wrong scene name or scene missing from the build list: both are correct, and the player logs lack the loader's "can't be loaded" error.
- Forwarding to the surviving loader while still destroying the duplicate: the call never reaches a destroyed target.

In the code:
- Assets/Scripts/LevelLoader.cs: Awake (Destroy of the duplicate), SetScene.
- Assets/Scenes/Build Scenes Tesis/DrillRooms.unity: "Dialogo1 (19)", DialogueTrigger._onDialogueCompleted -> LevelLoader.SetScene("0 - MAIN MENU").
- Assets/Prefabs/Go To Menu.prefab still names a scene "MainMenu" that is not in the build list; DrillRooms doesn't use it.
