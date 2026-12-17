---
title: "Connection sparks take the required level's color by overriding the particle material's emission per renderer, at the palette's emissive intensity"
author: Julián
date: 2026-12-16
branch: feature/connection-spark-color
cost: { minutes: 18, tokens: 181362 }
id: l-093edbf3
scope: repo
status: active
src: agent
---

## Decided
- The sparks' blue came from the shared particle material's HDR emission, which the URP particle shader adds on top of the particle color. Each connection overrides that emission with a property block, so the shared material stays untouched and no material is instanced.
- Brightness is the palette's emissive intensity, not the old material's (user decision), because it matches the other emissives and is tuned in one place. Clean connections go from blue to the palette's cyan.
- It applies to every connection prefab using the same feedback script, not only the wall (user decision), because they share the effect.
- Only renderers whose material has emission enabled are overridden, so the smoke keeps its look.

## Tried and ruled out
- Changing only the particles' start color: the code already did it and the sparks still looked blue, because the emission is added, not multiplied.
- Keeping the old material's emission peak (4.05): cyan, yellow and magenta would look brighter than the old blue.
- Limiting it to the wall prefab: needs a serialized flag and a prefab edit.

## Watch out
- Outside Play Mode only the property block is written; start color is serialized and would dirty the scene.
- Changing the required level at runtime does not re-evaluate a plugged node, nor refresh the indicator light or the wall fill.
- Verified in an isolated Unity project with stub player and node, not yet in the real levels.

In the code: ConnectionPositiveFeedback.ApplyEmission (_EmissionColor, _EMISSION keyword, GlitchPalette.EmissionFor), Connection.OnRequiredLevelChanged / SetRequiredLevel, material DefaultParticle_azul.
