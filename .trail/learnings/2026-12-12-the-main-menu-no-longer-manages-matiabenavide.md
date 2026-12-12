---
title: "The main menu no longer manages its pages: it only moves the camera and asks the level loader for the scene; pages are plain always-clickable canvases"
author: Matiabenavide
date: 2026-12-12
branch: feature/mainmenu-camera-only
cost: { minutes: 17, tokens: 100899 }
id: l-1c91c2aa
scope: repo
status: active
src: agent
touches:
  - TheLastEngineer/Assets/Scripts/MainMenu/MainMenu.cs
  - TheLastEngineer/Assets/Scripts/UI/Menus/OptionsPanel.cs
  - TheLastEngineer/Assets/Scripts/UI/Menus/MenuPanel.cs
---

## Decided
- MainMenu only moves the camera between page poses and calls LevelLoader.SetScene on Play. No MenuNavigator, no MenuPanel, no fades in the main menu.
- Input during camera travel is blocked by a single _isMoving flag in MainMenu (camera logic, not page logic); after Play it stays locked (_isLeaving).
- All fades belong to LevelLoader. Without a LevelLoader the menu logs an error and calls SceneManager.LoadScene directly, with no fade.
- OptionsPanel no longer requires MenuPanel: the main menu's Options instance has its MenuPanel removed; the Pause Menu keeps its own MenuPanel and navigator.
- The Options page's event camera is a scene override on the prefab instance (a scene instance can reference the scene camera); ShareEventCamera was removed.

## Tried and ruled out
- Keeping MenuPanel on the main menu pages: MenuPanel.Awake calls SnapHidden, which turns blocksRaycasts off, so with no navigator to unblock them the pages take no clicks.
- Keeping MenuPanel on Options and calling Unblock at start: leaves page management in the menu, which this change removes.
- Removing MenuPanel from the Main Menu Options prefab itself: affects every other use of the prefab; the scene-instance removal is enough.
- Keeping the menu's own fade as a fallback: two fade systems for one job.

## Watch out
- There were 6 GoToPanel buttons, not 5: the Options Back button's OnClick is a prefab-instance override in the scene. All must be rewired to MoveToPos with the page pose (MenuPos, PlayPos, OptionPos, CreditsPos) in the Editor, or they go dead silently.
- In the main menu nobody calls OptionsPanel.Commit(), so options changed there are probably not saved.

In the code:
- Assets/Scripts/MainMenu/MainMenu.cs: MoveToPos, MoveToPosAndFade, LoadTargetLevel, _isMoving/_isLeaving.
- Assets/Scripts/UI/Menus/OptionsPanel.cs: RequireComponent(MenuPanel) removed; Panel is null without one.
- Scene: Assets/Scenes/BUILD SCENES/0 - MAIN MENU.unity (Menu/Play/Credits Canvas, Main Menu Options instance, black "Image").
