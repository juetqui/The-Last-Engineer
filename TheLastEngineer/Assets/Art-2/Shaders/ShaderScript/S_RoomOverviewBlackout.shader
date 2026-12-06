// Room Overview Mode: fades every pixel outside the overviewed room to a flat color (black by default).
// Used by a Full Screen Pass Renderer Feature (Fetch Color Buffer on, Requirements: Depth).
// A pixel is "inside" when:
//   - it shows geometry whose position lies within the room box's footprint (seen from above, at any
//     height), or
//   - it shows no geometry (sky, void, or a transparent that writes no depth over them) and its view
//     ray crosses the box's mid-height plane within the footprint.
// Everything else fades to the outside color with the camera blend.
//   _OverviewBoxWorldToLocal : world -> unit box of the visible room (RoomOverviewOutsideMask).
//   _OverviewClip            : 0 = off (plain copy), 1 = outside fully replaced; follows the camera blend.
//   _OverviewOutsideColor    : color the outside fades to. Unset globals are 0: black, and off.
Shader "Hidden/TheLastEngineer/RoomOverviewBlackout"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        ZWrite Off ZTest Always Cull Off Blend Off

        Pass
        {
            Name "RoomOverviewBlackout"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            float4x4 _OverviewBoxWorldToLocal;
            float _OverviewClip;
            half4 _OverviewOutsideColor;

            static const float BOX_HALF = 0.5;
            // Raw depth this close to the far plane means nothing opaque was drawn there.
            static const float FAR_DEPTH_EPSILON = 1e-6;

            // Footprint only, height ignored: from above, anything over the room's floor plan belongs to
            // the room, even if it pokes above or below the box (tall walls, pillars, deep pits).
            bool IsInsideFootprint(float2 xz)
            {
                return all(abs(xz) <= BOX_HALF);
            }

            // Where the segment a -> b (unit-box space) crosses the box's mid-height plane (y = 0).
            // Only called for background pixels, whose segment always runs from the camera to the far
            // plane; a segment that never crosses the plane reports a point far outside the footprint.
            float2 CrossingAtMidPlane(float3 a, float3 b)
            {
                if (a.y < 0.0 || b.y > 0.0)
                    return float2(2.0, 2.0);

                float t = a.y / max(a.y - b.y, 1e-6);
                return lerp(a.xz, b.xz, t);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float2 uv = input.texcoord;
                half4 color = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv);

                // Uniform branch: outside the mode the pass is a plain copy.
                if (_OverviewClip <= 0.0)
                    return color;

                float rawDepth = SampleSceneDepth(uv);
                #if UNITY_REVERSED_Z
                    float depth = rawDepth;
                    bool isBackground = rawDepth <= FAR_DEPTH_EPSILON;
                #else
                    float depth = lerp(UNITY_NEAR_CLIP_VALUE, 1.0, rawDepth);
                    bool isBackground = rawDepth >= 1.0 - FAR_DEPTH_EPSILON;
                #endif

                float3 hitWS = ComputeWorldSpacePosition(uv, depth, UNITY_MATRIX_I_VP);
                float3 hitLocal = mul(_OverviewBoxWorldToLocal, float4(hitWS, 1.0)).xyz;

                // Geometry is judged by where it is, so neighbouring rooms never leak in. The background
                // has no position (its "hit" is on the far plane, way off to the side under a perspective
                // camera), so it is judged by where its ray passes the room instead. The mid-height plane
                // rather than the bottom face: the box often reaches far below the floor, and with a
                // perspective camera rays through the floor's gaps leave such a deep box through a side.
                // The near-plane start works for perspective and orthographic cameras alike.
                float2 probe = hitLocal.xz;
                if (isBackground)
                {
                    float3 nearWS = ComputeWorldSpacePosition(uv, UNITY_NEAR_CLIP_VALUE, UNITY_MATRIX_I_VP);
                    float3 nearLocal = mul(_OverviewBoxWorldToLocal, float4(nearWS, 1.0)).xyz;
                    probe = CrossingAtMidPlane(nearLocal, hitLocal);
                }

                float outside = IsInsideFootprint(probe) ? 0.0 : 1.0;
                return lerp(color, half4(_OverviewOutsideColor.rgb, color.a), (half)(outside * _OverviewClip));
            }
            ENDHLSL
        }
    }
}
