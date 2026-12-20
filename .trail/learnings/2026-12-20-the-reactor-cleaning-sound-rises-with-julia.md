---
title: "The reactor cleaning sound rises with the pillars' color change and then fades back to silence"
author: Julián
date: 2026-12-20
branch: feature/elevator-input-return
cost: { minutes: 6, tokens: 83982 }
id: l-00818adc
scope: repo
status: active
src: agent
---

## Decided
Chosen by the user on 2026-12-19.
- The sound starts when the pillars start turning Clean and reaches its target volume with the same duration and ease as their color, so both read as one transition.
- On reaching the target it goes straight back to zero over its own serialized time, then stops. The camera sequence does not wait for it.
- The serialized reference is an audio source, so clip, 2D/3D and mixer channel are set on the component.

## Tried and ruled out
Options offered and not picked, none was tried (the user gave no reasons):
- Rising with the first fade to black, or over the whole sequence.
- Letting the clip play out at the target volume, fading it when the game camera returns, or looping it forever.
- A separate clip field on the controller next to the audio source.

## Watch out
- An unassigned audio source is silent by design and logs nothing. On this date no reactor prefab had one.
- The clip must last the rise plus the fade-out, or loop.
- Compiled, but not yet heard in Play Mode when this was written.

In the code: ReactorCleaningController.cs, PlayTransitionSound() called from RequestFeedbackStop(); fields _audioSource, _targetVolume, _volumeFadeOutDuration, _pillarColorDuration.
