---
title: "The selected options slider lights up its whole row and sounds like a menu button, but changing its value is silent"
author: Matiabenavide
date: 2026-12-16
branch: fix/audio-mixer-routing
cost: { minutes: 6, tokens: 132038 }
id: l-9df50b6b
scope: repo
status: active
src: agent
---

## Decided
Chosen by the user on 2026-12-16.
- The fill and the row's name and value take the same state tint as the handle; each keeps its own base color. The texts matter because at 0% there is almost no fill to see.
- The handle grows while selected and the number pulses on each step.
- Moving between sliders plays the same up/down sounds as the buttons. Changing a value plays nothing.

## Tried and ruled out
Offered and not picked, none was tried:
- Giving the pause menu's fill the handle's teal, as in the main menu.
- A sound on each value step: holding the input changes the value every 0.15 s, so it could get repetitive.

Dropped while building:
- A punch tween for the number: its frequency is in Hz, so a 0.15 s pulse needs a high one to finish. A plain scale tween is used.

## Watch out
- Unity's slider tints only one graphic, so a plain slider in an options row leaves the fill untouched.
- The up/down sound compares positions among siblings. A slider sits inside a row, so its row's position is the one compared.
- Compiled only; not yet checked in Play Mode when this was written.

In the code:
- Assets/Scripts/UI/Menus/OptionsSlider.cs (DoStateTransition, Row), Assets/Scripts/UI/Menus/OptionsPanel.cs (Pulse)
- Assets/Scripts/UI/DirectionalButtonListener.cs, Assets/Scripts/UI/UIButtonsManager.cs
