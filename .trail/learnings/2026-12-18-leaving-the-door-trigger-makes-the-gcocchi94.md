---
title: "Leaving the door trigger makes the connections drop their node, which vanishes, so the doors close but can reopen"
author: Gcocchi94
date: 2026-12-18
branch: feature/door-trigger-discards-node
cost: { minutes: 1, tokens: 1383 }
id: l-5c280ac4
scope: repo
status: active
src: agent
---

## Decided
When the player leaves the door trigger, every connection that powers its assigned doors releases its node and the node disappears (its GameObject is deactivated, so it can't be picked up again). The doors close and the tube lights drain through the normal unplug events, not by force. Plugging another right-level node into the connection opens the doors again. The trigger still fires once per load of the level. The connections are found automatically among the doors' activation sources, so the level designer only assigns doors.

## Tried and ruled out
- Locking the doors for good (DoorsView.LockClosed + TubeLightController.PowerOff): the user wants the doors to be reopenable with another node. Both methods stay in the code; this trigger just doesn't call them anymore.
- Leaving the node in the connection but dimmed, or dropping it on the floor: the user chose to make it disappear.
- A hand-assigned list of connections on the trigger: deriving them from the doors' sources avoids double setup.

## Watch out
Deactivating the node doesn't send OnTriggerExit, so it can stay in the player's interactable list. NodeController.CanInteract checks isActiveAndEnabled so a vanished node can't be grabbed.

In the code: DoorLockTrigger.ReleaseNodes / CacheConnections → Connection.DiscardNode → NodeController.Discard (UnsetNode on its IConnectable, then SetActive(false)). Class and serialized fields of DoorLockTrigger keep their names so the DoorLocker prefab keeps its references.
