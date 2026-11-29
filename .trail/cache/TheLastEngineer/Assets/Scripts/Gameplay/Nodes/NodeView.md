# TheLastEngineer/Assets/Scripts/Gameplay/Nodes/NodeView.cs

- NodeView · class · L3-L140 — public class NodeView
- IsReseting · variable · L17-L17 — public bool IsReseting { get { return _isReseting; } }
- NodeView · method · L19-L27 — public NodeView(Renderer renderer, Collider collider, Outline outline, Color outlineColor, Animator animator, ParticleSystem[] particles)
- OnStart · method · L29-L33 — public void OnStart()
- UpdateNodeType · method · L35-L42 — public void UpdateNodeType(GlitchState nodeType, Color currentOutline)
- EnableOutline · method · L44-L49 — public void EnableOutline(bool onOff)
- EnableColl · method · L51-L56 — public void EnableColl(bool onOff)
- SetIdleAnim · method · L59-L66 — public void SetIdleAnim()
- SetCollectedAnim · method · L68-L72 — public void SetCollectedAnim()
- SetRangeAnim · method · L75-L82 — public void SetRangeAnim()
- StartDisintegrate · method · L86-L95 — public void StartDisintegrate(Shader shader, Vector2 minMax, float alpha = 1f)
- SetDisintegrateAlpha · method · L97-L100 — public void SetDisintegrateAlpha(float alpha)
- StopDisintegrate · method · L102-L107 — public void StopDisintegrate(Shader originalShader)
- RefreshFX · method · L111-L120 — private void RefreshFX()
- PlayAllFX · method · L122-L129 — private void PlayAllFX()
- StopAllFX · method · L131-L138 — private void StopAllFX()
