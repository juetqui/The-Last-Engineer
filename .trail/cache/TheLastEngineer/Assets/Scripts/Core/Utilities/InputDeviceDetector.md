# TheLastEngineer/Assets/Scripts/Core/Utilities/InputDeviceDetector.cs

- InputDeviceDetector · class · L5-L247 — [CreateAssetMenu(fileName = "InputDeviceDetector", menuName = "Systems/Input Device Detector")]
- DeviceType · enum · L8-L16 — public enum DeviceType
- CurrentDevice · variable · L21-L21 — public DeviceType CurrentDevice => _currentDevice;
- IsGamepadInUse · variable · L24-L24 — public bool IsGamepadInUse { get; private set; }
- Initialize · method · L30-L80 — public void Initialize()
- Dispose · method · L82-L101 — public void Dispose()
- OnKeyboardMouseInput · method · L103-L120 — private void OnKeyboardMouseInput(InputAction.CallbackContext context)
- OnGamepadInput · method · L122-L162 — private void OnGamepadInput(InputAction.CallbackContext context)
- OnDeviceChange · method · L164-L172 — private void OnDeviceChange(InputDevice device, InputDeviceChange change)
- DetectCurrentDevice · method · L174-L207 — private void DetectCurrentDevice()
- IsSwitchController · method · L209-L216 — private bool IsSwitchController(InputDevice device)
- ForceRefresh · method · L218-L218 — public void ForceRefresh() => DetectCurrentDevice();
- SetDevice · method · L220-L227 — private void SetDevice(DeviceType newDevice)
- GetColor · method · L229-L240 — private string GetColor()
- OnDisable · method · L243-L246 — private void OnDisable()
