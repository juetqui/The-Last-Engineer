# TheLastEngineer/Assets/Scripts/Gameplay/Platform/RouteStationLight.cs

- RouteStationLight · class · L11-L203 — public class RouteStationLight : MonoBehaviour
- Awake · method · L39-L86 — private void Awake()
- OnDestroy · method · L88-L97 — private void OnDestroy()
- Scanners · variable · L99-L99 — private StationScannerEffect[] Scanners => _scanners ??= GetComponentsInChildren<StationScannerEffect>(true);
- SetOnColor · method · L105-L114 — public void SetOnColor(Color color)
- TurnOn · method · L117-L121 — public void TurnOn()
- TurnOff · method · L124-L128 — public void TurnOff()
- Arrived · method · L131-L135 — public void Arrived()
- Departed · method · L138-L138 — public void Departed() => SetScannerState(StationScanState.Idle);
- StartBlinking · method · L141-L148 — public void StartBlinking()
- BlinkLoop · method · L150-L154 — private void BlinkLoop()
- FadeTo · method · L156-L169 — private void FadeTo(Color target)
- SetScannerState · method · L171-L178 — private void SetScannerState(StationScanState state)
- SetMoving · method · L181-L188 — private void SetMoving(bool moving)
- Apply · method · L190-L202 — private void Apply(Color color)
