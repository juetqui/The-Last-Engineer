# TheLastEngineer/Assets/Scripts/Gameplay/Platform/StationFalloffScannerEffect.cs

- StationFalloffScannerEffect · class · L9-L168 — public class StationFalloffScannerEffect : StationScannerEffect
- FalloffMode · enum · L17-L25 — private enum FalloffMode
- Awake · method · L47-L53 — protected override void Awake()
- OnDestroy · method · L55-L59 — protected override void OnDestroy()
- SetState · method · L62-L86 — public override void SetState(StationScanState state, Color blinkColor)
- IsFixedAtMax · method · L88-L88 — private bool IsFixedAtMax() => _mode == FalloffMode.Fixed && !_falloffTween.isAlive && _falloff >= MaxFalloff;
- StartPingPong · method · L91-L110 — private void StartPingPong()
- PingPongLoop · method · L112-L117 — private void PingPongLoop()
- RiseToMax · method · L119-L147 — private void RiseToMax()
- TweenFalloff · method · L149-L161 — private void TweenFalloff(float target, float duration, Ease ease)
- SetFalloff · method · L163-L167 — private void SetFalloff(float value)
