# TheLastEngineer/Assets/Art/Shaders/Post-Process/Post_Process_Graphs/ToonDepthNormalsFeature.cs

- ToonDepthNormalsFeature · class · L19-L200 — public class ToonDepthNormalsFeature : ScriptableRendererFeature
- Settings · class · L21-L35 — [System.Serializable]
- Create · method · L41-L44 — public override void Create()
- AddRenderPasses · method · L46-L50 — public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
- Dispose · method · L52-L56 — protected override void Dispose(bool disposing)
- ToonDepthNormalsPass · class · L58-L199 — private class ToonDepthNormalsPass : ScriptableRenderPass
- PassData · class · L81-L86 — private class PassData
- ToonDepthNormalsPass · method · L88-L91 — public ToonDepthNormalsPass()
- Setup · method · L93-L98 — public void Setup(Settings settings)
- Dispose · method · L100-L106 — public void Dispose()
- RecordRenderGraph · method · L108-L161 — public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
- AllocateTargets · method · L163-L184 — private void AllocateTargets(UniversalCameraData cameraData)
- CreateRendererList · method · L186-L198 — private static RendererListHandle CreateRendererList(RenderGraph renderGraph,
