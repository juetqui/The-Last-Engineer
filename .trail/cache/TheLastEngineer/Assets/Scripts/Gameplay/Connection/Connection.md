# TheLastEngineer/Assets/Scripts/Gameplay/Connection/Connection.cs

- Connection · class · L4-L137 — public class Connection : MonoBehaviour, IInteractable, IConnectable, IProximityListener, IActivationSource
- Priority · variable · L7-L7 — public InteractablePriority Priority => InteractablePriority.Medium;
- Transform · variable · L8-L8 — public Transform Transform => transform;
- RequiresHoldInteraction · variable · L9-L9 — public bool RequiresHoldInteraction => false;
- RequiredLevel · variable · L37-L37 — public GlitchState RequiredLevel {  get { return _requiredLevel; } }
- StartsConnected · variable · L38-L38 — public bool StartsConnected { get; private set; }
- IsConnected · variable · L39-L39 — public bool IsConnected => _recievedNode != null;
- IsCorrectlyConnected · variable · L40-L40 — public bool IsCorrectlyConnected => _isCorrectlyConnected;
- IsActive · variable · L41-L41 — public bool IsActive => _isCorrectlyConnected;
- Start · method · L48-L61 — private void Start()
- CanInteract · method · L63-L63 — public bool CanInteract(PlayerNodeHandler playerNodeHandler) => playerNodeHandler.HasNode && _recievedNode == null;
- Interact · method · L65-L81 — public void Interact(PlayerNodeHandler playerNodeHandler, out bool succededInteraction)
- SetNode · method · L83-L101 — private void SetNode(NodeController node)
- UnsetNode · method · L103-L123 — public void UnsetNode(NodeController node)
- OnPlayerProximity · method · L125-L136 — public void OnPlayerProximity(bool inRange, PlayerController player)
