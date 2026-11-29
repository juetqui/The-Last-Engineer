# TheLastEngineer/Assets/Scripts/Gameplay/Platform/PlatformTeleport.cs

- PlatformTeleport · class · L4-L83 — public class PlatformTeleport : MonoBehaviour, IInteractable, IProximityListener
- Priority · variable · L6-L6 — public InteractablePriority Priority => InteractablePriority.MaxPriority;
- Transform · variable · L7-L7 — public Transform Transform => transform;
- RequiresHoldInteraction · variable · L8-L8 — public bool RequiresHoldInteraction => false;
- TargetPlatform · variable · L18-L18 — public PlatformTeleport TargetPlatform { get { return _targetPlatform; } }
- TargetPos · variable · L19-L19 — public Vector3 TargetPos {  get; private set; }
- Start · method · L23-L32 — private void Start()
- PlayerOn · method · L34-L45 — private void PlayerOn(bool playerStepped)
- CanInteract · method · L47-L47 — public bool CanInteract(PlayerNodeHandler playerNodeHandler) => playerNodeHandler.CurrentLevel == GlitchState.Glitched && playerNodeHandler != null;
- Interact · method · L49-L59 — public void Interact(PlayerNodeHandler playerNodeHandler, out bool succededInteraction)
- OnPlayerProximity · method · L61-L82 — public void OnPlayerProximity(bool inRange, PlayerController player)
