# TheLastEngineer/Assets/Scripts/Core/Utilities/RoomCameraSwitcher.cs

- RoomCameraSwitcher · class · L11-L119 — [DisallowMultipleComponent]
- ActiveCamera · variable · L30-L30 — public CinemachineCamera ActiveCamera => _activeCamera;
- ActiveFollow · variable · L31-L31 — public FollowController ActiveFollow { get; private set; }
- Awake · method · L33-L46 — private void Awake()
- OnEnable · method · L48-L52 — private void OnEnable()
- OnDisable · method · L54-L58 — private void OnDisable()
- Activate · method · L65-L68 — public void Activate(CinemachineCamera roomCamera, int priority, Vector3 viewDirection)
- ActivateWithCut · method · L71-L75 — public void ActivateWithCut(CinemachineCamera roomCamera, int priority, Vector3 viewDirection)
- ActivateInternal · method · L77-L105 — private void ActivateInternal(CinemachineCamera roomCamera, int priority, Vector3 viewDirection, bool aim)
- OverrideBlend · method · L107-L118 — private CinemachineBlendDefinition OverrideBlend(
