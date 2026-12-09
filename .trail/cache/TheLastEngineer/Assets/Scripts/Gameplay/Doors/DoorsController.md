# TheLastEngineer/Assets/Scripts/Gameplay/Doors/DoorsController.cs

- DoorController · class · L5-L104 — public class DoorController : MonoBehaviour
- ActivationSources · variable · L17-L17 — public IReadOnlyList<IActivationSource> ActivationSources => _sources;
- Awake · method · L19-L26 — private void Awake()
- Start · method · L28-L32 — private void Start()
- OnDestroy · method · L34-L37 — private void OnDestroy()
- CacheSources · method · L40-L49 — private void CacheSources()
- Subscribe · method · L51-L60 — private void Subscribe(bool subscribe)
- OnSourceActivationChanged · method · L64-L64 — private void OnSourceActivationChanged(bool active) => EvaluateAndApply();
- EvaluateAndApply · method · L66-L74 — private void EvaluateAndApply()
- OnValidate · method · L77-L102 — private void OnValidate()
