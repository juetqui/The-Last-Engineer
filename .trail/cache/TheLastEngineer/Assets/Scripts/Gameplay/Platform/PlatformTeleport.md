# TheLastEngineer/Assets/Scripts/Gameplay/Platform/PlatformTeleport.cs

- PlatformTeleport · class · L4-L84 — public class PlatformTeleport : MonoBehaviour, IInteractable, IProximityListener
- Priority · variable · L6-L6 — public InteractablePriority Priority => InteractablePriority.MaxPriority;
- Transform · variable · L7-L7 — public Transform Transform => transform;
- RequiresHoldInteraction · variable · L8-L8 — public bool RequiresHoldInteraction => false;
- Range · variable · L9-L9 — public InteractionRange Range => InteractionRange.Teleport;
- TargetPlatform · variable · L19-L19 — public PlatformTeleport TargetPlatform { get { return _targetPlatform; } }
- TargetPos · variable · L20-L20 — public Vector3 TargetPos {  get; private set; }
- Start · method · L24-L33 — private void Start()
- PlayerOn · method · L35-L46 — private void PlayerOn(bool playerStepped)
- CanInteract · method · L48-L48 — public bool CanInteract(PlayerNodeHandler playerNodeHandler) => playerNodeHandler.CurrentLevel == GlitchState.Glitched && playerNodeHandler != null;
- Interact · method · L50-L60 — public void Interact(PlayerNodeHandler playerNodeHandler, out bool succededInteraction)
- OnPlayerProximity · method · L62-L83 — public void OnPlayerProximity(bool inRange, PlayerController player)
