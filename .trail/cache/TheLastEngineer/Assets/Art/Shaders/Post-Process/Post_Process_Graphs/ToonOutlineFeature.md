# TheLastEngineer/Assets/Art/Shaders/Post-Process/Post_Process_Graphs/ToonOutlineFeature.cs

- ToonOutlineFeature · class · L19-L178 — public class ToonOutlineFeature : ScriptableRendererFeature
- Settings · class · L21-L29 — [System.Serializable]
- Create · method · L35-L38 — public override void Create()
- AddRenderPasses · method · L40-L47 — public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
- Dispose · method · L49-L53 — protected override void Dispose(bool disposing)
- ToonOutlinePass · class · L55-L177 — private class ToonOutlinePass : ScriptableRenderPass
- PassData · class · L71-L75 — private class PassData
- ToonOutlinePass · method · L77-L80 — public ToonOutlinePass()
- Setup · method · L82-L86 — public void Setup(Settings settings)
- Dispose · method · L88-L92 — public void Dispose()
- RecordRenderGraph · method · L94-L146 — public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
- DrawFullScreen · method · L148-L157 — private static void DrawFullScreen(RasterCommandBuffer cmd, PassData data)
- AllocateMask · method · L159-L176 — private void AllocateMask(UniversalCameraData cameraData)
