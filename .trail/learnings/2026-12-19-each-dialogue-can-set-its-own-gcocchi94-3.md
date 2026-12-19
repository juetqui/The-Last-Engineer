---
title: "Each dialogue can set its own body font, portrait frame, panel background and panel material; empty ones fall back to what the dialogue UI prefab already has"
author: Gcocchi94
date: 2026-12-19
branch: feature/dialogue-style
cost: { minutes: 44, tokens: 115362 }
id: l-b46be213
scope: repo
status: active
replaces: l-bab11288
src: agent
touches:
  - TheLastEngineer/Assets/Scripts/Dialogue/Data/DialogueData.cs
  - TheLastEngineer/Assets/Scripts/Dialogue/Examples/UIGlitchPanel.cs
  - TheLastEngineer/Assets/Scripts/Dialogue/UI/DialogueUI.cs
  - TheLastEngineer/Assets/Scripts/Dialogue/Rules/DialogueTextGlitchRules.cs
  - TheLastEngineer/Assets/Tests/EditMode/DialogueRulesTests.cs
  - TheLastEngineer/Assets/Scripts/Dialogue/UI/DialogueTextGlitch.cs
  - TheLastEngineer/Assets/Scripts/Dialogue/Editor/DialogueSystemCreator.cs
  - TheLastEngineer/Assets/Scripts/Dialogue/Rules/TextGlitchSettings.cs
---

## Decided
Chosen by the user on 2026-12-18/19.
- A dialogue asset has four optional style fields: body font (body text only, not the speaker name), portrait frame sprite, panel background sprite, panel material. Applied once when the dialogue begins.
- Empty fields fall back to what the prefab already has; no default fields to fill by hand.
- The panel material is swapped through the panel's glitch component, which makes its own copy so the glitch keeps animating. A material with another shader is applied as-is and the glitch pauses until a glitch material comes back.
- The old single "panel sprite" field now drives the portrait frame (user's choice), so a dialogue that had set it shows that sprite as the frame.
Chosen by the user on 2026-12-19.
- A dialogue asset has a "glitch text" checkbox; when on, the whole body text of that dialogue distorts (constant per-letter jitter plus random bursts where a horizontal slice jumps sideways and stretches). Other dialogues are untouched.
- Intensity, rates and burst timing are one setting on the UI's text component, the same for every glitched dialogue.
- Only the glitch distortion was built; shake and wave were offered and not chosen.
- It moves TextMeshPro vertices only (no shader), so it works with the typewriter: only letters already revealed are displaced.
Chosen by the user on 2026-12-19, replacing the earlier "one global setting on the UI".
- Each dialogue owns its glitch values (jitter, rate, bursts, offset, stretch, slice height) under its "Glitch Text" checkbox.
- The same checkbox and values glitch both the body text and the speaker name.
- The text components hold no values of their own (only "use unscaled time"); they read the dialogue's settings by reference every frame, so editing the dialogue asset in Play Mode shows at once. A changed burst interval reschedules the next burst immediately.

## Tried and ruled out
- Assigning the material straight to the panel Image: the glitch keeps animating its old copy, so the new material would be static.
- Only accepting glitch-shader materials: the user wanted plain materials allowed, without glitch.
Options not chosen, none was tried:
- Marking single words with an inline <link> tag, or a per-line checkbox: the user wanted it per whole dialogue.
- Per-tag or per-dialogue strength: one global setting was preferred.
- Global values on the UI component: the user wanted per-dialogue values.
- A "Preview" checkbox forcing the glitch on for tuning: the user stopped that and asked for per-dialogue values instead.
- Separate checkbox or separate values for the speaker name: not chosen.

## Watch out
- The glitch material's Tint multiplies the sprite: the default cyan tint (red 0) turns a red panel sprite almost black. Give a differently colored sprite its own material with a matching tint.
- Only sprites/material change; Image type, color and alpha (0.64 on the panel) stay as in the prefab.

In the code:
- DialogueData: _bodyFont, _portraitBorderSprite ([FormerlySerializedAs("_panelSprite")]), _dialoguePanelSprite, _dialoguePanelMaterial.
- DialogueUI.ApplyStyle (called from DialogueManager.Begin); optional refs _dialoguePanelImage, _portraitBorderImage, _dialoguePanelGlitch, each falling back to the prefab's DialoguePanel / Border_Portrait.
- UIGlitchPanel.SetSourceMaterial / DefaultSourceMaterial (Scripts/Dialogue/Examples).
- The text component must be added by hand to the body text of the dialogue prefab; without it the checkbox does nothing (no error).
- While active it rebuilds the text mesh every frame (ForceMeshUpdate); it is idle otherwise.

- DialogueData._glitchText; DialogueUI._textGlitch (empty = DialogueTextGlitch on the typewriter's text), toggled in ApplyStyle, off in Close.
- UI/DialogueTextGlitch.cs (component), Rules/DialogueTextGlitchRules.cs (pure math, EditMode tests in DialogueRulesTests).
- DialogueSystemCreator adds and wires the component; Prefabs/Level/DialogueSystem.prefab does not have it yet.
- Edits to a dialogue asset in Play Mode stay in the asset after leaving Play (it is a ScriptableObject).
- Both text objects of the dialogue prefab (body text and speaker name) need the text glitch component added by hand; without it that text simply doesn't glitch.

- Rules/TextGlitchSettings.cs (serializable, Validate() called from DialogueData.OnValidate, tested in DialogueRulesTests).
- DialogueData._textGlitchSettings; DialogueTextGlitch.SetSettings(settings or null); DialogueUI._textGlitch / _speakerGlitch via SetTextGlitch; DialogueSystemCreator adds both.
