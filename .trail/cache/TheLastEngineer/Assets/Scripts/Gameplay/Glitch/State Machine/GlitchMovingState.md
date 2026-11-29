# TheLastEngineer/Assets/Scripts/Gameplay/Glitch/State Machine/GlitchMovingState.cs

- GlitchMovingState · class · L3-L124 — public class GlitchMovingState : IState
- GlitchMovingState · method · L22-L22 — public GlitchMovingState(Glitcheable g) { this.g = g; }
- SetNext · method · L23-L23 — public void SetNext(IState next) { _next = next; }
- Enter · method · L25-L66 — public void Enter()
- Tick · method · L68-L93 — public void Tick(float dt)
- Exit · method · L95-L106 — public void Exit()
- ApplyPose · method · L109-L123 — private void ApplyPose(Vector3 pos, Quaternion rot)
