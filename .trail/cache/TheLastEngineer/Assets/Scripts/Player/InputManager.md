# TheLastEngineer/Assets/Scripts/Player/InputManager.cs

- InputManager · class · L6-L196 — public class InputManager : MonoBehaviour
- DeviceDetector · variable · L11-L11 — public InputDeviceDetector DeviceDetector => _deviceDetector;
- Awake · method · L50-L63 — private void Awake()
- OnDestroy · method · L65-L74 — private void OnDestroy()
- OnEnable · method · L76-L102 — public void OnEnable()
- OnDisable · method · L104-L108 — public void OnDisable()
- Start · method · L110-L113 — private void Start()
- UpdateToLastActionMap · method · L115-L118 — public void UpdateToLastActionMap()
- UpdateActionMap · method · L120-L145 — public void UpdateActionMap(ActionMaps newActionMap)
- SetControlScheme · method · L147-L150 — public void SetControlScheme(string scheme)
- IsUsingGamepad · method · L152-L160 — private bool IsUsingGamepad()
- RumblePulse · method · L162-L168 — public void RumblePulse(float lowFrequency, float highFrequency, float duration)
- RumblePulse · method · L170-L175 — public void RumblePulse(float lowFrequency, float highFrequency)
- StopRumble · method · L177-L182 — public void StopRumble()
- StopRumble · method · L184-L195 — private IEnumerator StopRumble(float duration)
- ActionMaps · enum · L198-L203 — public enum ActionMaps
