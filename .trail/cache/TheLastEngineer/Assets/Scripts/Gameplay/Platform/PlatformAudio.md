# TheLastEngineer/Assets/Scripts/Gameplay/Platform/PlatformAudio.cs

- PlatformAudio · class · L10-L251 — [RequireComponent(typeof(AudioSource))]
- Awake · method · L74-L102 — private void Awake()
- OnEnable · method · L105-L114 — private void OnEnable()
- OnDisable · method · L116-L128 — private void OnDisable()
- OnDestroy · method · L130-L134 — private void OnDestroy()
- HandlePoweredOn · method · L136-L136 — private void HandlePoweredOn() => Apply(HumSignal.PoweredOn);
- HandleBecameInactive · method · L137-L137 — private void HandleBecameInactive() => Apply(HumSignal.BecameInactive);
- HandleFadeCompleted · method · L138-L138 — private void HandleFadeCompleted() => Apply(HumSignal.FadeCompleted);
- HandlePassengerChanged · method · L140-L152 — private void HandlePassengerChanged(bool hasPassenger)
- HandleMovingChanged · method · L154-L160 — private void HandleMovingChanged(bool isMoving)
- Apply · method · L162-L186 — private void Apply(HumSignal signal)
- StartFade · method · L188-L196 — private void StartFade(float target, float fullDuration, Ease ease)
- RefreshLoad · method · L198-L212 — private void RefreshLoad()
- ApplyLoad · method · L214-L219 — private void ApplyLoad(float load)
- PlayLanding · method · L221-L233 — private void PlayLanding()
- Silence · method · L235-L250 — private void Silence()
