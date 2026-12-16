---
title: "Options sliders move in round steps for every input device, and sensitivity is shown as 0.1 to 10 with 5 as the unscaled camera speed"
author: Matiabenavide
date: 2026-12-16
branch: fix/block-inputs-while-loading
cost: { minutes: 1, tokens: 2051 }
id: l-669d6a64
scope: repo
status: active
src: agent
---

## Decided
Chosen by the user on 2026-12-15.
- Volumes move in steps of 10%.
- Sensitivity is shown from 0.1 to 10 in steps of 0.5 (0.1, 0.5, 1.0 ... 10) instead of as a multiplier. The real range stays 0.25x to 2x.
- 5 means 1x, so the default keeps the camera speed set in the prefab and sits in the middle. The remap has two linear parts: 0.1-5 is 0.25x-1x, 5-10 is 1x-2x.
- Holding the input changes the value every 0.15 s, with no longer first pause.
- Gamepad, keyboard and mouse drag all use the same steps.

## Tried and ruled out
Options not chosen, none was tried:
- Volume steps of 2% or 4%.
- Sensitivity steps of 0.1 (about 15 s end to end at 0.15 s per step), 0.2 or 1.
- A single linear remap: 1x would show as about 4.3, so a round default would change how the camera feels.
- A 0.4 s first pause followed by 0.1 s repeats, or a fixed 0.25 s.
- Rounding only for the gamepad, or leaving the mouse drag free.

## Watch out
- Unity's slider moves by 10% of its range unless it uses whole numbers, when it moves by 1. On a 0.25-2 range that gives an uneven 0.175.
- The hold rhythm belongs to the scene's input module, shared by all menu navigation: change it only while a slider moves sideways, then restore it.
- Scenes with the old input module do not have those repeat settings.

In the code:
- Assets/Scripts/UI/Rules/OptionsRules.cs, Assets/Scripts/UI/Menus/OptionsPanel.cs, Assets/Scripts/UI/Menus/GameSettings.cs.
- InputSystemUIInputModule.moveRepeatDelay / moveRepeatRate; the old one is StandaloneInputModule.
