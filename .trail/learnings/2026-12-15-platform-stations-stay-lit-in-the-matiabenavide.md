---
title: "Platform stations stay lit in the glitch palette color of the level their platform's connection requires, handed to them by the platform"
author: Matiabenavide
date: 2026-12-15
branch: feature/station-light-palette-color
cost: { minutes: 6, tokens: 72266 }
id: l-a56012c1
scope: repo
status: active
src: agent
---

## Decided
- The platform side reads the level its connection requires and gives the palette color to every station on its route, because it already knows all its stations and nothing has to be wired in scenes (user's choice).
- The plain palette color is used, with no multiplier (user's choice), although it is about twice as bright as the cyan the prefab had.
- This replaces the per-station serialized "on" color; the blink color stays per station.

## Tried and ruled out
- A platform reference on each station, read in its own Awake: every station instance would need wiring by hand (about 31 in DrillRooms alone).
- Palette color times a per-station multiplier of 0.5, which would have kept the old brightness: the user preferred the plain palette color.
- The palette's emission color: offered and not chosen; about three times the old brightness.

## Watch out
- The platform's cached required level is only filled when the connection initializes, after Awake; read it from the connection instead.
- The old on color is still stored in the station prefab but ignored.
- Compiled only; not yet checked in Play Mode when this was written.

In the code: PlatformController.RequiredLevel, PlatformStationLights.Awake, RouteStationLight.SetOnColor, GlitchPalette.ColorFor; GrupoReceptores.prefab (_onColor).
