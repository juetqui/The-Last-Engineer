# TheLastEngineer/Assets/Scripts/Player/Components/GlitchTransferHandler.cs

- GlitchTransferHandler · class · L9-L121 — [DisallowMultipleComponent]
- TransferDirection · enum · L12-L16 — private enum TransferDirection
- Awake · method · L30-L38 — private void Awake()
- Start · method · L40-L44 — private void Start()
- OnDestroy · method · L46-L46 — private void OnDestroy() => Hook(false);
- Hook · method · L48-L62 — private void Hook(bool enable)
- OnSetStart · method · L64-L64 — private void OnSetStart() => TrySwap(TransferDirection.Set);
- OnTakeStart · method · L65-L65 — private void OnTakeStart() => TrySwap(TransferDirection.Take);
- TrySwap · method · L67-L97 — private void TrySwap(TransferDirection direction)
- ExplainMissingTarget · method · L99-L105 — private static GlitchTransferResult ExplainMissingTarget(TransferDirection direction, GlitchComponent node)
- ReportFailure · method · L107-L115 — private void ReportFailure(GlitchTransferResult result, IGlitchSwapTarget target)
- Rumble · method · L117-L120 — private void Rumble(Vector2 intensity, float duration)
