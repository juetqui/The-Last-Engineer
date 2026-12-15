---
title: The name-organizing editor tool treats Unity duplicate suffixes as the same name and numbers objects in Hierarchy order
author: Matiabenavide
date: 2026-12-15
branch: feature/name-organizer-tool
cost: { minutes: 1, tokens: 1405 }
id: l-ae26152f
scope: repo
status: active
src: agent
---

## Decided
- Objects count as "the same name" after stripping the " (n)" suffix Unity adds on duplicate, so already-duplicated objects ("Pared", "Pared (1)", "Pared (7)") can be re-numbered.
- Numbering follows Hierarchy order (scene load order, then sibling-index path from the root), not click order.
- The base name is a text field pre-filled with the first object's base name and editable by the user; objects whose base name differs are dropped from the editor selection when organizing.
- Output: first object "Name", then "Name (01)", "Name (02)"... (minimum 2 digits), as one undo step.

## Tried and ruled out
- Exact-name comparison: Unity duplicates never share an exact name, so the tool would keep almost nothing.
- Selection (click) order: user preferred Hierarchy order.
- Auto-picking the most repeated or first name with no way to change it: user wanted to type the name.

## Watch out
- The pre-filled name stops following the selection once the user types in the field; it resets only when the selection becomes empty.

In the code:
- TheLastEngineer/Assets/Editor/NameOrganizerWindow.cs: NameOrganizerWindow.GetBaseName, CompareHierarchyOrder, Organize (menu Tools/Name Organizer)
