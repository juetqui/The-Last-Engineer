# TheLastEngineer/Assets/Scripts/Player/Components/PlayerNodeHandler.cs

- PlayerNodeHandler · class · L5-L113 — public class PlayerNodeHandler : MonoBehaviour
- CurrentNode · variable · L18-L18 — public NodeController CurrentNode => _node;
- CurrentLevel · variable · L20-L20 — public GlitchState CurrentLevel => _node != null ? _node.Level : GlitchState.Clean;
- CurrentGlitch · variable · L21-L21 — public GlitchComponent CurrentGlitch => _node != null ? _node.Glitch : null;
- HasNode · variable · L22-L22 — public bool HasNode => _node != null;
- IsCorrupted · variable · L23-L23 — public bool IsCorrupted { get; private set; }
- AttachTransform · variable · L24-L24 — public Transform AttachTransform { get; private set; }
- AttachPos · variable · L25-L25 — public Vector3 AttachPos { get; private set; }
- Awake · method · L33-L39 — private void Awake()
- Pick · method · L41-L54 — public void Pick(NodeController node)
- Release · method · L56-L66 — public void Release(bool isDropping = false)
- ResetNode · method · L68-L73 — private void ResetNode()
- OnNodeTypeUpdated · method · L75-L90 — private void OnNodeTypeUpdated(GlitchState type)
- BeginCorruption · method · L92-L96 — public void BeginCorruption(Transform playerTransform, Action<Vector3> setPlayerPos)
- StartCorruption · method · L98-L112 — private IEnumerator StartCorruption(Transform tr, Action<Vector3> setPlayerPos)
