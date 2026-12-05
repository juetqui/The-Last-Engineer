# TheLastEngineer/Assets/Inspection System/Inspection/Inspectionable.cs

- Inspectionable · class · L4-L70 — public class Inspectionable : MonoBehaviour, IInteractable, IActivationSource
- Priority · variable · L7-L7 — public InteractablePriority Priority => InteractablePriority.Low;
- Transform · variable · L8-L8 — public Transform Transform => transform;
- RequiresHoldInteraction · variable · L9-L9 — public bool RequiresHoldInteraction => false;
- CorruptionGenerator · variable · L20-L20 — public CorruptionGenerator CorruptionGenerator { get; private set; }
- Type · variable · L30-L30 — public InspectionType Type { get { return _type; } }
- IsActive · variable · L31-L31 — public bool IsActive => _isCleaned;
- Start · method · L33-L36 — private void Start()
- CanInteract · method · L38-L41 — public bool CanInteract(PlayerNodeHandler playerNodeHandler)
- Interact · method · L43-L46 — public void Interact(PlayerNodeHandler playerNodeHandler, out bool succededInteraction)
- NotifyInspectionStarted · method · L48-L48 — public void NotifyInspectionStarted() => OnInspectionStarted?.Invoke();
- NotifyInspectionEnded · method · L50-L50 — public void NotifyInspectionEnded() => OnInspectionEnded?.Invoke();
- StopInteraction · method · L52-L55 — public void StopInteraction()
- CorruptionCleaned · method · L57-L69 — public void CorruptionCleaned(CorruptionGenerator generator)
- InspectionType · enum · L72-L77 — public enum InspectionType
