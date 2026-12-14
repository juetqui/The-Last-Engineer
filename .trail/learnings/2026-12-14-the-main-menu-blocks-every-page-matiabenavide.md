---
title: "The main menu blocks every page except the one the camera looks at, through the menu navigator; other pages stay visible but take no input"
author: Matiabenavide
date: 2026-12-14
branch: fix/mainmenu-page-blocking
cost: { minutes: 21, tokens: 132944 }
id: l-1377399d
scope: repo
status: active
replaces: l-1c91c2aa
src: agent
touches:
  - TheLastEngineer/Assets/Scripts/MainMenu/MainMenu.cs
---

## Decided
- The main menu drives its pages with MenuNavigator + MenuPanel again (reverting the 12/12 "pages are plain always-clickable canvases" decision). The user confirmed the blocking was wanted behavior: only the page the camera arrives at takes clicks and keyboard/gamepad navigation, and its first control is selected on arrival.
- Pages out of view stay visible but blocked (MenuPanel _hiddenAlpha = 1, no fade), not hidden.
- Level loading stays with LevelLoader (no menu fade); Play locks the navigator and sets _isLeaving.
- Leaving the Options page saves the settings (OptionsPanel.Commit), found through the leaving page's components, not a serialized reference.

## Tried and ruled out
- A lighter toggle inside MainMenu (pose <-> CanvasGroup pairs): duplicates what MenuNavigator already does and tests.
- SetActive on the off-screen canvases: the pages must stay visible as the camera passes them.
- A serialized OptionsPanel field on MainMenu: the Options page is a prefab instance, so the scene needs a stripped fileID that only Unity computes; a GetComponent lookup on the leaving MenuPanel avoids hand-made IDs.

## Watch out
- The 12/12 problem still applies: MenuPanel.Awake snaps every page hidden and blocked; only the navigator unblocks them. A page with MenuPanel that is not in MainMenu._stops never takes input.
- Every page button must call GoToPanel(MenuPanel), not a camera-only method. The Options Back button's OnClick is a prefab-instance override in the scene.
- The scene's Options instance must NOT remove the prefab's MenuPanel (m_RemovedComponents).

In the code:
- Assets/Scripts/MainMenu/MainMenu.cs: GoToPanel, _startPanel, _stops (PanelStop), ShareEventCamera, OptionsOf, MoveToPosAndFade.
- Scene "0 - MAIN MENU.unity": MenuPanel on Menu (989775747), Play (2050803710), Credits (1604980561); Options = stripped 6456593494372882601.
