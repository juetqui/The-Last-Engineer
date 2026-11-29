# TheLastEngineer/Assets/Inspection System/Inspection/Inspectionable.cs

- Inspectionable · class · L4-L62 — public class Inspectionable : MonoBehaviour, IInteractable, IActivationSource
- Priority · variable · L7-L7 — public InteractablePriority Priority => InteractablePriority.Low;
- Transform · variable · L8-L8 — public Transform Transform => transform;
- RequiresHoldInteraction · variable · L9-L9 — public bool RequiresHoldInteraction => false;
- CorruptionGenerator · variable · L20-L20 — public CorruptionGenerator CorruptionGenerator { get; private set; }
- Type · variable · L26-L26 — public InspectionType Type { get { return _type; } }
- IsActive · variable · L27-L27 — public bool IsActive => _isCleaned;
- Start · method · L29-L32 — private void Start()
- CanInteract · method · L34-L37 — public bool CanInteract(PlayerNodeHandler playerNodeHandler)
- Interact · method · L39-L42 — public void Interact(PlayerNodeHandler playerNodeHandler, out bool succededInteraction)
- StopInteraction · method · L44-L47 — public void StopInteraction()
- CorruptionCleaned · method · L49-L61 — public void CorruptionCleaned(CorruptionGenerator generator)
- InspectionType · enum · L64-L69 — public enum InspectionType
