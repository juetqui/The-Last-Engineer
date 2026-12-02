---
title: "Reactor cleaning sequence waits for the blend back from the inspection, hides every camera blend behind panel fades, and waits for the proximity zone to finish…"
author: Matiabenavide
date: 2026-12-02
branch: feature/reactor-cleaning-sequence
cost: { minutes: 7, tokens: 59384 }
id: l-6908d372
scope: repo
status: active
replaces: l-6d06f90c
src: agent
touches:
  - TheLastEngineer/Assets/Scripts/Gameplay/ReactorCleaning/ReactorCleaningController.cs
  - TheLastEngineer/Assets/Scripts/Gameplay/ProximityFeedback/ProximityFeedbackZone.cs
---

## Decided
- The sequence starts when the inspection closes (scan finished) and first waits for the camera to blend back from the inspection camera. Only then does it lock input (UI action map plus SetCanMove(false)) and fade the panel in.
- No camera blend may ever be visible: each priority change happens behind an opaque panel, and the fade-out starts only after the Brain stops blending.
- On the event camera: wait a serialized hold, ask the proximity zone to stop, wait until the zone reports that its shake/rumble fade-out reached 0, wait a second serialized time, then fade in and restore the cameras.
- The zone reports back by calling a method on the singleton it subscribed to on entry. It reports right away when it was already inactive.
- ReactorCleaningController is a singleton (the user asked for it). The zone subscribes on entry and unsubscribes on exit.

## Tried and ruled out
- Starting on the cleaned event: it fires during the inspection, whose close hands control back mid-sequence.
- Locking input as soon as the inspection closes: the user preferred to lock it after the blend back.
- Treating Deactivate's return as "done": it returns at once; the user wants to wait for the fade.
- A callback inside the event: the user chose a report method on the singleton.

## Watch out
- If something restarts the zone's fade (Activate) before it ends, its OnComplete never fires; the controller has a serialized timeout so input never stays locked.
- The Brain starts a blend one frame after a priority change: wait a frame before polling IsBlending.
- The blend back from the inspection is started by UpdateCameras on OnScanFinished. It must use the same Brain assigned to the controller.

In the code: Assets/Scripts/Gameplay/ReactorCleaning/ReactorCleaningController.cs (PlaySequence, RequestFeedbackStop, ReportFeedbackStopped), Assets/Scripts/Gameplay/ProximityFeedback/ProximityFeedbackZone.cs (HandleReactorStopRequested), Assets/Inspection System/UI/UpdateCameras.cs, ScannerController.OnScanFinished.
