# TheLastEngineer/Assets/Scripts/Gameplay/Platform/PlatformAudio.cs

- PlatformAudio · class · L10-L246 — [RequireComponent(typeof(AudioSource))]
- Awake · method · L69-L97 — private void Awake()
- OnEnable · method · L100-L109 — private void OnEnable()
- OnDisable · method · L111-L123 — private void OnDisable()
- OnDestroy · method · L125-L129 — private void OnDestroy()
- HandlePoweredOn · method · L131-L131 — private void HandlePoweredOn() => Apply(HumSignal.PoweredOn);
- HandleBecameInactive · method · L132-L132 — private void HandleBecameInactive() => Apply(HumSignal.BecameInactive);
- HandleFadeCompleted · method · L133-L133 — private void HandleFadeCompleted() => Apply(HumSignal.FadeCompleted);
- HandlePassengerChanged · method · L135-L147 — private void HandlePassengerChanged(bool hasPassenger)
- HandleMovingChanged · method · L149-L155 — private void HandleMovingChanged(bool isMoving)
- Apply · method · L157-L181 — private void Apply(HumSignal signal)
- StartFade · method · L183-L191 — private void StartFade(float target, float fullDuration, Ease ease)
- RefreshLoad · method · L193-L207 — private void RefreshLoad()
- ApplyLoad · method · L209-L214 — private void ApplyLoad(float load)
- PlayLanding · method · L216-L228 — private void PlayLanding()
- Silence · method · L230-L245 — private void Silence()
