---
title: "A level's duplicate loading screen is switched off instead of destroyed, so scene events wired to it still load scenes"
author: Julián
date: 2026-12-20
branch: fix/level-loader-duplicate-events
cost: { minutes: 6, tokens: 111838 }
id: l-126a1fc3
scope: repo
status: active
replaces: l-64fd75b0
src: agent
touches:
  - TheLastEngineer/Assets/Art-2/AssetsFer/FBXs/Reemplazar/Prefabs/Mantenimiento/Props/MNT_Prop_13.prefab
  - TheLastEngineer/Assets/Art-2/Shaders/Shader Materials/M_Cristal 2.mat
  - TheLastEngineer/Assets/Art-2/Shaders/Shader Materials/M_Cristal 2.mat.meta
  - TheLastEngineer/Assets/Prefabs/Laser/Common/DoubleLaserContainer.prefab
  - TheLastEngineer/Assets/Prefabs/Laser/Common/LDoubleLaserContainer.prefab
  - TheLastEngineer/Assets/Prefabs/Laser/Common/LaserContainer.prefab
  - TheLastEngineer/Assets/Prefabs/Laser/Common/QuadLaserContainer.prefab
  - TheLastEngineer/Assets/Prefabs/Laser/Common/TripleLaserContainer.prefab
  - TheLastEngineer/Assets/Prefabs/Laser/Glitched/GlitcheableDoubleLaserContainer.prefab
  - TheLastEngineer/Assets/Prefabs/Laser/Glitched/GlitcheableLDoubleLaserContainer.prefab
---

## Decided
- When the main menu's loader survives into a level, the level's own copy is deactivated, not destroyed, and forwards load requests to the survivor. Approved by the user. It covers every event wired to a level's loader and needs no scene edit.

## Tried and ruled out
- Forwarding while still destroying the duplicate: Unity silently skips a UnityEvent whose target is destroyed, so the call never arrives.
- A separate component that calls the surviving loader: works, but every event must be rewired in the scene.
- Wrong scene name or scene missing from the build list: both were correct.

## Watch out
- Original symptom: the final dialogue didn't load the main menu in a build, with no error logged; pressing Play directly in the level worked. Test level events by entering from the menu.
- The cause was found by reading code and scene data. The fix compiles, but was not checked in Play Mode or a build when saved.

In the code:
- Assets/Scripts/LevelLoader.cs: Awake, SetScene.
- Assets/Scenes/Build Scenes Tesis/DrillRooms.unity: "Dialogo1 (19)", DialogueTrigger._onDialogueCompleted -> LevelLoader.SetScene("0 - MAIN MENU").
- Assets/Prefabs/Go To Menu.prefab names a scene "MainMenu" that is not in the build list; DrillRooms doesn't use it.
