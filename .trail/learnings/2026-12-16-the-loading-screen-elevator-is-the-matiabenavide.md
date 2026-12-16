---
title: "The loading screen elevator is the team's open two-tower platform, shown empty, not a closed cabin"
author: Matiabenavide
date: 2026-12-16
branch: feature/loading-screen-wireframes
cost: { minutes: 1, tokens: 1473 }
id: l-2c284c4c
scope: repo
status: active
src: agent
touches:
  - TheLastEngineer/Assets/Scripts/LevelLoader.cs
---

## Decided
- The elevator in all three elevator proposals (front, isometric, looking down) follows the silhouettes the user supplied: two side towers joined by a low bridge. The user wants it empty, with no engineer on it.
- The two silhouettes share one outline and differ only in the perforated grilles, so the viewer has a switch to compare them. Which one ships is not chosen yet.

## Tried and ruled out
- The earlier closed cabin with the engineer inside: replaced by the user's references.
- Changing only the front view: the user wanted the three views to match.
- Extruding the full detailed outline through the whole depth: the small deck blocks turned into long bars and the bridge read like a piano keyboard. The main masses run the full depth and the small blocks are short pieces at the front.

## Watch out
- The references only show the front. Depth and deck panels in the isometric and top views are estimates, and the inner colors and lights are a proposal; check them against the real model before final art.
- The grille switch has no effect looking down, because the front face isn't visible there.

In the code: `TheLastEngineer/doc/ui/loading-screen/index.html` (OUTLINE, HOLES, MASSES, DEPTH, elevatorFront, elevatorVolume); references ascensor_silueta.svg and ascensor_silueta_simple.svg in the same folder. The outline is copied into the page, so editing the SVGs does not update it. In the game this screen is driven by `LevelLoader` (`TheLastEngineer/Assets/Scripts/LevelLoader.cs`).
