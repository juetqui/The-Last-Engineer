---
title: "The node's own point light is only on while the node lies in the world, and it switches instantly instead of fading"
author: Julián
date: 2026-12-19
branch: main
cost: { minutes: 17, tokens: 100980 }
id: l-b983b884
scope: repo
status: active
src: agent
---

## Decided
- The node's point light is off in the player's hand or plugged into a connection (right or wrong level), and on when dropped. One rule: no parent = lit.
- It switches instantly, like the node's outline and collider. Chosen by the user.
- The node's point light is colored from the shared glitch palette when the node wakes up and again on every state change, even while it is off in the player's hand, so it is right when dropped. Chosen by the user.
- It uses the base palette color, like the connection and tube lights.

## Tried and ruled out
- Fading the intensity like the player's point light: offered, the user preferred instant; it would also add duration and ease settings.
- Color only on load: after a charge swap the dropped node would show its previous state's color.
- The emission color, which the player's point light uses: brighter at the same intensity; the user preferred the base one.

## Watch out
- Any new flow that parents a lying node through the attach call will turn its light off.
- A node that starts plugged in gets its light off when the connection starts and attaches it.
- Only the corrupted node prefab has the light; the others have none, so the light is optional.
- Compiled only; not checked in Play Mode when this was written.

In the code: NodeController.Attach calls NodeView.EnableLight(!_isChildren), which toggles Light.enabled. LightMovement on the same object only animates range, so they don't conflict.
- The base palette colors are already HDR (above 1), so they multiply with the light's intensity. If it looks too strong, lower the intensity on the prefab, not the palette.
- The color set on the Light in the prefab is overwritten at runtime.

In the code: NodeController.Awake and NodeView.UpdateNodeType call NodeView.SetLightColor with GlitchPalette.Default.ColorFor(level). The initial state is GlitchComponent._currentLevel (read via CurrentState). Corrupted Node.prefab light intensity is 3.
