---
title: "Reactor cleaning sequence hides each camera change behind the panel for a fixed serialized time instead of polling the Brain's blend"
author: Matiabenavide
date: 2026-12-02
branch: feature/reactor-cleaning-sequence
cost: { minutes: 2, tokens: 8882 }
id: l-83659f91
scope: repo
status: active
replaces: l-6908d372
src: agent
touches:
  - TheLastEngineer/Assets/Scripts/Gameplay/ReactorCleaning/ReactorCleaningController.cs
---

## Decided
- After each camera change (the blend back from the inspection, to the event camera, back to the game camera), the sequence waits a fixed serialized time before fading out. It does not poll the Brain.
- The rest of the sequence stays the same. Input locks after the first wait. The zone reports when its fade-out reaches 0. Then a serialized wait, and the return.

## Tried and ruled out
- Waiting a frame and then polling CinemachineBrain.IsBlending: the panel faded out while the blend was still visible.

## Watch out
- The fixed wait must be at least as long as the Brain's default blend (about 1 s EaseInOut), or the blend shows. The default is 1.2 s.

In the code: Assets/Scripts/Gameplay/ReactorCleaning/ReactorCleaningController.cs (_blendWaitDuration, WaitForBlend; the _brain field was removed).
