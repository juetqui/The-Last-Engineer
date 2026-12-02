---
title: "Reactor cleaning sequence starts when the inspection closes, locks input with the UI action map, and tells the proximity zone to stop through a singleton event"
author: Matiabenavide
date: 2026-12-02
branch: main
cost: { minutes: 1, tokens: 2062 }
id: l-6d06f90c
scope: repo
status: active
src: agent
---

## Decided
- When a reactor is cleaned, a short event plays: panel fade, switch to the event camera by priority, fade, stop the proximity feedback, fade, restore the cameras, fade.
- The sequence starts when the inspection closes (scan finished), not when the object is cleaned.
- Player input is locked by switching to the UI action map plus SetCanMove(false), like the inspection does, and is restored to the Player map at the end.
- ReactorCleaningController is a singleton (the user asked for it). The proximity zone subscribes to its stop event when the player enters and unsubscribes on exit.
- Fades use PrimeTween with serialized durations (including the 1 s hold) and a serialized ease.

## Tried and ruled out
- Starting on the cleaned event: it fires during the inspection, whose close calls SetCanMove(true) and switches back to the Player map, which would hand control back mid-sequence.
- A UnityEvent wired to StopFeedback, or a serialized reference from the zone: the user chose the singleton subscription.

## Watch out
- OnCleaned fires before the scan animation (~1 s); ScannerController.OnScanFinished is what closes the inspection.
- Subscribing to OnScanFinished after InspectionPlayerManager.Start makes our handler run after its handler, so our input lock wins. That depends on subscription order.
- Cinemachine priority is int. The Brain starts the blend one frame after the priority change, so wait a frame before polling IsBlending.

In the code: Assets/Inspection System/Inspection/Inspectionable.cs (OnCleaned), InspectionPlayerManager.cs (HandleFinishedInteraction), ScannerController.cs (OnScanFinished), Assets/Scripts/Gameplay/ProximityFeedback/ProximityFeedbackZone.cs (HandleEntered/HandleExited/StopFeedback), Assets/Scripts/Gameplay/ReactorCleaning/ReactorCleaningController.cs.
