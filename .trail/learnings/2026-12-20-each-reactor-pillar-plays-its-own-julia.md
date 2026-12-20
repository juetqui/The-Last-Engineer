---
title: "Each reactor pillar plays its own cleaning sound, which rises with its color change and then fades back to silence"
author: Julián
date: 2026-12-20
branch: feature/elevator-input-return
cost: { minutes: 2, tokens: 21608 }
id: l-07139650
scope: repo
status: active
replaces: l-00818adc
src: agent
---

## Decided
Chosen by the user on 2026-12-19.
- The sound belongs to each pillar, not to the reactor's cleaning sequence. The user corrected this after a first version on the sequence.
- It starts when the pillar starts turning Clean and reaches its target volume with the same duration and ease as the color.
- On reaching the target it goes straight back to zero over its own serialized time, then stops. The pillar's report to the reactor does not wait for it.
- The serialized reference is an audio source, so clip, 2D/3D and mixer channel are set on the component.

## Tried and ruled out
- One sound on the cleaning sequence controller: built, then reverted at the user's request.
- Offered, not picked, no reason given: rising with the first fade to black or over the whole sequence; letting the clip play out, fading it when the game camera returns, or looping it forever; a separate clip field.

## Watch out
- A reactor can have several pillars and all turn Clean at once: giving each a source plays the sounds together.
- An unassigned audio source is silent by design and logs nothing.
- The clip must last the rise plus the fade-out, or loop.
- Compiled, but not yet heard in Play Mode when this was written.

In the code: ReactorPillarController.cs, PlayTransitionSound() called from HandleStopRequested(); fields _audioSource, _targetVolume, _volumeFadeOutDuration; rise duration from ReactorCleaningController.PillarColorDuration.
