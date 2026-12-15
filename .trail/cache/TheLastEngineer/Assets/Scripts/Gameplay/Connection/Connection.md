# TheLastEngineer/Assets/Scripts/Gameplay/Connection/Connection.cs

- Connection · class · L4-L149 — public class Connection : MonoBehaviour, IInteractable, IConnectable, IProximityListener, IActivationSource, IGlitchRequirement
- Priority · variable · L7-L7 — public InteractablePriority Priority => InteractablePriority.Medium;
- Transform · variable · L8-L8 — public Transform Transform => transform;
- RequiresHoldInteraction · variable · L9-L9 — public bool RequiresHoldInteraction => false;
- RequiredLevel · variable · L37-L37 — public GlitchState RequiredLevel {  get { return _requiredLevel; } }
- RequiredState · variable · L38-L38 — public GlitchState RequiredState => _requiredLevel;
- StartsConnected · variable · L39-L39 — public bool StartsConnected { get; private set; }
- IsConnected · variable · L40-L40 — public bool IsConnected => _recievedNode != null;
- IsCorrectlyConnected · variable · L41-L41 — public bool IsCorrectlyConnected => _isCorrectlyConnected;
- IsIncorrectlyConnected · variable · L42-L42 — public bool IsIncorrectlyConnected => IsConnected && !_isCorrectlyConnected;
- IsActive · variable · L43-L43 — public bool IsActive => _isCorrectlyConnected;
- Start · method · L54-L67 — private void Start()
- CanInteract · method · L69-L69 — public bool CanInteract(PlayerNodeHandler playerNodeHandler) => playerNodeHandler.HasNode && _recievedNode == null;
- Interact · method · L71-L87 — public void Interact(PlayerNodeHandler playerNodeHandler, out bool succededInteraction)
- SetNode · method · L89-L108 — private void SetNode(NodeController node)
- UnsetNode · method · L110-L135 — public void UnsetNode(NodeController node)
- OnPlayerProximity · method · L137-L148 — public void OnPlayerProximity(bool inRange, PlayerController player)
