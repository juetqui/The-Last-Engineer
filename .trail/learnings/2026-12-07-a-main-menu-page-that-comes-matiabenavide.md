---
title: "A main menu page that comes from a prefab shows but takes no input: the menu camera isn't tagged MainCamera, so the page needs the event camera handed to it at…"
author: Matiabenavide
date: 2026-12-07
branch: feature/pause-menu-toggle-tween
cost: { minutes: 27, tokens: 760712 }
id: l-18226a32
scope: repo
status: active
src: agent
touches:
  - TheLastEngineer/.claude/launch.json
  - TheLastEngineer/Assets/Art-2/UI/Button_Main_Menu.png
  - TheLastEngineer/Assets/Art-2/UI/Button_Main_Menu.png.meta
  - TheLastEngineer/Assets/Art-2/UI/Button_Pause_Menu_ALT.png
  - TheLastEngineer/Assets/Art-2/UI/Button_Pause_Menu_ALT.png.meta
  - TheLastEngineer/Assets/Scenes/BUILD SCENES/0 - MAIN MENU.unity
---

## Decided
- The main menu's world-space pages raycast through their Canvas event camera. The three original pages have the menu camera assigned by hand. A page that comes from a prefab can't reference the scene camera, and since the menu camera isn't tagged MainCamera, Camera.main is null and the page gets no raycasts: it shows, but nothing can be clicked or selected.
- MainMenu hands the start page's event camera at Start to every world-space page in its stops that has none, so new prefab pages work without a scene override.

## Watch out
- Don't tag the menu camera MainCamera as a fix without checking other scripts that use Camera.main in that scene.
- When copying values onto a prefab instance's button, check Target Graphic: one Back button ended up pointing at another page's button image.

In the code:
- MainMenu.ShareEventCamera (Assets/Scripts/MainMenu/MainMenu.cs); pages = MainMenu._stops.
- Scene: "0 - MAIN MENU.unity", camera GO "Camera" (Untagged); Menu/Play/Credits canvases have m_Camera set, "Main Menu Options" (prefab) does not.
