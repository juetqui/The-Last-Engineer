# TheLastEngineer/Assets/Scripts/Gameplay/Connection/TubeLight.cs

- TubeLight · class · L4-L107 — [RequireComponent(typeof(Renderer))]
- Mode · enum · L15-L15 — private enum Mode { Idle, TurningOn, TurningOff }
- IsFull · variable · L22-L22 — public bool IsFull => Mathf.Approximately(_step, 1f);
- IsEmpty · variable · L23-L23 — public bool IsEmpty => Mathf.Approximately(_step, 0f);
- Awake · method · L25-L31 — private void Awake()
- Update · method · L33-L53 — private void Update()
- ApplyStep · method · L55-L60 — private void ApplyStep()
- PlayFill · method · L67-L85 — public void PlayFill(bool fill)
- TurnOn · method · L87-L91 — public void TurnOn()
- TurnOff · method · L93-L97 — public void TurnOff()
- SetInstant · method · L99-L106 — public void SetInstant(bool fill)
