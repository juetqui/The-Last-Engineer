# TheLastEngineer/Assets/Scripts/Gameplay/Platform/StateMachine/PlatformStateMachine.cs

- PlatformStateMachine · class · L1-L45 — public class PlatformStateMachine
- Inactive · variable · L7-L7 — public IPlatformState Inactive { get; private set; }
- Waiting · variable · L8-L8 — public IPlatformState Waiting { get; private set; }
- Moving · variable · L9-L9 — public IPlatformState Moving { get; private set; }
- Returning · variable · L10-L10 — public IPlatformState Returning { get; private set; }
- Tostop · variable · L11-L11 — public IPlatformState Tostop { get; private set; }
- Current · variable · L13-L13 — public IPlatformState Current => _current;
- Last · variable · L14-L14 — public IPlatformState Last => _last;
- PlatformStateMachine · method · L16-L26 — public PlatformStateMachine(PlatformController controller, bool startsActive)
- Tick · method · L28-L28 — public void Tick(float deltaTime) => _current?.Tick(deltaTime);
- TransitionTo · method · L30-L38 — public void TransitionTo(IPlatformState next)
- ToInactive · method · L40-L40 — public void ToInactive() => TransitionTo(Inactive);
- ToWaiting · method · L41-L41 — public void ToWaiting() => TransitionTo(Waiting);
- ToMoving · method · L42-L42 — public void ToMoving() => TransitionTo(Moving);
- ToReturning · method · L43-L43 — public void ToReturning() => TransitionTo(Returning);
- ToStop · method · L44-L44 — public void ToStop() => TransitionTo(Tostop);
