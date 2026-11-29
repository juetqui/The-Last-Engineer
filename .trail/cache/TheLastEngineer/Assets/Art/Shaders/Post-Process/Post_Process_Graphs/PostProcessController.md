# TheLastEngineer/Assets/Art/Shaders/Post-Process/Post_Process_Graphs/PostProcessController.cs

- PostProcessController · class · L8-L172 — public class PostProcessController : MonoBehaviour
- Start · method · L40-L57 — void Start()
- OnDestroy · method · L59-L59 — private void OnDestroy() => ResetVariables();
- OnDisable · method · L61-L61 — private void OnDisable() => ResetVariables();
- ResetVariables · method · L63-L86 — private void ResetVariables()
- ActivatePassive · method · L88-L100 — private void ActivatePassive(bool hasNode, GlitchState type)
- ActivateCorruption · method · L102-L111 — private void ActivateCorruption(bool hasEffect)
- ActivateShockWave · method · L113-L119 — private void ActivateShockWave()
- DeactivateShockWave · method · L121-L127 — private void DeactivateShockWave()
- ActivatePP · method · L129-L133 — private void ActivatePP(Material mat)
- DeactivatePP · method · L135-L139 — private void DeactivatePP(Material mat)
- RefNegVignette · method · L141-L156 — private void RefNegVignette()
- TweenFloat · method · L158-L163 — private Tween TweenFloat(Material mat, string prop, float from, float to, float dur)
- TweenColor · method · L165-L171 — private Tween TweenColor(Material mat, string prop, Color from, Color to, float dur)
