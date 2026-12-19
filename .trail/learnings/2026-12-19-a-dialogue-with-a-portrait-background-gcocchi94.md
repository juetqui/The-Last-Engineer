---
title: "A dialogue with a portrait background material always shows the portrait frame, hiding only the empty portrait image on lines without one"
author: Gcocchi94
date: 2026-12-19
branch: main
cost: { minutes: 2, tokens: 92975 }
id: l-0c47bcb7
scope: repo
status: active
src: agent
touches:
  - TheLastEngineer/Assets/Art-2/Shaders/Shader Materials/M_Objects.mat
  - TheLastEngineer/Assets/Prefabs/Level/DialogueSystem.prefab
  - TheLastEngineer/Assets/Scripts/Dialogue/Data/DialogueData.cs
  - TheLastEngineer/Assets/Scripts/Dialogue/Editor/DialogueSystemCreator.cs
  - TheLastEngineer/Assets/Scripts/Dialogue/Examples/Dialogue/Dialogue_AvatarFrame 1.png
  - TheLastEngineer/Assets/Scripts/Dialogue/Examples/Dialogue/Dialogue_AvatarFrame 1.png.meta
  - TheLastEngineer/Assets/Scripts/Dialogue/Examples/Dialogue/Dialogue_AvatarFrame_Red.png
  - TheLastEngineer/Assets/Scripts/Dialogue/Examples/Dialogue/Dialogue_AvatarFrame_Red.png.meta
  - TheLastEngineer/Assets/Scripts/Dialogue/Examples/Dialogue/Dialogue_Box_Red.png
  - TheLastEngineer/Assets/Scripts/Dialogue/Examples/Dialogue/Dialogue_Box_Red.png.meta
---

## Decided
Chosen by the user on 2026-12-19.
- If a dialogue sets a portrait background material, the portrait frame (with its background, e.g. TV static) stays visible on every line, even lines with no portrait sprite.
- On those lines only the portrait Image itself is hidden, so no white box is drawn over the background.
- Dialogues without that material behave as before (frame hidden on lines without a portrait).

## Tried and ruled out
- Showing the empty portrait Image too: it renders as a white rectangle.

In the code:
- DialogueUI._alwaysShowPortraitFrame set in ApplyStyle from DialogueData.PortraitBackgroundMaterial; ApplyPortrait shows _portraitRoot (Border_Portrait) if hasPortrait || that flag, and sets _portraitImage.enabled = hasPortrait.
