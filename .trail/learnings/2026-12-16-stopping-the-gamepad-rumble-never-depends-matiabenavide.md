---
title: "Stopping the gamepad rumble never depends on the control scheme, and cleaning corruption only reacts to clicks during an inspection"
author: Matiabenavide
date: 2026-12-16
branch: fix/loading-fade-duration
cost: { minutes: 2, tokens: 26602 }
id: l-fad7dbc0
scope: repo
status: active
replaces: l-f2482e36
src: agent
touches:
  - TheLastEngineer/Assets/Scripts/Player/InputManager.cs
  - TheLastEngineer/Assets/Inspection System/Corruption/CorruptionRemover.cs
  - TheLastEngineer/.claude/commands/run-tests.md
---

## Decided
- The input manager remembers which gamepad it made vibrate and always silences that one, also when the player switches to keyboard/mouse or the manager is disabled. Before, the stop was skipped outside the Gamepad scheme and the motors kept their last value forever.
- Timed pulses use unscaled time, so pausing mid-pulse doesn't keep them on. A new rumble replaces the running one and its timer.
- The corruption remover ignores clicks outside an inspection (user approved): it shares the button that advances dialogues.

## Tried and ruled out
- Looking for the rumble in the dialogue code: it has none. The corruption remover is the inferred source, not confirmed in Play Mode.

## Watch out
- Whoever starts a rumble without a duration must stop it.
- If dialogues should vibrate on advance, they need their own short pulse.
- Verified by compiling only; suites and a Play Mode check with a gamepad were pending when this was written.

In the code: InputManager.TrySetRumble / StopRumble / SetControlScheme; CorruptionRemover.CheckForCorruptionUI; GamepadCursor.IsInspecting.
