# TheLastEngineer/Assets/Scripts/UI/UpdatePosToTarget.cs

- UpdatePosToTarget · class · L9-L190 — public class UpdatePosToTarget : MonoBehaviour
- Rect · variable · L34-L34 — protected RectTransform Rect { get; private set; }
- CurrentTarget · variable · L35-L35 — protected IInteractable CurrentTarget { get; private set; }
- Source · variable · L42-L42 — protected virtual UITargetSource Source => _source;
- Awake · method · L44-L67 — protected virtual void Awake()
- Start · method · L69-L73 — protected virtual void Start()
- OnDestroy · method · L75-L80 — protected virtual void OnDestroy()
- ResolveRectToMove · method · L86-L87 — protected virtual RectTransform ResolveRectToMove()
- Subscribe · method · L89-L104 — private void Subscribe(bool value)
- SetSwapTarget · method · L107-L107 — private void SetSwapTarget(IGlitchSwapTarget target) => SetTarget(target as Object != null ? target : null);
- SetTarget · method · L111-L123 — private void SetTarget(IInteractable interactable)
- Update · method · L125-L142 — protected virtual void Update()
- OnTargetChanged · method · L145-L145 — protected virtual void OnTargetChanged(IInteractable target) => SetVisual(target != null);
- OnPositionUpdated · method · L147-L147 — protected virtual void OnPositionUpdated(Vector3 screenPosition) { }
- OnTargetUnavailable · method · L149-L149 — protected virtual void OnTargetUnavailable() => SetVisual(false);
- OnVisualHidden · method · L155-L155 — protected virtual void OnVisualHidden() { }
- SetVisual · method · L160-L166 — protected void SetVisual(bool value)
- SetScale · method · L172-L189 — protected void SetScale(bool value)
