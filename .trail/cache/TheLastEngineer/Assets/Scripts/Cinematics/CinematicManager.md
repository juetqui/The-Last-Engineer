# TheLastEngineer/Assets/Scripts/Cinematics/CinematicManager.cs

- CinematicSequence · class · L6-L27 — [System.Serializable]
- CinematicManager · class · L29-L227 — public class CinematicManager : MonoBehaviour
- Instance · variable · L31-L31 — public static CinematicManager Instance { get; private set; }
- Awake · method · L46-L50 — private void Awake()
- StartCinematic · method · L52-L75 — public void StartCinematic()
- StartCinematic · method · L77-L81 — public void StartCinematic(CinematicSequence sequence)
- ExecuteCinematicSequence · method · L83-L116 — private IEnumerator ExecuteCinematicSequence()
- OnTriggerReached · method · L118-L129 — public void OnTriggerReached(PlayerController player, bool ccWasEnabled)
- OnAnimationComplete · method · L134-L140 — public void OnAnimationComplete()
- ContinueAfterAnimation · method · L142-L165 — private IEnumerator ContinueAfterAnimation()
- RestorePlayerPhysics · method · L167-L176 — private void RestorePlayerPhysics()
- EndCinematic · method · L178-L191 — private void EndCinematic()
- SetCameraPriorities · method · L193-L210 — private void SetCameraPriorities(bool isCinematic)
- GetWaypointPositions · method · L212-L221 — private Vector3[] GetWaypointPositions(Transform[] waypoints)
- IsPlayingCinematic · method · L223-L226 — public bool IsPlayingCinematic()
