---
title: "Some older scripts are Windows-1252 with CRLF, not UTF-8: edit them byte-preserving with perl, not the edit tool or sed"
author: Matiabenavide
date: 2026-12-02
branch: feature/proximity-feedback-zone
cost: { minutes: 3, tokens: 53780 }
id: l-b8e36bc1
scope: repo
status: active
src: agent
touches:
  - TheLastEngineer/.idea/.idea.TheLastEngineer/.idea/indexLayout.xml
---

## Decided
- Edit legacy-encoded scripts with perl (`perl -i -pe`), writing explicit "\r\n" line endings, so the encoding and CRLF stay as they are.

## Tried and ruled out
- The Edit tool: it refuses files that aren't UTF-8.
- `sed -i` with `a\` and `\r`: it wrote a literal "r" line and LF endings. Reverted.

## Watch out
- Run `file <path>` first. "ISO-8859 text, with CRLF" means the file is legacy-encoded (it has Spanish accents in comments).

In the code: Assets/Scripts/UI/PauseMenu.cs is one of them.
