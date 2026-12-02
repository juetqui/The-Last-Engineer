---
title: "Moving platforms always make the same fixed-time eased trip to the next station, and finish it even if the power is cut"
author: Matiabenavide
date: 2026-12-02
branch: fix/platform-fixed-trip-tween
cost: { minutes: 18, tokens: 134938 }
id: l-5c17ae66
scope: repo
status: active
src: agent
touches:
  - TheLastEngineer/Assets/Scripts/Gameplay/Platform/Rules/PlatformTrip.cs
  - TheLastEngineer/Assets/Scripts/Gameplay/Platform/Rules/RouteStep.cs
  - TheLastEngineer/Assets/Scripts/Gameplay/Platform/RouteManager.cs
  - TheLastEngineer/Assets/Scripts/Gameplay/Platform/PlatformMotor.cs
  - TheLastEngineer/Assets/Scripts/Gameplay/Platform/PlatformController.cs
  - TheLastEngineer/Assets/Scripts/Gameplay/Platform/StateMachine/MovingState.cs
  - TheLastEngineer/Assets/Scripts/Gameplay/Platform/StateMachine/WaitingState.cs
  - TheLastEngineer/Assets/Scripts/Gameplay/Platform/StateMachine/PlatformStateMachine.cs
  - TheLastEngineer/Assets/Tests/EditMode/PlatformTripTests.cs
  - TheLastEngineer/Assets/Tests/EditMode/RouteStepTests.cs
---

## Decided
- A trip goes from where the platform is to the next station, passing the route's waypoints without changing speed. It always lasts the move time with one ease (InOut by default): it accelerates on leaving and brakes on arriving, whatever the distance.
- Unplugging mid-trip doesn't brake: the platform finishes the trip with the normal curve and only then comes to rest (Inactive). "Powered off" is still raised right away, so the lights and the hum react as before.
- Replugging while at rest waits the station wait time first, except the very first activation, which leaves at once.
- A PrimeTween tween writes only the 0..1 progress; the platform's own Update turns it into a position and moves the Rigidbody, to keep the update order before the player and the passenger displacement.
- A route with no stations makes back-to-back single-segment trips without waiting.

## Tried and ruled out
- Integrating a speed tween each frame and braking from the current speed: plugging and unplugging quickly set a braking time of 2·distance/speed, minutes long when the speed was near zero, so the platform crawled to its target.
- Letting PrimeTween move the transform directly: it updates outside the platform's execution order and the passenger wouldn't get the displacement.

## Watch out
- The accel/decel time and ease Inspector fields were removed for a single travel ease; old values are lost.

In the code:
- Rules/PlatformTrip.cs (path by distance), RouteStep.StepsToNextStation, RouteManager.AppendPath
- PlatformController.BeginTrip / TravelStep / CompleteTrip, PlatformMotor.MoveTo, MovingState
- ToStopState and ReturningState were deleted; the state machine now builds its states before the first transition
