---
title: Menus block buttons per panel with a CanvasGroup through one shared panel state machine; the old per-button interactable toggling is retired
author: Matiabenavide
date: 2026-12-07
branch: feature/pause-menu-toggle-tween
cost: { minutes: 3, tokens: 18804 }
id: l-5a162ce2
scope: repo
status: active
replaces: l-a4fdb1b4
src: agent
---

## Decided
- Pause, Options and the main menu (Menu, Play, Credits) are panels switched by the same small State-pattern navigator. A panel blocks its buttons with its CanvasGroup (interactable/blocksRaycasts) and never changes each button's own `interactable`.
- Input is ignored while a transition runs. Pause and Options fade opacity with PrimeTween in unscaled time; the main menu keeps its camera move and enables and selects the new panel only when the camera arrives.
- Options: sensitivity scales the live camera's input-axis gain (0.25x–2x, default 1x); the volumes map to dB on the existing mixer (0% = -80 dB); everything persists in PlayerPrefs. Esc/Cancel in Options goes back to pause.

## Tried and ruled out
- Minimal patch keeping the old scripts: the delayed `interactable` toggle desyncs on fast clicks, and the Awake snapshot of "original" values re-enables hidden sliders.
- RotationComposer sensitivity (CameraMovementController): it only exists in a test prefab.
- Reusing the legacy ScreenManager: the real menus don't use it.

## Watch out
- Symptoms the user saw in the main menu: buttons left in the wrong state after fast clicks, clicks working during the camera move, and the gamepad selection getting lost.
- Most AudioSources aren't routed to the mixer; for now the sliders only affect those that are.
- AudioMixer.SetFloat is ignored in Awake; apply in Start.

In the code:
- To retire: MainMenu.ButtonEnabler (26 onClick calls in "0 - MAIN MENU.unity"), CanvasController (main menu only), CanvasButtonStateController (Pause Menu.prefab + 3 main menu canvases).
- Live camera: CameraContainer.prefab "CM Camera", CinemachineInputAxisController "Look Orbit X" Gain 120.
- Mixer: Assets/AudioMixer.mixer, exposed MasterVolume, MusicVolume, SFXVolume.
