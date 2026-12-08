---
title: "Each reactor drives one pillar whose liquid turns Clean while the proximity feedback stops, and the sequence waits for it"
author: Matiabenavide
date: 2026-12-08
branch: feature/reactor-pillar-liquid
cost: { minutes: 11, tokens: 67322 }
id: l-bff1d079
scope: repo
status: active
src: agent
touches:
  - TheLastEngineer/Assets/Scripts/Core/Utilities/ReactorPillarController.cs
  - TheLastEngineer/Assets/Scripts/Gameplay/ReactorCleaning/ReactorCleaningController.cs
  - TheLastEngineer/Assets/Scripts/Gameplay/ProximityFeedback/ProximityFeedbackZone.cs
  - TheLastEngineer/Assets/Scripts/Gameplay/Glitch/Rules/GlitchState.cs
---

## Decided
- One ReactorCleaningController owns exactly one ReactorPillarController (user decision). The controller starts the pillar's color change inside RequestFeedbackStop and waits for both the zone's fade-out report and the pillar tween before going on; the zone timeout covers only the zone.
- Colors come from GlitchPalette: _Liquid_Color goes to ColorFor(Clean) (flat), _Fluid_Color to EmissionFor(Clean) (x3 HDR). Duration is set on the controller, not on the pillar.
- The pillar does not reference the Inspectionable: the controller already listens to OnCleaned.

## Tried and ruled out
- A queue of pillars on the controller, one per RequestFeedbackStop: the sequence plays once per controller (_played), so the queue would never advance. User dropped it for 1:1.

## Watch out
- The shader properties are _Liquid_Color and _Fluid_Color (S_Liquid shadergraph), not _LiquidColor.
- Colors are applied through a MaterialPropertyBlock, so the shared M_Liquid material is never modified.

In the code: Assets/Scripts/Core/Utilities/ReactorPillarController.cs (TransitionToClean), ReactorCleaningController.RequestFeedbackStop.
