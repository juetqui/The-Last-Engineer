# TheLastEngineer/Assets/Scripts/Player/StateMachine/PlayerCinematicState.cs

- PlayerCinematicState · class · L4-L112 — public class PlayerCinematicState : IPlayerState
- PlayerCinematicState · method · L17-L20 — public PlayerCinematicState(PlayerStateMachine stateMachine)
- Enter · method · L22-L32 — public void Enter(PlayerController player, PlayerNodeHandler nodeHandler)
- StartWaypointNavigation · method · L34-L47 — public void StartWaypointNavigation(Vector3[] waypoints, Action onWaypointReached, Action onSequenceComplete)
- StopNavigation · method · L49-L53 — public void StopNavigation()
- Tick · method · L55-L89 — public void Tick()
- Exit · method · L91-L101 — public void Exit()
- HandleInteraction · method · L103-L106 — public void HandleInteraction(IInteractable interactable)
- Cancel · method · L108-L111 — public void Cancel()
