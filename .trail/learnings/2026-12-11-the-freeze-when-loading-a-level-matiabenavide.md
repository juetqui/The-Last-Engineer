---
title: "The freeze when loading a level from the main menu comes from the level scene's size, not from the level loader's async code"
author: Matiabenavide
date: 2026-12-11
branch: main
cost: { minutes: 8, tokens: 103627 }
id: l-cdb7a79f
scope: repo
status: active
src: agent
---

## Watch out
- Loading DrillRooms in the Editor takes ~36 s: Deserialize ~30 s, Integration 3.4-4.7 s, Thread Wait ~2.2 s (Editor.log "Loaded scene" block). Integration and Thread Wait block the main thread, so everything freezes for ~6-7 s when the scene activates, the elevator animation included.
- Cause: the scene is 50 MB of YAML with ~15.6k prefab instances and ~189k overrides, mostly position and rotation. Repeated wall and floor pieces (MNT_Pared_07 x5200, MNT_SinBasePiso_02 x3837) make up half of them.
- These are Editor numbers; a player build loads binary scenes with prefabs already merged. Measure in a build before deciding on a fix.
- Separate bug: the Loading Canvas in the main menu is a child of the root "Canvas", so DontDestroyOnLoad does nothing (Editor.log warns about it). The loader dies when the level activates, its last fade never runs, and the level's own loader adds initialFadeDelay + fadeDuration (~3 s) of black.

## Tried and ruled out
- The `await Task.Yield()` loops in LevelLoader: they resume on the next frame through Unity's synchronization context, so they don't spin.
- OnLoading subscribers: in the menu there are none; only PlayerController and RoomOverviewController subscribe, and they live in the levels.

In the code:
- Assets/Scripts/LevelLoader.cs: ChangeLevel / WaitForLoadingScreen (allowSceneActivation=false, waits for progress 0.9), DontDestroyOnLoad at line 49.
- Assets/Scenes/Build Scenes Tesis/DrillRooms.unity (target of Play via SetTargetLevel "DrillRooms").
- Timings: %LOCALAPPDATA%/Unity/Editor/Editor.log, grep "Loaded scene".
