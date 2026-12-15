---
title: "A wrong node makes the connection wall's lights and fill shader blink red until it is removed, driven by the components that already own them"
author: Gcocchi94
date: 2026-12-15
branch: feature/wall-connection-wrong-node-feedback
cost: { minutes: 12, tokens: 11010 }
id: l-dd05bdc8
scope: repo
status: active
replaces: l-f6e48e50
src: agent
touches:
  - TheLastEngineer/Assets/Scripts/Gameplay/Connection/ConnectionIndicatorView.cs
---

## Decided
While a wrong-level node stays plugged into a connection wall, its Point Light, its emissive "light" mesh and its fill shader blink red in a loop; unplugging restores normal behavior. Correct nodes are unaffected. Light and emissive mesh blink from their existing "off" grey to red (separate HDR red for emission). The fill shader fills up for a wrong node too (red is invisible on an empty fill) and blinks brightness red<->black. Each blink lives in the component that already writes that output, so nothing fights over the same light/material.

## Tried and ruled out
- Blinking on any node, or only a few times: user wants a loop, wrong node only, like the error particles.
- Blinking to pure black for the light, or reusing one LDR red for the emission (too dim).

## Watch out
- Views sync on Start via Connection.IsIncorrectlyConnected: a pre-assigned wrong node is announced in Connection.Start.

In the code: ConnectionIndicatorView (_errorLightColor, _errorEmissionColor, _errorBlinkDuration, StartErrorBlink) drives Point Light + "light" mesh; ParedFillConnection (_errorColor, ApplyErrorBrightness on _ColorDefault/_ColorAlt) drives Shader_Efecto (M_ParedConnectionActive). Both listen to Connection.OnIncorrectConnectionChanged.
