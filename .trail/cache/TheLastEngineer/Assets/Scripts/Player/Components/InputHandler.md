# TheLastEngineer/Assets/Scripts/Player/Components/InputHandler.cs

- InputHandler · class · L5-L85 — public class InputHandler : MonoBehaviour
- Start · method · L25-L29 — private void Start()
- EnableInputs · method · L31-L44 — public void EnableInputs()
- DisableInputs · method · L46-L63 — public void DisableInputs()
- OnDisable · method · L65-L68 — private void OnDisable()
- Update · method · L70-L76 — private void Update()
- DashPerformed · method · L78-L78 — private void DashPerformed(InputAction.CallbackContext _) => OnDash?.Invoke();
- InteractStarted · method · L79-L79 — private void InteractStarted(InputAction.CallbackContext _) => OnInteractStart?.Invoke();
- InteractCanceled · method · L80-L80 — private void InteractCanceled(InputAction.CallbackContext _) => OnInteractCancel?.Invoke();
- SetStarted · method · L81-L81 — private void SetStarted(InputAction.CallbackContext _) => OnSetStart?.Invoke();
- TakeStarted · method · L82-L82 — private void TakeStarted(InputAction.CallbackContext _) => OnTakeStart?.Invoke();
- CancelPerformed · method · L83-L83 — private void CancelPerformed(InputAction.CallbackContext _) => OnCancelSelect?.Invoke();
- DebugPerformed · method · L84-L84 — private void DebugPerformed(InputAction.CallbackContext _) => OnDebug?.Invoke();
