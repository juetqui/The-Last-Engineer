# TheLastEngineer/Assets/Scripts/Gameplay/Glitch/State Machine/GlitchStateMachine.cs

- GlitchStateMachine · class · L3-L20 — public class GlitchStateMachine
- Current · variable · L7-L7 — public IState Current {  get; private set; }
- Change · method · L9-L17 — public void Change(IState next)
- Tick · method · L19-L19 — public void Tick(float dt) => Current.Tick(dt);
