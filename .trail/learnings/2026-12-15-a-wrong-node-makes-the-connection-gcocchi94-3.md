---
title: "A wrong node makes the connection's lights and wall fill blink red in step, all driven by one shared blink clock"
author: Gcocchi94
date: 2026-12-15
branch: feature/wall-connection-wrong-node-feedback
cost: { minutes: 28, tokens: 76381 }
id: l-e4dcf91c
scope: repo
status: active
replaces: l-dd05bdc8
src: agent
touches:
  - TheLastEngineer/Assets/Scripts/Gameplay/Connection/ConnectionErrorBlink.cs
  - TheLastEngineer/Assets/Scripts/Gameplay/Connection/ConnectionErrorBlink.cs.meta
  - TheLastEngineer/Assets/Scripts/Gameplay/Connection/ConnectionIndicatorView.cs
---

## Decided
While a wrong-level node stays plugged into a connection, its Point Light, its emissive "light" mesh and (on walls) its fill shader blink red in a loop, reaching red and off on the same frame; unplugging restores normal behavior. One component owns the only blink tween and publishes the level (0 off, 1 red) every frame; each view just paints that level on the output it already owns. Blink speed and ease are tuned only there. Light/mesh go from their "off" grey to red; the wall fills up and goes black to red.
Connection keeps both IsCorrectlyConnected and IsIncorrectlyConnected as fields written only in SetNode/UnsetNode (the states it announced), both false until Connection.Start evaluates a pre-assigned node.

## Tried and ruled out
- Two independent tweens (one per view): different ease, direction and duration left them out of phase; matching the settings by hand drifts as soon as someone edits one.
- Blinking on any node, or only a few times: user wants a loop, wrong node only.
- IsIncorrectlyConnected computed as "has a node and not correct": a node assigned in the scene is in the node field from load, but only Connection.Start marks it correct. A view whose Start ran first saw it as wrong and started the red blink on every connection with a pre-placed node, even of the right level, and no false ever came to stop it.

## Watch out
- The clock must be on the Connection's object of every prefab using the indicator or wall fill (Wall_Connection, Connection_Piso, MNT Connection). Without it the views log a warning and don't blink.
- The clock also checks Connection.IsIncorrectlyConnected in Start for a pre-assigned wrong node.

In the code: ConnectionErrorBlink (_halfCycleDuration, _ease, OnBlinkingChanged, OnLevelChanged), listened by ConnectionIndicatorView (_errorLightColor, _errorEmissionColor) and ParedFillConnection (_errorColor on _ColorDefault/_ColorAlt of M_ParedConnectionActive).
- Unity doesn't order Start between components. Any view that syncs in Start must query announced state, and must also listen to the event for what Connection.Start announces later.

In the code: Connection._isIncorrectlyConnected; read in Start by ConnectionErrorBlink and ConnectionIndicatorView.
