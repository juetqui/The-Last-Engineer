# TheLastEngineer/Assets/Scripts/Player/Components/PlayerNodeHandler.cs

- PlayerNodeHandler · class · L5-L114 — public class PlayerNodeHandler : MonoBehaviour
- CurrentNode · variable · L18-L18 — public NodeController CurrentNode => _node;
- CurrentLevel · variable · L20-L20 — public GlitchState CurrentLevel => _node != null ? _node.Level : GlitchState.Clean;
- CurrentGlitch · variable · L21-L21 — public GlitchComponent CurrentGlitch => _node != null ? _node.Glitch : null;
- HasNode · variable · L22-L22 — public bool HasNode => _node != null;
- IsCorrupted · variable · L23-L23 — public bool IsCorrupted { get; private set; }
- AttachTransform · variable · L24-L24 — public Transform AttachTransform { get; private set; }
- AttachPos · variable · L25-L25 — public Vector3 AttachPos { get; private set; }
- DropPosition · variable · L26-L26 — public Vector3 DropPosition => _dropPos.position;
- Awake · method · L34-L40 — private void Awake()
- Pick · method · L42-L55 — public void Pick(NodeController node)
- Release · method · L57-L67 — public void Release(bool isDropping = false)
- ResetNode · method · L69-L74 — private void ResetNode()
- OnNodeTypeUpdated · method · L76-L91 — private void OnNodeTypeUpdated(GlitchState type)
- BeginCorruption · method · L93-L97 — public void BeginCorruption(Transform playerTransform, Action<Vector3> setPlayerPos)
- StartCorruption · method · L99-L113 — private IEnumerator StartCorruption(Transform tr, Action<Vector3> setPlayerPos)
