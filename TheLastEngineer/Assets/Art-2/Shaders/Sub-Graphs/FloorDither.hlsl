// Floor dither: hides the floors the player is not on and the DitherVolume boxes between camera and player,
// driven by globals that FloorDitherManager publishes.
//   _FloorCutHeights.xyz : world Y where floors 0|1, 1|2 and 2|3 meet (w unused).
//   _FloorFade           : how hidden each floor is, 0 = visible, 1 = hidden (x = lowest floor).
//   _DitherVolumeWorldToLocal[4] : world -> unit box ([-0.5, 0.5] per axis) of each DitherVolume slot.
//   _DitherVolumeFade    : how hidden each volume slot is (0 = off). A pixel takes the most hidden of its
//                          floor and every box it falls in. Globals, not material properties: the SRP
//                          Batcher is unaffected.
//   Renderers with the "DitherVolumeExcluded" Rendering Layer ignore the floor fade (not the volumes nor
//                          the overview). FloorDitherManager sets it from its excluded GameObject layers.
//   _FloorOccluderPass   : set to 1 by PlayerXRayFeature around its occluder depth pass, so every
//                          floor that is even partially hidden is discarded there instead of dithered.
//   _OverviewBoxesWorldToLocal[8] : world -> unit box of each box of the room shown by the Room Overview
//                          Mode (RoomOverviewOutsideMask publishes them; unused slots map every point
//                          outside, so all 8 are tested without a count). Must match MaxRoomBoxes in C#.
//   _OverviewClip        : how hidden everything outside those boxes is (0 = off, 1 = gone). It keeps casting
//                          shadows, so the room's lighting doesn't change while the outside disappears.
//                          Inside the boxes the floor fade is lifted by the same amount: while overviewing,
//                          the box height decides what shows, not the floor cuts (the volumes still apply).
// Unset globals are 0, which means every floor is visible: scenes without a manager look normal.

#ifndef FLOOR_DITHER_INCLUDED
#define FLOOR_DITHER_INCLUDED

float4 _FloorCutHeights;
float4 _FloorFade;
float _FloorOccluderPass;
float4x4 _DitherVolumeWorldToLocal[4];
float4 _DitherVolumeFade;
#define OVERVIEW_MAX_BOXES 8
float4x4 _OverviewBoxesWorldToLocal[OVERVIEW_MAX_BOXES];
float _OverviewClip;

// Must match ExcludedRenderingLayer in FloorDitherManager.cs.
#define FLOOR_DITHER_EXCLUDED_LAYER (1u << 4)

bool FloorDither_IsExcluded()
{
#ifdef SHADERGRAPH_PREVIEW
    return false;
#else
    // Per-draw value, set by Unity from Renderer.renderingLayerMask.
    return (asuint(unity_RenderingLayer.x) & FLOOR_DITHER_EXCLUDED_LAYER) != 0;
#endif
}

// Same 4x4 Bayer thresholds as Shader Graph's Dither node, so the pattern matches the old floor shader.
static const float FLOOR_DITHER_THRESHOLDS[16] =
{
    1.0 / 17.0,  9.0 / 17.0,  3.0 / 17.0, 11.0 / 17.0,
    13.0 / 17.0, 5.0 / 17.0, 15.0 / 17.0,  7.0 / 17.0,
    4.0 / 17.0, 12.0 / 17.0,  2.0 / 17.0, 10.0 / 17.0,
    16.0 / 17.0, 8.0 / 17.0, 14.0 / 17.0,  6.0 / 17.0
};

float FloorDither_Fade(float worldY)
{
    float floorIndex = step(_FloorCutHeights.x, worldY)
                     + step(_FloorCutHeights.y, worldY)
                     + step(_FloorCutHeights.z, worldY);
    float4 isFloor = float4(floorIndex == 0.0, floorIndex == 1.0, floorIndex == 2.0, floorIndex == 3.0);
    return dot(_FloorFade, isFloor);
}

float FloorDither_VolumeFade(float3 positionWS)
{
    // Uniform branch (same value for every pixel): with no volume dithering, skip the matrix multiplies.
    if (dot(_DitherVolumeFade, 1.0) <= 0.0)
        return 0.0;

    float fade = 0.0;
    [unroll]
    for (int i = 0; i < 4; i++)
    {
        float3 local = mul(_DitherVolumeWorldToLocal[i], float4(positionWS, 1.0)).xyz;
        float inside = all(abs(local) <= 0.5) ? 1.0 : 0.0;
        fade = max(fade, inside * _DitherVolumeFade[i]);
    }
    return fade;
}

// floorFade adjusted for the Room Overview Mode: lifted inside the room, raised to hidden outside it.
float FloorDither_ApplyOverview(float3 positionWS, float floorFade)
{
    // Uniform branch: outside the Room Overview Mode this costs nothing.
    if (_OverviewClip <= 0.0)
        return floorFade;

#if defined(SHADERPASS) && defined(SHADERPASS_SHADOWCASTER) && (SHADERPASS == SHADERPASS_SHADOWCASTER)
    // Shadows stay as they are in gameplay: the outside keeps casting into the room, and the floors
    // hidden by the floor fade still cast none.
    return floorFade;
#else
    // Inside the room = inside any of its boxes.
    float inside = 0.0;
    [unroll]
    for (int i = 0; i < OVERVIEW_MAX_BOXES; i++)
    {
        float3 local = mul(_OverviewBoxesWorldToLocal[i], float4(positionWS, 1.0)).xyz;
        inside = max(inside, all(abs(local) <= 0.5) ? 1.0 : 0.0);
    }
    return lerp(max(floorFade, _OverviewClip), floorFade * (1.0 - _OverviewClip), inside);
#endif
}

// Visibility is 1 (keep) or 0 (discard). Multiply it into Alpha; opaque graphs need Alpha Clip on.
// Only a _float version: it takes a world position, which must not drop to half precision, so the
// Custom Function node is set to Single precision.
void FloorDither_float(float3 PositionWS, float4 ScreenPosition, out float Visibility)
{
    float floorFade = FloorDither_IsExcluded() ? 0.0 : FloorDither_Fade(PositionWS.y);
    float fade = max(FloorDither_ApplyOverview(PositionWS, floorFade), FloorDither_VolumeFade(PositionWS));

    if (_FloorOccluderPass > 0.5)
    {
        Visibility = fade > 0.0 ? 0.0 : 1.0;
        return;
    }

    uint2 pixel = (uint2)(ScreenPosition.xy * _ScreenParams.xy);
    uint index = (pixel.x % 4) * 4 + pixel.y % 4;
    Visibility = (1.0 - fade) > FLOOR_DITHER_THRESHOLDS[index] ? 1.0 : 0.0;
}

#endif
