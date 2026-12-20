---
title: "Cleaning an inspected object plays a 2D sound, not a positional one"
author: Julián
date: 2026-12-19
branch: feature/elevator-input-return
cost: { minutes: 1, tokens: 1375 }
id: l-99566d7c
scope: repo
status: active
src: agent
---

## Decided
The user chose a 2D sound for cleaning an inspectionable object: the cleaned event fires during the inspection view, so the sound is direct feedback to the player and should not depend on distance. The clip is picked by hand in the Inspector; an empty clip means no sound.

In the code: `Inspectionable.cs`, fields `_cleanedClip` and `_cleanedVolume`, `PlayCleanedSound()` called right before `OnCleaned`, through `SFXManager.PlaySFX(..., is3D: false)`.

## Tried and ruled out
- 3D sound from the object's position, like the door lock's break sound: it would fade with distance, and the user preferred constant volume.
- A separate audio component: it would have to be added and wired on every prefab for a single one-shot.

## Watch out
- An empty clip is silent by design and logs nothing, so check the Inspector first if an object makes no sound.
- The sound manager randomizes pitch (0.9 to 1.1) on every play.
