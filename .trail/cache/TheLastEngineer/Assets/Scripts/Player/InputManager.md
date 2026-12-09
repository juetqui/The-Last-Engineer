# TheLastEngineer/Assets/Scripts/Player/InputManager.cs

- InputManager · class · L6-L193 — public class InputManager : MonoBehaviour
- DeviceDetector · variable · L11-L11 — public InputDeviceDetector DeviceDetector => _deviceDetector;
- Awake · method · L48-L61 — private void Awake()
- OnDestroy · method · L63-L72 — private void OnDestroy()
- OnEnable · method · L74-L99 — public void OnEnable()
- OnDisable · method · L101-L105 — public void OnDisable()
- Start · method · L107-L110 — private void Start()
- UpdateToLastActionMap · method · L112-L115 — public void UpdateToLastActionMap()
- UpdateActionMap · method · L117-L142 — public void UpdateActionMap(ActionMaps newActionMap)
- SetControlScheme · method · L144-L147 — public void SetControlScheme(string scheme)
- IsUsingGamepad · method · L149-L157 — private bool IsUsingGamepad()
- RumblePulse · method · L159-L165 — public void RumblePulse(float lowFrequency, float highFrequency, float duration)
- RumblePulse · method · L167-L172 — public void RumblePulse(float lowFrequency, float highFrequency)
- StopRumble · method · L174-L179 — public void StopRumble()
- StopRumble · method · L181-L192 — private IEnumerator StopRumble(float duration)
- ActionMaps · enum · L195-L200 — public enum ActionMaps
