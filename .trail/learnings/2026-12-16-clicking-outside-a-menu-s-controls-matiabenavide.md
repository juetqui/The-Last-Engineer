---
title: "Clicking outside a menu's controls keeps the last selected one; the menu page turns off background deselect from code"
author: Matiabenavide
date: 2026-12-16
branch: fix/scanner-repeat-effect
cost: { minutes: 2, tokens: 11857 }
id: l-378e3e24
scope: repo
status: active
src: agent
---

## Decided
A click on an empty area of a menu must not clear the selection, so keyboard/gamepad always have a control to continue from. The menu page turns the input module's background deselect off each time it is enabled, so every scene that uses the page gets it.

In the code: `MenuPanel.KeepSelectionOnBackgroundClick`, called from `Unblock`, sets `InputSystemUIInputModule.deselectOnBackgroundClick = false` (`Assets/Scripts/UI/Menus/MenuPanel.cs`).

## Tried and ruled out
- Unticking "Deselect On Background Click" on each scene's EventSystem: it has to be repeated in every new scene and is easy to forget.

## Watch out
- The option belongs to the scene's EventSystem: it stays off for every canvas in that scene, also after the menu closes.
- It overrides whatever the Inspector says once a menu page opens.
- Compiled only; the cause and the fix were not yet checked in Play Mode when this was written.
