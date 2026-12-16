# TheLastEngineer/Assets/Scripts/Gameplay/Connection/Connection.cs

- Connection · class · L4-L157 — public class Connection : MonoBehaviour, IInteractable, IConnectable, IProximityListener, IActivationSource, IGlitchRequirement
- Priority · variable · L7-L7 — public InteractablePriority Priority => InteractablePriority.Medium;
- Transform · variable · L8-L8 — public Transform Transform => transform;
- RequiresHoldInteraction · variable · L9-L9 — public bool RequiresHoldInteraction => false;
- RequiredLevel · variable · L42-L42 — public GlitchState RequiredLevel {  get { return _requiredLevel; } }
- RequiredState · variable · L43-L43 — public GlitchState RequiredState => _requiredLevel;
- StartsConnected · variable · L44-L44 — public bool StartsConnected { get; private set; }
- IsConnected · variable · L45-L45 — public bool IsConnected => _recievedNode != null;
- IsCorrectlyConnected · variable · L46-L46 — public bool IsCorrectlyConnected => _isCorrectlyConnected;
- IsIncorrectlyConnected · variable · L47-L47 — public bool IsIncorrectlyConnected => _isIncorrectlyConnected;
- IsActive · variable · L48-L48 — public bool IsActive => _isCorrectlyConnected;
- Start · method · L59-L72 — private void Start()
- CanInteract · method · L74-L74 — public bool CanInteract(PlayerNodeHandler playerNodeHandler) => playerNodeHandler.HasNode && _recievedNode == null;
- Interact · method · L76-L92 — public void Interact(PlayerNodeHandler playerNodeHandler, out bool succededInteraction)
- SetNode · method · L94-L115 — private void SetNode(NodeController node)
- UnsetNode · method · L117-L143 — public void UnsetNode(NodeController node)
- OnPlayerProximity · method · L145-L156 — public void OnPlayerProximity(bool inRange, PlayerController player)
