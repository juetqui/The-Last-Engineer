---
title: "The loading screen's invisible fade panel eats every click when it sits over the main menu's world-space pages"
author: Matiabenavide
date: 2026-12-09
branch: feature/mainmenu-levelloader
cost: { minutes: 5, tokens: 12936 }
id: l-03cafc11
scope: repo
status: active
src: agent
---

## Watch out
- Symptom: after adding the loading screen prefab to the main menu, no world-space menu page takes clicks.
- Cause: the loading canvas is Screen Space Overlay with a GraphicRaycaster, sorted above the menu. Its full-screen fade panel keeps Raycast Target on, and an Image at alpha 0 still receives raycasts, so it swallows every click after the fade-in ends.
- Not the event-camera problem of prefab menu pages (that one has a separate fix); check this first when the loading screen is in the scene.
- In levels it goes unnoticed because gameplay doesn't click UI.

## Decided
- Fix still to be chosen: enable the loading canvas raycaster only while a load is in progress (blocks clicks during fades), or turn off its raycasting entirely.

In the code:
- Assets/Prefabs/Level/Loading Canvas.prefab: Canvas m_RenderMode 0, GraphicRaycaster, child "Panel" Image (LevelLoader.loadingFade) anchors 0-1, m_RaycastTarget 1.
- Assets/Scenes/BUILD SCENES/0 - MAIN MENU.unity overrides the prefab's m_SortingOrder.
