# TheLastEngineer/Assets/Scripts/Gameplay/Connection/TubeLight.cs

- TubeLight · class · L4-L121 — [RequireComponent(typeof(Renderer))]
- Mode · enum · L18-L18 — private enum Mode { Idle, TurningOn, TurningOff }
- IsFull · variable · L25-L25 — public bool IsFull => Mathf.Approximately(_step, 1f);
- IsEmpty · variable · L26-L26 — public bool IsEmpty => Mathf.Approximately(_step, 0f);
- Awake · method · L28-L34 — private void Awake()
- Update · method · L36-L56 — private void Update()
- ApplyStep · method · L58-L64 — private void ApplyStep()
- SetColor · method · L68-L74 — public void SetColor(Color color)
- PlayFill · method · L81-L99 — public void PlayFill(bool fill)
- TurnOn · method · L101-L105 — public void TurnOn()
- TurnOff · method · L107-L111 — public void TurnOff()
- SetInstant · method · L113-L120 — public void SetInstant(bool fill)
