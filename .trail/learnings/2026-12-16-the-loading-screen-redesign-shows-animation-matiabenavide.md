---
title: "The loading screen redesign shows animation only, and its six proposals are animated web wireframes that become layered PSDs once one is picked"
author: Matiabenavide
date: 2026-12-16
branch: feature/loading-screen-wireframes
cost: { minutes: 10, tokens: 197255 }
id: l-2c042a71
scope: repo
status: active
src: agent
touches:
  - TheLastEngineer/doc/ui/loading-screen/index.html
  - TheLastEngineer/Assets/Art/Images/PNGs/UI Ascensor.png
  - TheLastEngineer/doc/ui/buttons/Buttons_Wireframes_Preview.png
  - TheLastEngineer/doc/ui/options-menu/OptionsMenu_Preview.png
---

## Decided
- The loading screen stays animation only: no progress bar, level name or tips. The user chose this.
- Six proposals mixing redesigned elevators (cel-shaded front view, isometric, looking down the shaft) with new concepts (node core, glitch cycle, platform in transit). The winner is not chosen yet.
- They are built as animated HTML first and exported by layers to a PSD later. Each element is a named layer moved only with position, rotation, scale and opacity, so it can be exported and rebuilt in Unity.

## Tried and ruled out
- Elevator-only or new-concepts-only proposals: the user preferred a mix.
- Four options with a separate Figma SVG each, as in earlier wireframes: the user asked for six in HTML, then PSD.

## Watch out
- By calculation from the loader timings and clips (not checked in Play Mode), the fade to black covers most of the elevator's final drop on a fast load. Showing it would need a longer delay before the fade.
- The engineer in the wireframes is a generic placeholder, not the real character.

In the code: doc/ui/loading-screen/index.html, served by the ui-wireframes launch config at localhost:5179/loading-screen/; levelChangeDelay and fadeDuration in LevelLoader.
