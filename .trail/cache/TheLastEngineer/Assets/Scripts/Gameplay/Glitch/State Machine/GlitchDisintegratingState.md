# TheLastEngineer/Assets/Scripts/Gameplay/Glitch/State Machine/GlitchDisintegratingState.cs

- GlitchDisintegratingState · class · L3-L80 — public class GlitchDisintegratingState : IState, IGlitchInterruptible
- GlitchDisintegratingState · method · L16-L16 — public GlitchDisintegratingState(Glitcheable g) { this.g = g; }
- Enter · method · L18-L29 — public void Enter()
- Tick · method · L31-L57 — public void Tick(float dt)
- Exit · method · L59-L61 — public void Exit()
- ResetAndReturn · method · L63-L68 — public GlitchDisintegratingState ResetAndReturn()
- SetNext · method · L70-L74 — public void SetNext(IState nextNormal, IState nextInterrupt)
- Interrupt · method · L76-L79 — public void Interrupt()
