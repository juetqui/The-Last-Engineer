# TheLastEngineer/Assets/Scripts/Gameplay/Platform/PlatformBridgeController.cs

- PlatformBridgeController · class · L8-L58 — public class PlatformBridgeController : MonoBehaviour
- Awake · method · L26-L30 — private void Awake()
- OnEnable · method · L33-L38 — private void OnEnable()
- OnDisable · method · L40-L43 — private void OnDisable()
- Update · method · L45-L51 — private void Update()
- OnNodeConnected · method · L53-L53 — private void OnNodeConnected(GlitchState _, bool __) => SyncTarget();
- SyncTarget · method · L55-L55 — private void SyncTarget() => _target = _connection.IsCorrectlyConnected ? Lowered : Raised;
- ApplyPose · method · L57-L57 — private void ApplyPose() => _animator.Play(LowerState, 0, _progress);
