# TheLastEngineer/Assets/Scripts/Core/Utilities/InputDeviceDetector.cs

- InputDeviceDetector · class · L5-L236 — [CreateAssetMenu(fileName = "InputDeviceDetector", menuName = "Systems/Input Device Detector")]
- DeviceType · enum · L8-L16 — public enum DeviceType
- CurrentDevice · variable · L21-L21 — public DeviceType CurrentDevice => _currentDevice;
- Initialize · method · L27-L73 — public void Initialize()
- Dispose · method · L75-L93 — public void Dispose()
- OnKeyboardMouseInput · method · L95-L111 — private void OnKeyboardMouseInput(InputAction.CallbackContext context)
- OnGamepadInput · method · L113-L151 — private void OnGamepadInput(InputAction.CallbackContext context)
- OnDeviceChange · method · L153-L161 — private void OnDeviceChange(InputDevice device, InputDeviceChange change)
- DetectCurrentDevice · method · L163-L196 — private void DetectCurrentDevice()
- IsSwitchController · method · L198-L205 — private bool IsSwitchController(InputDevice device)
- ForceRefresh · method · L207-L207 — public void ForceRefresh() => DetectCurrentDevice();
- SetDevice · method · L209-L216 — private void SetDevice(DeviceType newDevice)
- GetColor · method · L218-L229 — private string GetColor()
- OnDisable · method · L232-L235 — private void OnDisable()
