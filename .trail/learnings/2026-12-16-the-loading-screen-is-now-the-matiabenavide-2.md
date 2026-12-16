---
title: "The loading screen is now the crystal, built from SVGs imported as textured sprites; the elevator stays in the prefab inside a switched-off holder"
author: Matiabenavide
date: 2026-12-16
branch: feature/loading-screen-wireframes
cost: { minutes: 1, tokens: 13265 }
id: l-83cb7aa0
scope: repo
status: active
replaces: l-3457a6a5
src: agent
touches:
  - TheLastEngineer/Assets/Scripts/LevelLoader.cs
---

## Decided
- The crystal loading screen goes straight to Unity as SVG files plus Animator clips, wired into the loading canvas prefab. It uses the triggers the loader already sets, so no script changed.
- The old elevator is kept inside an inactive holder, not just switched off: 9 scenes, one of them in the build, override its own active flag to on, and it would have covered the game.
- Enter and exit move parent pivots; the endless loop runs on a second animator layer, so the exit can start at any moment without a jump.

## Tried and ruled out
- A layered PSD export: the user asked for Unity-ready SVGs instead.
- A 1.83 s exit like the elevator's: the crystal collapsed when the fade was already almost black; it is now 1.33 s.

## Watch out
- For UGUI the SVGs must be imported as Textured Sprite; the input prompt SVGs use another type.
- The loading canvas had a local uncommitted change that leaves the fade panel inactive. The main menu doesn't override it, and its loader is the one that survives, so no fade would show.
- Built and rendered in a temporary Unity project; Play Mode in the real one was still pending.

In the code: `TheLastEngineer/Assets/Art-2/UI/LoadingScreen/`, `TheLastEngineer/Assets/Prefabs/Level/LoadingCrystal.prefab`, `TheLastEngineer/Assets/Prefabs/Level/Loading Canvas.prefab` (loadingAnimator, elevatorAnim, "Elevator (disabled)"), `TheLastEngineer/Assets/Scripts/LevelLoader.cs`.
