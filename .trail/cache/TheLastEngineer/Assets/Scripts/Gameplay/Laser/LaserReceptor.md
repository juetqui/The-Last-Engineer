# TheLastEngineer/Assets/Scripts/Gameplay/Laser/LaserReceptor.cs

- LaserReceptor · class · L12-L224 — public class LaserReceptor : MonoBehaviour, ILaserReceptor, IActivationSource, IGlitchRequirement
- IsActive · variable · L47-L47 — public bool IsActive => _isCompleted;
- RequiredState · variable · L49-L49 — public GlitchState RequiredState => _requiredState;
- Awake · method · L52-L71 — private void Awake()
- OnDestroy · method · L73-L79 — private void OnDestroy()
- LaserReceived · method · L81-L94 — public void LaserReceived(GlitchState emitterState)
- LaserNotReceived · method · L96-L109 — public void LaserNotReceived(GlitchState emitterState)
- SetUnCompleted · method · L111-L111 — public void SetUnCompleted() => SetCompleted(false);
- TurnOffObject · method · L113-L116 — public void TurnOffObject()
- OnInvalidLaser · method · L120-L123 — private void OnInvalidLaser(GlitchState emitterState)
- StartCharging · method · L125-L133 — private void StartCharging()
- StopCharging · method · L135-L147 — private void StopCharging()
- RunChargeRoutine · method · L151-L156 — private void RunChargeRoutine(IEnumerator routine)
- LoadRoutine · method · L158-L185 — private IEnumerator LoadRoutine()
- UnloadRoutine · method · L187-L201 — private IEnumerator UnloadRoutine()
- StopHitFeedback · method · L203-L209 — private void StopHitFeedback()
- TweenGlow · method · L211-L215 — private void TweenGlow(float target)
- SetCompleted · method · L217-L223 — private void SetCompleted(bool completed)
