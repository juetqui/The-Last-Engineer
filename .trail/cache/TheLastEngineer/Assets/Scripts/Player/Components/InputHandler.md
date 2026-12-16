# TheLastEngineer/Assets/Scripts/Player/Components/InputHandler.cs

- InputHandler · class · L6-L124 — public class InputHandler : MonoBehaviour
- IsGameplayBlocked · variable · L32-L32 — public bool IsGameplayBlocked => _gameplayBlockers.Count > 0;
- AddGameplayBlocker · method · L38-L46 — public void AddGameplayBlocker(object owner)
- RemoveGameplayBlocker · method · L48-L52 — public void RemoveGameplayBlocker(object owner)
- Start · method · L54-L59 — private void Start()
- OnDestroy · method · L61-L64 — private void OnDestroy()
- StopMovement · method · L68-L68 — private void StopMovement() => OnMove?.Invoke(Vector2.zero);
- EnableInputs · method · L70-L83 — public void EnableInputs()
- DisableInputs · method · L85-L102 — public void DisableInputs()
- OnDisable · method · L104-L107 — private void OnDisable()
- Update · method · L109-L115 — private void Update()
- DashPerformed · method · L117-L117 — private void DashPerformed(InputAction.CallbackContext _) { if (!IsGameplayBlocked) OnDash?.Invoke(); }
- InteractStarted · method · L118-L118 — private void InteractStarted(InputAction.CallbackContext _) { if (!IsGameplayBlocked) OnInteractStart?.Invoke(); }
- InteractCanceled · method · L119-L119 — private void InteractCanceled(InputAction.CallbackContext _) { if (!IsGameplayBlocked) OnInteractCancel?.Invoke(); }
- SetStarted · method · L120-L120 — private void SetStarted(InputAction.CallbackContext _) { if (!IsGameplayBlocked) OnSetStart?.Invoke(); }
- TakeStarted · method · L121-L121 — private void TakeStarted(InputAction.CallbackContext _) { if (!IsGameplayBlocked) OnTakeStart?.Invoke(); }
- CancelPerformed · method · L122-L122 — private void CancelPerformed(InputAction.CallbackContext _) { if (!IsGameplayBlocked) OnCancelSelect?.Invoke(); }
- DebugPerformed · method · L123-L123 — private void DebugPerformed(InputAction.CallbackContext _) { if (!IsGameplayBlocked) OnDebug?.Invoke(); }
