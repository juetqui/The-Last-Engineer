---
title: The reactor cleaning controller is not a singleton; each proximity zone references it in the Inspector and listens to it for its whole lifetime
author: Matiabenavide
date: 2026-12-02
branch: feature/reactor-cleaning-sequence
cost: { minutes: 1, tokens: 1478 }
id: l-65581950
scope: repo
status: active
src: agent
---

## Decided
- ReactorCleaningController has no static instance. A proximity zone takes an optional serialized reference to it, because the user wants the wiring explicit in the scene.
- The zone subscribes to the stop request in OnEnable and unsubscribes in OnDisable, like its triggers. This is simpler than tracking the instance on entry and exit. When the reactor is cleaned, the zone completes even if the player is outside it.
- The zone reports the end of its fade-out to that same reference. Since the reference never changes, it no longer needs to remember who asked.
- The reference is optional, so rooms without a reactor keep the zone as before: only the exit trigger, death or StopFeedback turn it off.

## Tried and ruled out
- A singleton that zones look up on entry: the user dropped it in favor of Inspector wiring.
- Subscribing only while the player is inside: otherwise the stop would not reach a zone the player had left, and it would turn back on when re-entered.

## Watch out
- Each zone that goes with a reactor must have the reference assigned in the scene, otherwise it never completes.

In the code: Assets/Scripts/Gameplay/ProximityFeedback/ProximityFeedbackZone.cs (_reactorCleaning, OnEnable/OnDisable, HandleReactorStopRequested), Assets/Scripts/Gameplay/ReactorCleaning/ReactorCleaningController.cs.
