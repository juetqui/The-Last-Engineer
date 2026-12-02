---
title: "Inspection open/close must be signalled from the inspection manager, not from the inspectionable's Interact or OnFinished"
author: Matiabenavide
date: 2026-12-02
branch: feature/corruption-impulse-listener
cost: { minutes: 5, tokens: 82449 }
id: l-5fe5dd04
scope: repo
status: active
src: agent
touches:
  - TheLastEngineer/Assets/Scripts/Gameplay/ProximityFeedback/ProximityFeedbackZone.cs
---

## Decided
- Silencing the proximity zone's gamepad rumble during an inspection (user decisions): only the rumble fades (camera shake keeps going), only for the zone's own reactor inspectionable, with its own fade-out/fade-in durations; on completion the rumble comes back until the reactor sequence stops the zone for good.
- The start/end signal comes from the inspection manager's start and finish paths: its finish path is the one place both closes go through (cancel via the cancel-select input, completion via scan finished).

## Tried and ruled out
- Raising "started" from the inspectionable's Interact: it is called twice per open (player empty state and inspection manager), so it would fire twice.
- Using the inspectionable's OnFinished / StopInteraction for "ended": OnFinished only fires on completion, not on a mid-way cancel; and firing it on cancel would make the player state remove the inspectionable from its interactables.

## Watch out
- The zone re-writes the gamepad motors every frame, which overrides the corruption remover's hold rumble during an inspection; the rumble factor must stop writing the motors (not write zero) once faded out.

In the code: InspectionPlayerManager.StartInspection / HandleFinishedInteraction; Inspectionable.Interact, StopInteraction, OnFinished; PlayerEmptyState.TryDoInteraction; ProximityFeedbackZone.ApplyRumble; CorruptionRemover.StartHoldTimer.
