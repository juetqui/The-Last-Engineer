# TheLastEngineer/Assets/Scripts/Gameplay/Glitch/State Machine/GlitchReintegratingState.cs

- GlitchReintegratingState · class · L3-L65 — public class GlitchReintegratingState : IState, IGlitchInterruptible
- GlitchReintegratingState · method · L17-L17 — public GlitchReintegratingState(Glitcheable g) { this.g = g; }
- SetNext · method · L18-L22 — public void SetNext(IState next, IState nextInterrupt)
- ReadCurrentAlpha · method · L24-L24 — private float ReadCurrentAlpha() => g.GetAlpha();
- Enter · method · L26-L38 — public void Enter()
- Tick · method · L40-L57 — public void Tick(float dt)
- Exit · method · L59-L59 — public void Exit() { }
- Interrupt · method · L61-L64 — public void Interrupt()
