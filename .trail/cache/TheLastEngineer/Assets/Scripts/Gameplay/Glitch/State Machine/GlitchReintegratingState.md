# TheLastEngineer/Assets/Scripts/Gameplay/Glitch/State Machine/GlitchReintegratingState.cs

- GlitchReintegratingState · class · L3-L74 — public class GlitchReintegratingState : IState, IGlitchInterruptible
- GlitchReintegratingState · method · L21-L21 — public GlitchReintegratingState(Glitcheable g) { this.g = g; }
- SetNext · method · L22-L26 — public void SetNext(IState next, IState nextInterrupt)
- ReadCurrentAlpha · method · L28-L28 — private float ReadCurrentAlpha() => g.GetAlpha();
- Enter · method · L30-L43 — public void Enter()
- Tick · method · L45-L66 — public void Tick(float dt)
- Exit · method · L68-L68 — public void Exit() { }
- Interrupt · method · L70-L73 — public void Interrupt()
