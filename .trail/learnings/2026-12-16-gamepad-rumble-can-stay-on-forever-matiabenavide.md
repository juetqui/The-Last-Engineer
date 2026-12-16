---
title: Gamepad rumble can stay on forever when the player switches to keyboard or mouse while it vibrates; the dialogue system itself never rumbles
author: Matiabenavide
date: 2026-12-16
branch: fix/loading-fade-duration
cost: { minutes: 4, tokens: 108676 }
id: l-f2482e36
scope: repo
status: active
src: agent
---

## Decided
- Nothing fixed yet: this was a code review, not reproduced in Play Mode. The fix is proposed and awaits the user's approval.
- Cause of the endless rumble: stopping the rumble does nothing once the control scheme is no longer Gamepad, so the motors keep their last value.

## Tried and ruled out
- Looking for the rumble in the dialogue code: it has none. Likely source (inferred, not confirmed): the corruption remover listens to the same button that advances dialogues, without checking that an inspection is open, and rumbles if its raycast hits a corruption.

## Watch out
- If that inference holds, holding the advance button for 1 s in a dialogue would also clean a corruption.
- Timed pulses count scaled time, so pausing mid-pulse keeps the motors on for the whole pause.
- The stop goes to the current gamepad, which may not be the one vibrating when two are connected.
- Scene changes are already covered by a haptics reset.

In the code: InputManager.StopRumble / IsUsingGamepad / RumblePulse / OnDestroy; CorruptionRemover.CheckForCorruptionUI and StartHoldTimer (UI/Click, buttonSouth); GamepadCursor.IsInspecting; ProximityFeedbackZone.ApplyRumble.
