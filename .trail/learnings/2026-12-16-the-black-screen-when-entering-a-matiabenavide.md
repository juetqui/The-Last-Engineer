---
title: The black screen when entering a level was shortened only by faster fades; the level still activates while the screen is black
author: Matiabenavide
date: 2026-12-16
branch: fix/loading-fade-duration
cost: { minutes: 8, tokens: 143160 }
id: l-a1ddaf34
scope: repo
status: active
src: agent
touches:
  - TheLastEngineer/Assets/Art-2/AssetsFer/FBXs/Reemplazar/Prefabs/Plataformas/Plataformas/PLTF_Plataforma_00.prefab
  - TheLastEngineer/Assets/Art-2/Shaders/Shader Materials/M_PlatformScanner.mat
  - TheLastEngineer/Assets/Art-2/Shaders/Shader_Graphs/S_PlatformScanner.shadergraph
  - TheLastEngineer/Assets/Art-2/Shaders/Shader_Graphs/S_PlatformStop.shadergraph
  - TheLastEngineer/Assets/Art-2/Shaders/Sub-Graphs/SG_Scanlines.shadersubgraph
  - TheLastEngineer/Assets/Art-2/Shaders/Sub-Graphs/SG_Scanlines.shadersubgraph.meta
  - TheLastEngineer/Assets/Prefabs/Level/Loading Canvas.prefab
  - TheLastEngineer/Assets/Scripts/Gameplay/Platform/EmissiveListener.cs
  - TheLastEngineer/Assets/Scripts/Gameplay/Platform/PlatformAudio.cs
  - TheLastEngineer/Assets/Scripts/Gameplay/Platform/PlatformController.cs
---

## Decided
- The user chose to only shorten the loading screen's fades (1 s to 0.4 s each) and leave the loading order as it is. This trims about 1.2 s of black for every load.

## Tried and ruled out
- Activating the level while the crystal is still visible, then a short fade through black: recommended, because it hides the freeze behind a still crystal. The user preferred not to change code for now; it is the next step if the black still feels long.
- Fading the loading screen straight into the level with no black: not chosen; it also needs a CanvasGroup on the prefab.
- Removing the wait before the fade: it happens before the black, and it gives the crystal's 1.33 s exit time to play (1 s wait + 0.4 s fade).

## Watch out
- The longest part of the black is not a timer: the loader fades to black first and activates the scene after, and activation blocks the main thread. Editor logs show 1.5-5.3 s of integration for large scene loads; the menu-to-level step itself and a build were not measured.
- The main menu scene overrides the minimum loading time with 5 s, and its loader is the one that survives, so lowering it in the prefab has no effect when starting from the menu.
- If the level is ever activated with the crystal visible, the loading canvas must sort above the level's overlay canvases: they tie at order 0.
- Not yet checked in Play Mode.

In the code:
- Assets/Prefabs/Level/Loading Canvas.prefab: fadeDuration 0.4, levelChangeDelay 1, minLoadingDuration 1.
- Assets/Scripts/LevelLoader.cs: ChangeLevel (fade, then allowSceneActivation).
- Assets/Scenes/BUILD SCENES/0 - MAIN MENU.unity: minLoadingDuration override 5.
