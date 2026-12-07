---
title: "Options menu: sensitivity scales the live camera's input-axis gain, panels swap as states with alpha fades that block input, settings persist in PlayerPrefs"
author: Matiabenavide
date: 2026-12-07
branch: feature/pause-menu-toggle-tween
cost: { minutes: 8, tokens: 74237 }
id: l-a4fdb1b4
scope: repo
status: active
src: agent
---

## Decided
- The sensitivity slider scales the gain of the camera's input axis controller (the rotation the player actually feels), as a multiplier 0.25x–2x of the base gain, default 1x.
- Pause and Options are panels switched with a small State pattern (each panel Enter/Exit); the pause controller delegates to it.
- Panel switch fades opacity with PrimeTween (unscaled time); all input (pause, cancel, clicks, navigation) is ignored while a fade runs.
- Esc/Start/Cancel in Options goes back to the pause panel; a second press closes the pause.
- Volumes 0–100% map to dB logarithmically (0% = -80 dB) on the existing mixer's exposed params. Settings persist in PlayerPrefs.
- Options panel is its own prefab, used only in pause for now, reusable later in the main menu.
- Scope: sliders + mixer only; routing every AudioSource to the right mixer group is left for later.

## Tried and ruled out
- Driving the RotationComposer sensitivity (CameraMovementController): it only exists in a test prefab, not in build scenes.
- Reusing the legacy ScreenManager (IScreen push/pop): the real pause menu doesn't use it.
- Scale tween for the panel swap (like the pause open/close): user wants opacity fades.
- Session-only settings: user wants them persisted.

## Watch out
- Most AudioSources don't output to the mixer and there is no music system, so the sliders only affect sources already routed.
- CanvasButtonStateController enables every Selectable in the canvas, including the hidden options sliders; the hidden panel's CanvasGroup must keep them blocked.
- AudioMixer.SetFloat is ignored in Awake; apply volumes in Start.

In the code:
- Live camera: Assets/Prefabs/Level/CameraContainer.prefab "CM Camera", CinemachineInputAxisController "Look Orbit X" Gain 120.
- Test-only: Assets/Scripts/CameraMovementController.cs (used by Assets/Scenes/TEST LEVELS/Mati/NEWCameraContainer.prefab).
- Mixer: Assets/AudioMixer.mixer, exposed MasterVolume, MusicVolume, SFXVolume.
- Pause: Assets/Scripts/UI/PauseGameController.cs; PauseUI map has a Cancel action.
