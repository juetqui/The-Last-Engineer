# TheLastEngineer/Assets/Scripts/Player/StateMachine/PlayerStateMachine.cs

- PlayerStateMachine · class · L1-L82 — public class PlayerStateMachine
- CurrentState · variable · L14-L14 — public IPlayerState CurrentState => _currentState;
- LastState · variable · L15-L15 — public IPlayerState LastState => _lastState;
- CinematicState · variable · L16-L16 — public PlayerCinematicState CinematicState => _cinematicState;
- PlayerStateMachine · method · L18-L33 — public PlayerStateMachine(PlayerController controller, PlayerNodeHandler nodeHandler)
- Tick · method · L35-L38 — public void Tick()
- TransitionToState · method · L40-L48 — public void TransitionToState(IPlayerState newState)
- TransitionToEmptyState · method · L50-L53 — public void TransitionToEmptyState()
- TransitionToGrabState · method · L55-L59 — public void TransitionToGrabState(NodeController node)
- TransitionToDissolving · method · L61-L64 — public void TransitionToDissolving()
- TransitionToTeleport · method · L65-L68 — public void TransitionToTeleport()
- TransitionToCinematicState · method · L70-L73 — public void TransitionToCinematicState()
- TransitionFromCinematicState · method · L75-L81 — public void TransitionFromCinematicState()
