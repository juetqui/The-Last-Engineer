---
title: "Glitcheables pause, still corrupted, after reintegrating and before disintegrating again; the pause time is set per prefab next to the other glitch durations"
author: Matiabenavide
date: 2026-12-08
branch: feature/glitch-transition-cd
cost: { minutes: 14, tokens: 67294 }
id: l-ba1aee79
scope: repo
status: active
src: agent
touches:
  - TheLastEngineer/Assets/Scripts/UI/UIActionController.cs
  - TheLastEngineer/Assets/Scripts/Core/Domain/Puzzles/TimerController.cs
  - TheLastEngineer/Assets/Scripts/Gameplay/Glitch/State Machine/GlitchReintegratingState.cs
---

## Decided
- The glitch cycle has a cooldown at the end of Reintegrating: the object reaches full alpha, stays corrupted (particles and corrupted shader on, glitched layer) for the cooldown, then goes to Disintegrating.
- The cooldown is a serialized duration beside the transparency and move durations, so each prefab or instance can tune it. Default 1 s; 0 means no pause.
- A glitcheable without the timer component has no pause (as before the cooldown existed).
- The pause stays interruptible: taking the charge during it goes straight to Idle.

## Tried and ruled out
- A constant in the state, or a field on Glitcheable: dropped so every timing value stays in one component that can be tuned per prefab.
- Showing the object clean (particles off, not corrupted) during the pause: the user wanted it to stay visibly corrupted until it moves again.
- The same pause at the end of Disintegrating (invisible, before moving): not wanted.

## Watch out
- Unlike the other durations (floored at 0.0001), the cooldown is only clamped to >= 0, so 0 really disables it.
- The 1 s default applies to every prefab that has the timer component (Glitcheable Container, Platform, Platform Idle, Stairs and the Laser containers). Set 0 where a prefab must not pause.

In the code:
- TimerController._transitionCD / TransitionCD (Assets/Scripts/Core/Domain/Puzzles/TimerController.cs)
- GlitchReintegratingState.Tick: `if (_elapsed < _duration + _transitionCD) return;` before `_isChangingState = true;`; DefaultTransitionCD = 0f when there is no timer.
