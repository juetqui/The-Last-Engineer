---
title: "The elevator holds the player's input until it arrives, and a per-elevator setting decides whether it is given back"
author: Julián
date: 2026-12-19
branch: feature/elevator-input-return
cost: { minutes: 7, tokens: 59929 }
id: l-d97af7d1
scope: repo
status: active
src: agent
---

## Decided
The user chose that the player's input stays blocked from entering the elevator trigger, through the camera delay and the whole ride. On arrival it is given back only if the elevator's setting says so; with the setting off it stays blocked. It is on by default.

In the code: ElevatorMover._returnInputOnArrival, Arrive, BlockInput / ReleaseInput (owner-keyed InputHandler.AddGameplayBlocker).

## Tried and ruled out
- Giving input back when the camera delay ends and the ride starts (the previous behavior): the user picked arrival instead.
- Using the off setting to mean "give it back at the start of the ride": the user picked "stays blocked".

## Watch out
- With the setting off, only disabling or destroying the elevator releases the input. A player who dies and respawns in the same scene would stay blocked, so use it only when a cinematic or scene change follows.
- When saved, this compiled but had not been checked in Play Mode, and the test suite had not been run.
