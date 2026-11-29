# TheLastEngineer/Assets/Scripts/Gameplay/Connection/ConnectionPulseView.cs

- ConnectionPulseView · class · L11-L67 — public abstract class ConnectionPulseView : MonoBehaviour
- OffColor · variable · L22-L22 — protected abstract Color OffColor { get; }
- CurrentColor · variable · L23-L23 — protected abstract Color CurrentColor { get; }
- OnColorFor · method · L24-L24 — protected abstract Color OnColorFor(GlitchState level);
- ApplyColor · method · L25-L25 — protected abstract void ApplyColor(Color color);
- CacheComponents · method · L26-L26 — protected abstract void CacheComponents();
- Awake · method · L30-L35 — private void Awake()
- Start · method · L37-L40 — private void Start()
- OnDestroy · method · L42-L48 — private void OnDestroy()
- OnNodeConnected · method · L50-L50 — private void OnNodeConnected(GlitchState _, bool connected) => ApplyState(connected);
- ApplyState · method · L53-L60 — private void ApplyState(bool keepOn)
- StartPulse · method · L62-L66 — private void StartPulse()
