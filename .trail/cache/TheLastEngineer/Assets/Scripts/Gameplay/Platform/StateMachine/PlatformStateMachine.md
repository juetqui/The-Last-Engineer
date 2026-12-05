# TheLastEngineer/Assets/Scripts/Gameplay/Platform/StateMachine/PlatformStateMachine.cs

- PlatformStateMachine · class · L1-L41 — public class PlatformStateMachine
- Inactive · variable · L7-L7 — public IPlatformState Inactive { get; private set; }
- Waiting · variable · L8-L8 — public IPlatformState Waiting { get; private set; }
- Moving · variable · L9-L9 — public IPlatformState Moving { get; private set; }
- Current · variable · L11-L11 — public IPlatformState Current => _current;
- Last · variable · L12-L12 — public IPlatformState Last => _last;
- PlatformStateMachine · method · L14-L24 — public PlatformStateMachine(PlatformController controller, bool startsActive)
- Tick · method · L26-L26 — public void Tick(float deltaTime) => _current?.Tick(deltaTime);
- TransitionTo · method · L28-L36 — public void TransitionTo(IPlatformState next)
- ToInactive · method · L38-L38 — public void ToInactive() => TransitionTo(Inactive);
- ToWaiting · method · L39-L39 — public void ToWaiting() => TransitionTo(Waiting);
- ToMoving · method · L40-L40 — public void ToMoving() => TransitionTo(Moving);
