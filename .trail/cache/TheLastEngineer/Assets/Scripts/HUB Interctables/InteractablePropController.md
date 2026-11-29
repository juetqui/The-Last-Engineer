# TheLastEngineer/Assets/Scripts/HUB Interctables/InteractablePropController.cs

- InteractablePropController · class · L5-L67 — public class InteractablePropController : MonoBehaviour, IInteractable
- Priority · variable · L8-L8 — public InteractablePriority Priority => InteractablePriority.Low;
- Transform · variable · L9-L9 — public Transform Transform => transform;
- RequiresHoldInteraction · variable · L10-L10 — public bool RequiresHoldInteraction => false;
- OnValidate · method · L28-L39 — private void OnValidate()
- Awake · method · L41-L46 — private void Awake()
- CanInteract · method · L48-L51 — public bool CanInteract(PlayerNodeHandler playerNodeHandler)
- Interact · method · L53-L66 — public void Interact(PlayerNodeHandler playerNodeHandler, out bool interactionSucceeded)
