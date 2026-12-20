---
title: "A glitcheable's position hologram is hidden only while the object sits on it; it shows again when the object starts moving, not when it starts disintegrating"
author: Julián
date: 2026-12-20
branch: main
cost: { minutes: 10, tokens: 83929 }
id: l-87b09864
scope: repo
status: active
src: agent
---

## Decided
The user's rule: the hologram of a position turns off only when the glitcheable reaches it and starts reintegrating, and shows whenever the object is not on it. So it is turned back on as the object leaves, at the start of the move. The move cannot be interrupted, so every "on" is followed by the arrival turning the destination off.

In the code: HologramSwitch(true) is in GlitchMovingState.Enter, HologramSwitch(false) in GlitchReintegratingState.Enter. Anchors without a MeshRenderer are skipped in Glitcheable.Awake.

## Tried and ruled out
Turning it on when disintegration starts (the previous behaviour): the object is still on the position, and taking the charge at that moment sends it to idle without moving, leaving the hologram on over the object.

Fixing the glitched platforms' jump (see Watch out) in the same change: the user said those platforms are not being used for now and to ignore the case.

## Watch out
Known from reading the code, not reproduced: taking the charge from a glitched platform while it disintegrates or reintegrates snaps it to the NEXT position, because the index has already advanced when idle re-parents it. Holograms do not follow that snap. Fix it before using those platforms again.

The hologram change compiles but had not been checked in Play Mode when this was written.

In the code: GlitchIdleState.Enter parents to CurrentTarget when _isPlatform is set; GlitchMovingState.Tick calls AdvanceToNextNode on arrival.
