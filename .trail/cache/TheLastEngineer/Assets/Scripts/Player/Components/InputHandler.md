# TheLastEngineer/Assets/Scripts/Player/Components/InputHandler.cs

- InputHandler · class · L6-L114 — public class InputHandler : MonoBehaviour
- IsGameplayBlocked · variable · L32-L32 — public bool IsGameplayBlocked => _gameplayBlockers.Count > 0;
- AddGameplayBlocker · method · L38-L46 — public void AddGameplayBlocker(object owner)
- RemoveGameplayBlocker · method · L48-L52 — public void RemoveGameplayBlocker(object owner)
- Start · method · L54-L58 — private void Start()
- EnableInputs · method · L60-L73 — public void EnableInputs()
- DisableInputs · method · L75-L92 — public void DisableInputs()
- OnDisable · method · L94-L97 — private void OnDisable()
- Update · method · L99-L105 — private void Update()
- DashPerformed · method · L107-L107 — private void DashPerformed(InputAction.CallbackContext _) { if (!IsGameplayBlocked) OnDash?.Invoke(); }
- InteractStarted · method · L108-L108 — private void InteractStarted(InputAction.CallbackContext _) { if (!IsGameplayBlocked) OnInteractStart?.Invoke(); }
- InteractCanceled · method · L109-L109 — private void InteractCanceled(InputAction.CallbackContext _) { if (!IsGameplayBlocked) OnInteractCancel?.Invoke(); }
- SetStarted · method · L110-L110 — private void SetStarted(InputAction.CallbackContext _) { if (!IsGameplayBlocked) OnSetStart?.Invoke(); }
- TakeStarted · method · L111-L111 — private void TakeStarted(InputAction.CallbackContext _) { if (!IsGameplayBlocked) OnTakeStart?.Invoke(); }
- CancelPerformed · method · L112-L112 — private void CancelPerformed(InputAction.CallbackContext _) { if (!IsGameplayBlocked) OnCancelSelect?.Invoke(); }
- DebugPerformed · method · L113-L113 — private void DebugPerformed(InputAction.CallbackContext _) { if (!IsGameplayBlocked) OnDebug?.Invoke(); }
