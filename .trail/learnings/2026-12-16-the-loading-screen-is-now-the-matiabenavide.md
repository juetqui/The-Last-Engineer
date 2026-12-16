---
title: "The loading screen is now the crystal, built from SVGs imported as textured sprites; the elevator stays in the prefab but switched off"
author: Matiabenavide
date: 2026-12-16
branch: feature/loading-screen-wireframes
cost: { minutes: 8, tokens: 116867 }
id: l-3457a6a5
scope: repo
status: active
src: agent
touches:
  - TheLastEngineer/Assets/Scripts/LevelLoader.cs
---

## Decided
- The crystal loading screen goes straight to Unity as SVG files plus Animator clips. The user replaced the planned layered PSD with this.
- It is wired into the loading canvas prefab, so every scene using that prefab gets it. The old elevator object is kept, inactive, as a way back: reassign the two loader references and swap which object is active.
- The new animator uses the same three triggers the loader already sets, so no script changed.
- Enter and exit animate parent pivots while the endless loop runs on a second animator layer over their children, so the exit can start at any moment without a jump. One loop is 12 charge steps: 3 charges by 4 crystal views.
- The exit lasts 1.33 s so most of it shows before the fade covers the screen.

## Tried and ruled out
- Layered PSD export and moving glints on the crystal faces: dropped by the user.
- A 1.83 s exit like the elevator's: the crystal collapsed when the fade was already almost black.

## Watch out
- For UGUI the SVGs must be imported as Textured Sprite. The input prompt SVGs in the project use another import type (svgType 3), so don't copy their settings.
- The loading canvas had a local, uncommitted change that leaves the fade panel inactive. While it is off, no fade is visible.
- The assets were generated and rendered in a temporary Unity project; a Play Mode check in the real project was still pending.

In the code: `TheLastEngineer/Assets/Art-2/UI/LoadingScreen/` (T_Loading_*.svg, Loading_Crystal_*.anim, AC_LoadingCrystal.controller), `TheLastEngineer/Assets/Prefabs/Level/LoadingCrystal.prefab`, `TheLastEngineer/Assets/Prefabs/Level/Loading Canvas.prefab` (loadingAnimator, elevatorAnim), `TheLastEngineer/Assets/Scripts/LevelLoader.cs`.
