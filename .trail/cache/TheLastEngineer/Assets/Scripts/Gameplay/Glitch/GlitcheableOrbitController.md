# TheLastEngineer/Assets/Scripts/Gameplay/Glitch/GlitcheableOrbitController.cs

- GlitcheableOrbitController · class · L5-L199 — public class GlitcheableOrbitController : MonoBehaviour
- PSType · enum · L39-L43 — private enum PSType
- Awake · method · L45-L49 — private void Awake()
- Start · method · L51-L57 — private void Start()
- OnDestroy · method · L59-L78 — private void OnDestroy()
- ActiveType · method · L80-L80 — private PSType ActiveType() => _glitcheable.IsCorrupted ? PSType.Corrupted : PSType.Idle;
- IsMyTurn · method · L82-L82 — private bool IsMyTurn() => psType == ActiveType();
- SetUpPlayerInRange · method · L84-L100 — private void SetUpPlayerInRange(PlayerController player, bool entered)
- SetUpParticles · method · L102-L107 — private void SetUpParticles(Glitcheable glitcheable)
- ApplyRange · method · L109-L134 — private void ApplyRange()
- SetUpPSColor · method · L136-L142 — private void SetUpPSColor(IState state)
- OnLevelChanged · method · L145-L149 — private void OnLevelChanged(GlitchState level)
- RefreshVisibility · method · L151-L171 — private void RefreshVisibility()
- BouncePS · method · L173-L198 — private void BouncePS()
