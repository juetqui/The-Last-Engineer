# TheLastEngineer/Assets/Scripts/Player/InputManager.cs

- InputManager · class · L6-L183 — public class InputManager : MonoBehaviour
- DeviceDetector · variable · L11-L11 — public InputDeviceDetector DeviceDetector => _deviceDetector;
- Awake · method · L45-L58 — private void Awake()
- OnDestroy · method · L60-L64 — private void OnDestroy()
- OnEnable · method · L66-L89 — public void OnEnable()
- OnDisable · method · L91-L95 — public void OnDisable()
- Start · method · L97-L100 — private void Start()
- UpdateToLastActionMap · method · L102-L105 — public void UpdateToLastActionMap()
- UpdateActionMap · method · L107-L132 — public void UpdateActionMap(ActionMaps newActionMap)
- SetControlScheme · method · L134-L137 — public void SetControlScheme(string scheme)
- IsUsingGamepad · method · L139-L147 — private bool IsUsingGamepad()
- RumblePulse · method · L149-L155 — public void RumblePulse(float lowFrequency, float highFrequency, float duration)
- RumblePulse · method · L157-L162 — public void RumblePulse(float lowFrequency, float highFrequency)
- StopRumble · method · L164-L169 — public void StopRumble()
- StopRumble · method · L171-L182 — private IEnumerator StopRumble(float duration)
- ActionMaps · enum · L185-L190 — public enum ActionMaps
