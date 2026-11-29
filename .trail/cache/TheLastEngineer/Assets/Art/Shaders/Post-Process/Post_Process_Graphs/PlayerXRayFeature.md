# TheLastEngineer/Assets/Art/Shaders/Post-Process/Post_Process_Graphs/PlayerXRayFeature.cs

- PlayerXRayFeature · class · L23-L330 — public class PlayerXRayFeature : ScriptableRendererFeature
- Settings · class · L25-L45 — [System.Serializable]
- Create · method · L52-L56 — public override void Create()
- AddRenderPasses · method · L58-L68 — public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
- ShouldRender · method · L70-L76 — private static bool ShouldRender(UniversalCameraData cameraData, bool includeSceneView)
- XRayFrameData · class · L80-L88 — private class XRayFrameData : ContextItem
- Reset · method · L84-L87 — public override void Reset()
- OccluderDepthPass · class · L90-L180 — private class OccluderDepthPass : ScriptableRenderPass
- PassData · class · L109-L112 — private class PassData
- OccluderDepthPass · method · L114-L117 — public OccluderDepthPass()
- Setup · method · L119-L125 — public void Setup(Settings settings)
- RecordRenderGraph · method · L127-L179 — public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
- XRayPass · class · L182-L329 — private class XRayPass : ScriptableRenderPass
- MaskPassData · class · L209-L212 — private class MaskPassData
- CompositePassData · class · L214-L218 — private class CompositePassData
- XRayPass · method · L220-L223 — public XRayPass()
- Setup · method · L225-L231 — public void Setup(Settings settings)
- RecordRenderGraph · method · L233-L328 — public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
