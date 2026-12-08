---
title: "UI component PSDs are written by hand from the wireframe SVG, and the layer count must be positive or Photoshop won't open them"
author: Matiabenavide
date: 2026-12-08
branch: main
cost: { minutes: 19, tokens: 113499 }
id: l-946023bb
scope: repo
status: active
src: agent
touches:
  - TheLastEngineer/doc/ui/input-hud/index.html
---

## Decided
- UI wireframes in doc/ui/<screen>/ follow one pattern: a Figma-importable SVG with named layers + an index.html viewer served by the `ui-wireframes` launch config (port 5179), then, once approved, a <Screen>_Components.psd of 1920x1080 RGB 8-bit, with groups, each layer at its on-screen position cropped to its content, and text rasterized.
- Layers are rasterized in the browser (system fonts such as Bahnschrift/Consolas render the same as in the SVG): isolate each id with visibility hidden on the root and visible on the element, draw it to a canvas, crop to alpha and send the RGBA to a temporary receiver on 127.0.0.1. Node assembles the PSD with uncompressed (raw) channels; no npm dependencies.

## Tried and ruled out
- A negative layer count (-N) in the Layer Info section: Photoshop answers "unexpected end-of-file". A negative count means the merged image carries an extra alpha channel, which a 3-channel header doesn't have.

## Watch out
- Before calling a generated PSD done, compare its structure field by field with one that is known to open (PauseMenu_Components.psd): positive count, groups as `lsct` 1/3 with blend `pass`, merged image raw RGB with no alpha.
- Re-reading the file with your own parser doesn't prove Photoshop will open it: that parser accepted the negative count.

In the code: doc/ui/preview-server.js, .claude/launch.json (ui-wireframes), doc/ui/input-hud/ (InputHUD_Wireframes_Figma.svg, index.html, InputHUD_Components.psd). The generator/builder scripts stayed in the session's scratchpad and are not in the repo.
