---
title: Each dialogue can set its own body font and panel background; when empty it falls back to what the dialogue UI prefab already has
author: Gcocchi94
date: 2026-12-19
branch: main
cost: { minutes: 2, tokens: 3557 }
id: l-7d242b5a
scope: repo
status: active
src: agent
---

## Decided
Chosen by the user on 2026-12-18 (plan approved pending implementation).
- A dialogue asset gets two optional style fields: the font of the body text and the sprite of the text box background.
- The font applies only to the body text; the speaker name keeps its own font.
- Defaults are not configured anywhere new: the UI remembers, at startup, the font and panel sprite already set in the prefab and goes back to them when a dialogue leaves a field empty.
- Style is applied once per dialogue when it begins, not per line.

## Tried and ruled out
Options not chosen, none was tried:
- Two separate font fields (body and speaker name), or one font for both: the user wanted only the body to change.
- Explicit "Default Font" / "Default Panel Sprite" fields on the UI to fill by hand: extra setup for the same result as reading what the prefab already has.

## Watch out
- Only the sprite changes; Image type (Sliced/Simple) and color stay as in the prefab, so a new panel sprite needs matching borders if the Image is Sliced.
- A queued dialogue that starts while the panel is still visible swaps style instantly.

In the code:
- DialogueData: _bodyFont (TMP_FontAsset), _panelSprite (Sprite).
- DialogueUI: _panelImage (optional; falls back to the Image on the CanvasGroup's object, DialoguePanel in Prefabs/Level/DialogueSystem.prefab), ApplyStyle(DialogueData) caching defaults in Awake.
- DialogueTypewriter exposes its TMP_Text; DialogueManager.Begin calls _ui.ApplyStyle before _ui.Open; DialogueSystemCreator wires _panelImage.
