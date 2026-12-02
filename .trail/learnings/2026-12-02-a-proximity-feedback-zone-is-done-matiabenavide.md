---
title: A proximity feedback zone is done for good once the reactor sequence asks it to stop; it never turns its rumble back on
author: Matiabenavide
date: 2026-12-02
branch: feature/reactor-cleaning-sequence
cost: { minutes: 2, tokens: 14574 }
id: l-4cc914c1
scope: repo
status: active
src: agent
touches:
  - TheLastEngineer/Assets/Scripts/Gameplay/ProximityFeedback/ProximityFeedbackZone.cs
---

## Decided
- The zone marks itself completed when the reactor asks it to stop, at the same moment it starts fading out. Input is locked until the sequence ends, so nothing can reactivate it in between.
- A single guard in Activate blocks every reactivation path: re-entering through the entry trigger, respawning inside the room, and anything added later. Triggers, player and pause stay subscribed but no longer have any effect.

## Tried and ruled out
- Marking it when the whole sequence ends (a new completion event): one more event and subscription for no visible difference.
- Unsubscribing from triggers, player and pause on completion: more code, same result.

## Watch out
- The flag lives only in memory: reloading the scene brings the feedback back (the inspectionable is dirty again too). Persisting it would be a save-system change.

In the code: Assets/Scripts/Gameplay/ProximityFeedback/ProximityFeedbackZone.cs (_completed, HandleReactorStopRequested, Activate).
