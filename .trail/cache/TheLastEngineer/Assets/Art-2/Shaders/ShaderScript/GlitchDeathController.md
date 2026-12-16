# TheLastEngineer/Assets/Art-2/Shaders/ShaderScript/GlitchDeathController.cs

- GlitchDeathController · class · L4-L122 — public class GlitchDeathController : MonoBehaviour
- Phase · enum · L14-L14 — private enum Phase { Idle, In, Covered, Out }
- IsPlaying · variable · L30-L30 — public bool IsPlaying => _phase != Phase.Idle;
- IsFullyCovered · variable · L33-L33 — public bool IsFullyCovered => _phase == Phase.Covered && Time.frameCount > _coveredFrame;
- Awake · method · L35-L47 — void Awake()
- OnValidate · method · L49-L52 — private void OnValidate()
- OnDisable · method · L55-L59 — private void OnDisable()
- Update · method · L61-L87 — void Update()
- TriggerGlitch · method · L90-L96 — public void TriggerGlitch()
- ReleaseHold · method · L99-L102 — public void ReleaseHold()
- Enter · method · L104-L108 — private void Enter(Phase phase)
- Progress · method · L110-L114 — private float Progress(float ratio)
- ApplyCoverage · method · L116-L121 — private void ApplyCoverage(float coverage)
