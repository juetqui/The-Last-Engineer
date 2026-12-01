// Outline distance fade: hides QuickOutline fills that are far from the player or on another floor,
// driven by globals (no per-material data, no CPU work per outline).
//   _OutlineFadeOrigin.xyz : player world position (OutlineFadeOrigin); w = 1 while active.
//   _OutlineFadeRange.xy   : horizontal (XZ) distance where the fade starts and where the outline is gone.
//   _FloorCutHeights.xyz   : world Y where floors 0|1, 1|2 and 2|3 meet (FloorDitherManager, same global
//                            as FloorDither.hlsl).
//   _FloorCurrent          : player's floor index + 1 (FloorDitherManager); 0 = no floor manager.
// Unset globals are 0, which turns each rule off: scenes without a player or a floor manager look as before.

#ifndef OUTLINE_DISTANCE_FADE_INCLUDED
#define OUTLINE_DISTANCE_FADE_INCLUDED

float4 _OutlineFadeOrigin;
float4 _OutlineFadeRange;
float4 _FloorCutHeights;
float _FloorCurrent;

// Clip-space point outside the view volume: every vertex of a hidden outline collapses onto it,
// so its triangles are clipped before rasterization and cost no fill.
static const float4 OUTLINE_FADE_CULLED_POSITION = float4(2.0, 2.0, 2.0, 1.0);

// 0 = hidden, 1 = fully visible. Evaluated at the object origin, not per vertex, so the whole outline
// fades as one and a floor cut never splits it. Valid because the outline shaders disable batching.
float OutlineDistanceFade_Alpha()
{
    float3 originWS = float3(unity_ObjectToWorld._m03, unity_ObjectToWorld._m13, unity_ObjectToWorld._m23);
    float alpha = 1.0;

    if (_OutlineFadeOrigin.w > 0.5)
    {
        float distanceXZ = length(originWS.xz - _OutlineFadeOrigin.xz);
        alpha = 1.0 - smoothstep(_OutlineFadeRange.x, _OutlineFadeRange.y, distanceXZ);
    }

    if (_FloorCurrent > 0.5)
    {
        float floorIndex = step(_FloorCutHeights.x, originWS.y)
                         + step(_FloorCutHeights.y, originWS.y)
                         + step(_FloorCutHeights.z, originWS.y);
        float sameFloor = abs(floorIndex - (_FloorCurrent - 1.0)) < 0.5 ? 1.0 : 0.0;
        alpha *= sameFloor;
    }

    return alpha;
}

float4 OutlineDistanceFade_ClipPosition(float4 clipPosition, float alpha)
{
    return alpha > 0.0 ? clipPosition : OUTLINE_FADE_CULLED_POSITION;
}

#endif
