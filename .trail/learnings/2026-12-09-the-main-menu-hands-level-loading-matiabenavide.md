---
title: The main menu hands level loading and its fades to the persistent level loader; the menu keeps its own fade only as a fallback
author: Matiabenavide
date: 2026-12-09
branch: feature/mainmenu-levelloader
cost: { minutes: 9, tokens: 74541 }
id: l-caaf34b4
scope: repo
status: active
src: agent
touches:
  - TheLastEngineer/Assets/Scripts/MainMenu/MainMenu.cs
---

## Decided
- Play in the main menu loads the level through LevelLoader (loading screen + elevator), right after the camera move. The menu no longer fades to black itself before loading.
- When a LevelLoader exists, the menu skips its own fade-in and hides its black screen: LevelLoader already fades in on boot (initialFadeDelay) and when coming back from a level. One fade in, one fade out.
- If no LevelLoader is in the scene, the menu logs a warning and falls back to its old fade + SceneManager.LoadScene, so Play never goes dead.
- The Loading Canvas prefab is added to the menu scene by hand in the Editor, not by editing the .unity file.

## Tried and ruled out
- Keeping the menu's 2 s fade-out and then calling SetScene: two fades in a row, and the loading canvas must sort above the menu's black screen or the elevator is hidden.
- Keeping both fade-ins (menu + LevelLoader): overlapping fades on boot; tuning initialFadeDelay only hides it.

## Watch out
- If you skip the menu fade-in, the menu's black Image must be set to alpha 0 and disabled, or it stays black over the menu.
- The loading canvas Sort Order must be above the menu canvases.
- LevelLoader is a DontDestroyOnLoad singleton: the copy in each scene destroys itself if one already exists, so having the prefab in every scene is fine.

In the code:
- Assets/Scripts/MainMenu/MainMenu.cs: Start (HideBlackScreen vs FadeTo(0)), MoveToPosAndFade -> LoadTargetLevel.
- Assets/Scripts/LevelLoader.cs: SetScene, Start initial fade.
- Prefab: Assets/Prefabs/Level/Loading Canvas.prefab; scene: Assets/Scenes/BUILD SCENES/0 - MAIN MENU.unity.
