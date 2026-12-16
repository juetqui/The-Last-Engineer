---
title: "The Interact prompt only shows for listed types, and its panel and its text are hidden by two separate components"
author: Julián
date: 2026-12-16
branch: fix/hide-unsupported-interaction-prompt
cost: { minutes: 7, tokens: 108375 }
id: l-eb60de78
scope: repo
status: active
src: agent
---

## Decided
Interactables without a prompt text show nothing at all. One small resolver decides whether a type has a prompt and what it says, and both halves of the HUD ask it: the one that toggles the text and icon, and the one that moves and scales the background panel. Interaction itself is untouched, since it doesn't go through the HUD.

In the code: InteractionPromptText.TryGet, used by UIActionController and UpdatePosToTarget (Interactable source only).

## Tried and ruled out
Returning a bool from UIActionController.SetUpText alone: the text and icon hide, but the background still opens empty, because UpdatePosToTarget listens to the same player event on its own.

## Watch out
A new interactable type shows no prompt until it is added to the resolver. The panel closes with its usual 0.2 s shrink; text and icon go off on the same frame.
