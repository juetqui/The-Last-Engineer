---
title: "A wrong node plugged into a connection is announced on its own event, not on the node-connected event"
author: Gcocchi94
date: 2026-12-15
branch: main
cost: { minutes: 6, tokens: 61066 }
id: l-0f315287
scope: repo
status: active
src: agent
---

## Decided
When a node whose glitch level doesn't match the connection's required level is plugged in, the connection announces it on a separate event (true on plug, false on unplug). Only the negative-feedback particles listen to it. The existing node-connected event keeps firing only for correct nodes, always in true/false pairs.

## Tried and ruled out
- Firing the node-connected event with `true` for wrong nodes too: its 7 listeners (indicator view, platforms, bridge, wall fill, emissive listener, both feedbacks) read `true` as "correctly connected", so the indicator turned green and platforms activated with a wrong node.
- Making every listener compare the level against the required level: touches 7 files and any one forgotten breaks silently.
- Having the feedback poll IsConnected/IsCorrectlyConnected: still needs a signal when a wrong node is removed.

## Watch out
- Unplugging a wrong node must announce false on the new event, or the error particles stay on (the old code announced nothing for wrong nodes on unplug).
- The error particles loop because the wall prefab overrides looping=1 / playOnAwake=0 on the nested vfx_EasyExplosion; the source prefab itself is one-shot.

In the code: Connection.SetNode / UnsetNode, new event OnIncorrectConnectionChanged(bool); ConnectionNegativeFeedback subscribes to it. Prefab: Assets/Prefabs/Level/Wall_Connection.prefab, child RefuezoNegativo.
