---
title: "Each dialogue can set its own body font, portrait frame and panel background; empty ones fall back to what the dialogue UI prefab already has"
author: Gcocchi94
date: 2026-12-19
branch: feature/dialogue-style
cost: { minutes: 7, tokens: 49068 }
id: l-bab11288
scope: repo
status: active
replaces: l-7d242b5a
src: agent
touches:
  - TheLastEngineer/Assets/Scripts/Dialogue/Data/DialogueData.cs
  - TheLastEngineer/Assets/Scripts/Dialogue/UI/DialogueTypewriter.cs
  - TheLastEngineer/Assets/Scripts/Dialogue/UI/DialogueUI.cs
  - TheLastEngineer/Assets/Scripts/Dialogue/Runtime/DialogueManager.cs
  - TheLastEngineer/Assets/Scripts/Dialogue/Editor/DialogueSystemCreator.cs
---

## Decided
Chosen by the user on 2026-12-18 and refined on 2026-12-19.
- A dialogue asset has three optional style fields: body text font, sprite for the frame around the portrait, and sprite for the dialogue panel background.
- The font applies only to the body text; the speaker name keeps its own font.
- Defaults are not configured anywhere new: the UI remembers, at startup, the font and both sprites already set in the prefab and goes back to them when a dialogue leaves a field empty.
- Style is applied once per dialogue when it begins, not per line.
- The first version had a single "panel sprite"; the user then asked that it drive the portrait frame and that a second field drive the panel. The existing value was kept on the portrait frame (the user chose that), so a dialogue that had set the old field now shows that sprite as the frame.

## Tried and ruled out
Options not chosen, none was tried:
- Two separate font fields (body and speaker name), or one font for both: the user wanted only the body to change.
- Explicit default font/sprite fields on the UI to fill by hand: extra setup for the same result as reading what the prefab already has.
- Keeping the old field's value on the panel, or clearing it: the user chose to move it to the portrait frame.

## Watch out
- Only sprites change; Image type (Sliced/Simple) and color stay as in the prefab, so a new sprite needs matching borders if the Image is Sliced.
- The portrait frame is hidden on lines without a portrait, so its sprite only shows on lines that have one.
- A queued dialogue that starts while the panel is still visible swaps style instantly.

In the code:
- DialogueData: _bodyFont, _portraitBorderSprite ([FormerlySerializedAs("_panelSprite")]), _dialoguePanelSprite. EvilMessage.asset still serializes the old name until re-saved.
- DialogueUI: _dialoguePanelImage ([FormerlySerializedAs("_panelImage")]; empty = Image on the CanvasGroup's object, DialoguePanel), _portraitBorderImage (empty = Image on _portraitRoot, Border_Portrait in Prefabs/Level/DialogueSystem.prefab); defaults cached in Awake, ApplyStyle(DialogueData) called from DialogueManager.Begin.
- DialogueSystemCreator wires _dialoguePanelImage; it builds no portrait frame, so _portraitBorderImage stays empty there.
