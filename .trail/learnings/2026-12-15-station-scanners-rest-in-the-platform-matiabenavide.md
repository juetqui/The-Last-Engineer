---
title: "Station scanners rest in the platform's glitch palette color instead of their material's own, and still tint to the blink color while targeted"
author: Matiabenavide
date: 2026-12-15
branch: feature/station-light-palette-color
cost: { minutes: 1, tokens: 1242 }
id: l-d7d03cb5
scope: repo
status: active
src: agent
---

## Decided
- The palette color of the level the platform's connection requires replaces the material's own color in every state except targeted, including unpowered, from scene load (user's choice). The material's fixed cyan was the same one the station lights used to have, so otherwise scanners and lights would no longer match.
- While the platform heads to the station the scanners still fade to the station's blink color.
- The station hands the color to all its scanners along with its own lit color; the falloff scanner inherits it.

## Tried and ruled out
- Palette color in every state, dropping the blink tint: offered, the user kept the tint (no reason given).
- Palette color only while powered, material color when unpowered: offered and not chosen (no reason given).

## Watch out
- The station looks its scanners up on first use and each scanner keeps the color until its material exists, because the platform's Awake can run before theirs.
- A scanner nobody gives a color to keeps its material's own color.
- Compiled only; not yet checked in Play Mode when this was written.

In the code: StationScannerEffect.SetBaseColor / _baseColor, RouteStationLight.SetOnColor / Scanners, PlatformStationLights.Awake; shader property _Color.
