# TheLastEngineer/Assets/Scripts/Gameplay/Laser/LaserReceptor.cs

- LaserReceptor · class · L12-L222 — public class LaserReceptor : MonoBehaviour, ILaserReceptor, IActivationSource
- IsActive · variable · L47-L47 — public bool IsActive => _isCompleted;
- Awake · method · L50-L69 — private void Awake()
- OnDestroy · method · L71-L77 — private void OnDestroy()
- LaserReceived · method · L79-L92 — public void LaserReceived(GlitchState emitterState)
- LaserNotReceived · method · L94-L107 — public void LaserNotReceived(GlitchState emitterState)
- SetUnCompleted · method · L109-L109 — public void SetUnCompleted() => SetCompleted(false);
- TurnOffObject · method · L111-L114 — public void TurnOffObject()
- OnInvalidLaser · method · L118-L121 — private void OnInvalidLaser(GlitchState emitterState)
- StartCharging · method · L123-L131 — private void StartCharging()
- StopCharging · method · L133-L145 — private void StopCharging()
- RunChargeRoutine · method · L149-L154 — private void RunChargeRoutine(IEnumerator routine)
- LoadRoutine · method · L156-L183 — private IEnumerator LoadRoutine()
- UnloadRoutine · method · L185-L199 — private IEnumerator UnloadRoutine()
- StopHitFeedback · method · L201-L207 — private void StopHitFeedback()
- TweenGlow · method · L209-L213 — private void TweenGlow(float target)
- SetCompleted · method · L215-L221 — private void SetCompleted(bool completed)
