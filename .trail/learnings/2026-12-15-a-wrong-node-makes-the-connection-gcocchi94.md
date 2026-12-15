---
title: "A wrong node makes the connection wall's light and fill shader blink red until it is removed, driven by the components that already own them"
author: Gcocchi94
date: 2026-12-15
branch: feature/wall-connection-wrong-node-feedback
cost: { minutes: 17, tokens: 71927 }
id: l-f6e48e50
scope: repo
status: active
src: agent
touches:
  - TheLastEngineer/Assets/Scripts/Gameplay/Connection/Connection.cs
  - TheLastEngineer/Assets/Scripts/Gameplay/Connection/ConnectionNegativeFeedback.cs
  - TheLastEngineer/Assets/Scripts/Gameplay/Connection/ConnectionIndicatorView.cs
  - TheLastEngineer/Assets/Scripts/Gameplay/Nodes/ParedFillConnection.cs
---

## Decided
While a node of the wrong glitch level stays plugged into a connection wall, its Point Light and its fill shader blink red in a loop; unplugging restores the normal behavior (light pulses waiting for a node, fill empties back to palette colors). Correct nodes are unaffected. The fill shader fills up for a wrong node too (otherwise red is invisible, the fill sits at -0.1) and blinks its brightness between the red and black. The red is a serialized color per component, editable on the prefab.
Each blink lives inside the component that already writes that output: the indicator view (sole writer of the Point Light) and the wall fill (sole writer of the fill shader colors). A third component writing the same light/material would fight them.

## Tried and ruled out
- Blinking on any node (correct too): the user wants red only as wrong-node feedback.
- Blinking a few times then staying red / returning: the user wants it looping while the wrong node stays plugged, matching the error particles.
- Blinking the fill amount up and down instead of brightness.
- Reusing the connection's own incorrect emission color: a per-component field was preferred.

## Watch out
- Views sync on Start through Connection.IsIncorrectlyConnected, because a pre-assigned wrong node is announced in Connection.Start and Start order isn't guaranteed.
- During the error blink the indicator's emissive renderer stays off; only the light blinks.

In the code: ConnectionIndicatorView (_errorLightColor, _errorBlinkDuration, StartErrorBlink), ParedFillConnection (_errorColor, _errorBlinkDuration, ApplyErrorBrightness on _ColorDefault/_ColorAlt), both subscribe to Connection.OnIncorrectConnectionChanged. Prefab Wall_Connection: Point Light and Shader_Efecto (material M_ParedConnectionActive).
