---
title: "Hovering a menu control with the cursor also selects it, and the selection stays when the cursor leaves"
author: Matiabenavide
date: 2026-12-16
branch: fix/scanner-repeat-effect
cost: { minutes: 3, tokens: 80765 }
id: l-260e986e
scope: repo
status: active
src: agent
touches:
  - TheLastEngineer/doc/context/architecture-runtime.md
  - TheLastEngineer/doc/context/project-map.md
  - TheLastEngineer/doc/context/decisions.md
  - TheLastEngineer/.claude/rules/solid.md
  - TheLastEngineer/Assets/Scripts/UI/Menus/MenuPanel.cs
---

## Decided
Moving the cursor over a menu control selects it, so mouse and keyboard/gamepad share one highlighted control. When the cursor leaves to an empty area the selection stays (user's choice), so keyboard/gamepad continue from the last hovered control.
The menu page handles it for all its controls, reacting to pointer movement: a still mouse never steals the selection from keyboard/gamepad.

In the code: `MenuPanel.OnPointerMove` (`IPointerMoveHandler`), `Assets/Scripts/UI/Menus/MenuPanel.cs`.

## Tried and ruled out
- Clearing the selection when the cursor leaves: keyboard/gamepad would have nothing selected and need a recovery step.
- Reacting to pointer enter on the page: not used because the page is not notified again when the cursor moves between its children.

## Watch out
- Only controls inside a `MenuPanel` get this; a canvas with buttons outside one does not.
- Selection is not changed while dragging (sliders), and disabled controls are ignored.
- Compiled only; not yet checked in Play Mode when this was written.
