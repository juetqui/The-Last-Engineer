using UnityEngine;

public class GlitchReintegratingState : IState, IGlitchInterruptible
{
    private readonly Glitcheable g;
    private TimerController t;
    
    private IState _next;
    private IState _nextInterrupt;
    
    private float _elapsed;
    private float _duration;
    private float _startAlpha;
    private float _transitionCD;

    private bool _isChangingState;

    // Without a TimerController there is no pause, as before _transitionCD existed.
    private const float DefaultTransitionCD = 0f;

    public GlitchReintegratingState(Glitcheable g) { this.g = g; }
    public void SetNext(IState next, IState nextInterrupt)
    {
        _next = next;
        _nextInterrupt = nextInterrupt;
    }

    private float ReadCurrentAlpha() => g.GetAlpha();

    public void Enter()
    {
        _isChangingState = false;
        t = g._timer;
        _elapsed = 0f; _duration = t ? t.TransparencyDuration : 1f;
        _transitionCD = t ? t.TransitionCD : DefaultTransitionCD;
        _startAlpha = ReadCurrentAlpha();

        g.HologramSwitch(false);
        g.SetBoolCorrupted(1f);
        g.SetParticles(true, 1f);
        g.PlaySfx(g._sounds ? g._sounds.endSFX : null);
        g.SetColliders(true);
    }

    public void Tick(float dt)
    {
        _elapsed += dt;
        float raw = Mathf.Clamp01(_elapsed / _duration);
        float e = EaseUtil.InOutQuad(raw);

        float alpha = Mathf.Lerp(_startAlpha, 1f, e);
        g.SetAlpha(alpha);
        g.SetFeedbackAlpha(1f - alpha);

        if (raw < 1f || _isChangingState) return;

        // Pause once fully visible: it stays corrupted (particles + shader) until the cooldown ends.
        // Still interruptible: taking the charge goes to Idle through Interrupt().
        if (_elapsed < _duration + _transitionCD) return;

        _isChangingState = true;
        // g.HologramSwitch(false);
        g.SetParticles(false, 1f);
        g.SetBoolCorrupted(0f);
        g.FSM?.Change(_next);
    }

    public void Exit() { }

    public void Interrupt()
    {
        g.FSM?.Change(_nextInterrupt);
    }
}
