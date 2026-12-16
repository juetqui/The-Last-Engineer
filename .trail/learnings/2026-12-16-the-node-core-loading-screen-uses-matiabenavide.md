---
title: "The node core loading screen uses the team's giant crystal, with a switch for its four views and an automatic turn"
author: Matiabenavide
date: 2026-12-16
branch: feature/loading-screen-wireframes
cost: { minutes: 3, tokens: 45404 }
id: l-55dac3de
scope: repo
status: active
src: agent
touches:
  - TheLastEngineer/Assets/Scripts/LevelLoader.cs
---

## Decided
- The generic gem in the node core proposal is replaced by the user's giant crystal, drawn from four line-art views at 0, 90, 180 and 270 degrees. A switch picks a fixed view, or a turn mode that changes view on each charge change.
- The user chose flat cel-shaded faces over neon lines on a dark fill. Their original strokes stay on top, unchanged.

## Tried and ruled out
- Neon lines only, and a manual-only switch: offered, not chosen.

## Watch out
- The line art has no fills or normals. Faces were computed as the regions the lines enclose, and each face's tone is an estimate, so compare with the real model before final art.
- Hidden edges stop slightly short of the line they touch, so region detection needs a snap tolerance.
- The turn jumps between four views; it is not a smooth rotation.

In the code: `TheLastEngineer/doc/ui/loading-screen/index.html` (CRYSTALS, option D: ANGLES, angle, glints); sources cristal_gigante_lineas_y0/y90/y180/y270.svg in the same folder. Their data is copied into the page, so editing the SVGs does not update it. In the game this screen is driven by `LevelLoader` (`TheLastEngineer/Assets/Scripts/LevelLoader.cs`) and the charge colors come from `GlitchPalette`.
