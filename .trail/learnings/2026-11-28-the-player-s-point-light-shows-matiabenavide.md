---
title: "The player's Point Light shows the node in hand: off without a node, ramps up on pick, tweens color on each glitch state change"
author: Matiabenavide
date: 2026-11-28
branch: feature/player-node-light
cost: { minutes: 1, tokens: 16534 }
id: l-7fc3a457
scope: repo
status: active
src: agent
touches:
  - TheLastEngineer/Assets/Scripts/Player/Components/PlayerLightController.cs
---

## Decided
- Reuse the existing Point Light on the player prefab (not a new child light). Without a node it sits at intensity 0, so its old always-on warm fill light is gone on purpose.
- Color comes from the shared glitch palette, the HDR emission color (x3), not the base color, chosen by the user.
- Listens only to the player's node-grabbed event (pick, release and every level change); corruption does not affect the light.
- Pick: color snaps (light is at 0, invisible) and only intensity tweens. Level change: color tweens with its own ease time/type. Release: intensity tweens to 0 with the same params as the ramp up, keeping the last color.
- Intensity duration is proportional to the distance left (interrupted ramp reverses from where it is), like the laser light and the Intangible overlay. Color always takes its full ease time: a state change is a full jump, there is no "distance left".

## Tried and ruled out
- A new dedicated child light: the user preferred reusing the Point Light.
- Base palette color: user chose the emission (HDR) one.
- Separate ease params for turning off, or instant off: user chose the same params as turning on.

## Watch out
- The HDR color multiplies with intensity: the max intensity tuned for an LDR color looks ~3x brighter. Max intensity defaults to the Light's intensity when the component is added (Reset).
- The same Point Light also has LightMovement oscillating its range; they don't conflict (range vs intensity/color).

In the code: Assets/Scripts/Player/Components/PlayerLightController.cs (Tween.LightIntensity / Tween.LightColor, PlayerNodeHandler.OnNodeGrabbed, GlitchPalette.EmissionFor). Component goes on "Point Light" in Assets/Prefabs/Level/NEW Player.prefab.
