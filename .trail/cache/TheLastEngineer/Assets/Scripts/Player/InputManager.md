# TheLastEngineer/Assets/Scripts/Player/InputManager.cs

- InputManager · class · L6-L190 — public class InputManager : MonoBehaviour
- DeviceDetector · variable · L11-L11 — public InputDeviceDetector DeviceDetector => _deviceDetector;
- Awake · method · L46-L59 — private void Awake()
- OnDestroy · method · L61-L70 — private void OnDestroy()
- OnEnable · method · L72-L96 — public void OnEnable()
- OnDisable · method · L98-L102 — public void OnDisable()
- Start · method · L104-L107 — private void Start()
- UpdateToLastActionMap · method · L109-L112 — public void UpdateToLastActionMap()
- UpdateActionMap · method · L114-L139 — public void UpdateActionMap(ActionMaps newActionMap)
- SetControlScheme · method · L141-L144 — public void SetControlScheme(string scheme)
- IsUsingGamepad · method · L146-L154 — private bool IsUsingGamepad()
- RumblePulse · method · L156-L162 — public void RumblePulse(float lowFrequency, float highFrequency, float duration)
- RumblePulse · method · L164-L169 — public void RumblePulse(float lowFrequency, float highFrequency)
- StopRumble · method · L171-L176 — public void StopRumble()
- StopRumble · method · L178-L189 — private IEnumerator StopRumble(float duration)
- ActionMaps · enum · L192-L197 — public enum ActionMaps
