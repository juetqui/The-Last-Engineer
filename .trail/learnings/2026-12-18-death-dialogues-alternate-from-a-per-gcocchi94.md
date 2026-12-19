---
title: "Death dialogues alternate from a per-cause list and speak only every N deaths of that cause, after the death screen effect is gone"
author: Gcocchi94
date: 2026-12-18
branch: feature/door-trigger-discards-node
cost: { minutes: 3, tokens: 48167 }
id: l-d222f0fd
scope: repo
status: active
src: agent
touches:
  - TheLastEngineer/Assets/Scripts/Player/MVC/PlayerController.cs
  - TheLastEngineer/Assets/Scripts/Dialogue/Rules/DeathDialogueRules.cs
  - TheLastEngineer/Assets/Scripts/Dialogue/Runtime/DeathDialogues.cs
  - TheLastEngineer/Assets/Tests/EditMode/DialogueRulesTests.cs
---

## Decided
- Chosen by the user on 2026-12-18: each death cause (laser, fall) has a list of dialogues that alternates (in order, or random without repeating the last one), and a death speaks only every N deaths of that same cause (optionally also on the first one). Not on every death.
- The dialogue is requested on the player's OnRespawned, which fires only after the glitch death effect has fully faded out, so it never shows over the effect.
- One scene-wide component (global per level), not per room or per laser: that question was left unanswered, so the simplest option was taken; zones can be added later.
- Counters are per cause and per scene (not saved); Teleport deaths (level selector) never count.

## Tried and ruled out
- Playing the same dialogue on every death, or only on the first death: the user wanted variety and less frequency.
- Requesting on OnDied: the dialogue would appear while the screen is still covered.

## Watch out
- The component must be added by hand to each level; no scene has it yet.
- PlayerController had no cause on OnDied, so a new OnDiedBy(CauseOfDeath) event was added beside it.

In the code:
- TheLastEngineer/Assets/Scripts/Dialogue/Runtime/DeathDialogues.cs (component, AddComponentMenu "Dialogue/Death Dialogues")
- TheLastEngineer/Assets/Scripts/Dialogue/Rules/DeathDialogueRules.cs (ShouldSpeak, NextInOrder, NextRandom), tests in Assets/Tests/EditMode/DialogueRulesTests.cs
- PlayerController.OnDiedBy, invoked right after OnDied in RespawnPlayer
