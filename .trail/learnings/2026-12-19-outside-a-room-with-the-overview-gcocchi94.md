---
title: "Outside a room with the overview the drone is tucked on the player's pivot, tiny and hidden; it grows out when the player enters such a room and shrinks back w…"
author: Gcocchi94
date: 2026-12-19
branch: feature/dron-room-presence
cost: { minutes: 17, tokens: 104847 }
id: l-a94146e7
scope: repo
status: active
src: agent
touches:
  - TheLastEngineer/Assets/Art-2/Gabi/DronController.cs
  - TheLastEngineer/Assets/Art-2/Gabi/DronOverviewFlight.cs
  - TheLastEngineer/Assets/Art-2/Gabi/DronOverviewAnimator.cs
---

## Decided
- The trigger is the player standing in a room where the overview is available (same check as the OnEagle animation), not the overview mode being active.
- Inside such a room the drone behaves as before: follows within the horizontal range at the fixed height, original scale, visible, and still climbs off-screen when the overview is entered.
- Outside: sits on the player's pivot at a small fraction of its original scale with renderers and lights off. Entering: shows on the first frame, then grows to its original scale while moving from the pivot to its follow position. Leaving: the reverse, hiding once fully shrunk.
- The max scale is whatever scale the drone has in the scene/prefab (captured at start); the min is a fraction of it.
- The room-presence logic lives in the existing animator-driver script (it already polls the room), at the user's request, instead of a new component.
- Hiding is owner-keyed in the drone controller: the room presence and the overview climb each ask to hide, and the drone stays hidden while either does, so they can't turn renderers back on behind each other.
- After respawn it comes back tucked and grows again if the player is in such a room.

## Tried and ruled out
- A separate presence component: the user preferred extending the animator-driver script.
- Staying on the pivot while grown: the user wanted the usual follow inside the room.
- Each script keeping its own render toggle: two toggles over the same renderers can re-show what the other hid.

## Watch out
- In scenes without a room overview controller the drone stays tucked and hidden (it is never "in a room").
- Components may call SetHidden/SetPresence from OnEnable before the controller's Awake; both initialise lazily.

In the code: TheLastEngineer/Assets/Art-2/Gabi/DronController.cs (SetPresence(presence, scaleMultiplier), SetHidden(owner, hidden), position = Lerp(pivot, follow, presence) + flight height), DronOverviewAnimator.cs (_growDuration 0.5, _shrinkDuration 0.5, _presenceCurve, _minScale 0.01), DronOverviewFlight.cs (uses SetHidden instead of its own RenderVisibilityToggle).
