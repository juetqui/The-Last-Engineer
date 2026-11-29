# TheLastEngineer/Assets/Scripts/Core/Utilities/VolumetricLightHole.cs

- VolumetricLightHole · class · L11-L130 — [RequireComponent(typeof(Renderer))]
- Awake · method · L46-L59 — private void Awake()
- OnTriggerEnter · method · L61-L68 — private void OnTriggerEnter(Collider other)
- OnTriggerExit · method · L70-L74 — private void OnTriggerExit(Collider other)
- OnDisable · method · L76-L76 — private void OnDisable() => Release();
- Update · method · L78-L98 — private void Update()
- Release · method · L101-L115 — private void Release()
- IsStillInside · method · L117-L127 — private bool IsStillInside()
- IsPlayer · method · L129-L129 — private static bool IsPlayer(Collider other) => other.GetComponentInParent<PlayerController>() != null;
