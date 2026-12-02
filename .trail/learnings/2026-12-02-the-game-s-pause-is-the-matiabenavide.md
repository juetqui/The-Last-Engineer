---
title: "The game's pause is the Pause Menu prefab's controller, not the old PauseMenu script; hook pause reactions there"
author: Matiabenavide
date: 2026-12-02
branch: feature/proximity-feedback-zone
cost: { minutes: 1, tokens: 11976 }
id: l-b99a2d1d
scope: repo
status: active
src: agent
touches:
  - TheLastEngineer/Assets/Scripts/UI/PauseGameController.cs
  - TheLastEngineer/Assets/Scripts/Gameplay/ProximityFeedback/ProximityFeedbackZone.cs
---

## Decided
- The pause that is actually in use is PauseGameController, on the "Pause Menu" prefab. It toggles timeScale from the Input System pause action and raises PauseChanged(bool) from SetTimescale, so it fires on pause, on resume and when leaving through GoToScene/RestartLevel.
- Systems that need to react to pause (e.g. stopping gamepad rumble) subscribe to that event through a serialized reference.

## Tried and ruled out
- Adding the event to PauseMenu: the user confirmed that script is obsolete (legacy Esc hotkey, not in the prefab). Reverted.

## Watch out
- PauseMenu still exists and looks plausible (it has IsPaused, PauseGame/ResumeGame). Don't build on it.

In the code: Assets/Scripts/UI/PauseGameController.cs (PauseChanged), Assets/Prefabs/Level/Pause Menu.prefab, obsolete Assets/Scripts/UI/PauseMenu.cs.
