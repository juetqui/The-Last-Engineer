# TheLastEngineer/Assets/Scripts/UI/UpdateCrosshair.cs

- UpdateCrosshair · class · L4-L79 — public class UpdateCrosshair : UpdatePosToTarget
- Awake · method · L11-L18 — protected override void Awake()
- Source · variable · L22-L22 — protected override UITargetSource Source => UITargetSource.Glitcheable;
- ResolveRectToMove · method · L25-L25 — protected override RectTransform ResolveRectToMove() => _circleImage.rectTransform;
- OnTargetChanged · method · L27-L36 — protected override void OnTargetChanged(IInteractable target)
- OnPositionUpdated · method · L38-L44 — protected override void OnPositionUpdated(Vector3 screenPosition)
- OnTargetUnavailable · method · L46-L46 — protected override void OnTargetUnavailable() => ResetPos();
- OnVisualHidden · method · L50-L50 — protected override void OnVisualHidden() => _circleImage.rectTransform.position = Vector3.zero;
- ResetPos · method · L52-L58 — private void ResetPos()
- CompareGlitchWithPlayerNode · method · L60-L73 — private void CompareGlitchWithPlayerNode(IGlitchSwapTarget target)
- SetUpdateAnim · method · L75-L78 — public void SetUpdateAnim()
