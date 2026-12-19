// Analog TV static (black & white snow) for UGUI Images.
// _Blend mixes between the sprite (0) and pure static (1); the sprite's alpha
// (and Image.color alpha) is always kept, so the silhouette never changes.
// Grain is sized in screen pixels, so it never stretches with the Image (works with Sliced/Tiled).
// Compatible with Mask (stencil) and RectMask2D. Animated with _Time: no script needed.
Shader "UI/TVStatic"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)

        [Header(Static)]
        _Blend ("Mezcla (0 sprite, 1 estatica)", Range(0,1)) = 1
        _GrainSize ("Tamano del grano (pixeles)", Range(1,16)) = 2
        _Speed ("Cuadros de estatica por segundo", Range(1,60)) = 24
        _Contrast ("Contraste (alto = blanco/negro puro)", Range(1,10)) = 1.5

        // --- Required by Unity's UI system ---
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            Name "Default"
        HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0

            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            // Wraps the frame counter so the hash keeps precision in long sessions.
            #define FRAME_WRAP 1000.0

            struct Attributes
            {
                float4 vertex   : POSITION;
                half4  color    : COLOR;
                float2 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4  color      : COLOR;
                float2 texcoord   : TEXCOORD0;
                float4 localPos   : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                half4  _Color;
                half   _Blend;
                float  _GrainSize;
                float  _Speed;
                half   _Contrast;
            CBUFFER_END

            // Set per-canvas by UGUI (not material data, so outside the CBUFFER).
            half4  _TextureSampleAdd;
            float4 _ClipRect;

            float Hash(float2 p)
            {
                return frac(sin(dot(p, float2(12.9898, 78.233))) * 43758.5453);
            }

            half Get2DClipping(float2 position, float4 clipRect)
            {
                float2 inside = step(clipRect.xy, position) * step(position, clipRect.zw);
                return inside.x * inside.y;
            }

            Varyings vert(Attributes v)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.localPos   = v.vertex;
                o.positionCS = TransformObjectToHClip(v.vertex.xyz);
                o.texcoord   = TRANSFORM_TEX(v.texcoord, _MainTex);
                o.color      = v.color * _Color;
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                half4 col = (SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.texcoord) + _TextureSampleAdd) * i.color;

                // Screen-pixel cells, re-rolled _Speed times per second.
                float2 cell  = floor(i.positionCS.xy / _GrainSize);
                float  frame = fmod(floor(_Time.y * _Speed), FRAME_WRAP);
                half   n     = Hash(cell + frame * 17.31);
                n = saturate((n - 0.5h) * _Contrast + 0.5h);

                col.rgb = lerp(col.rgb, n.xxx, _Blend);

                #ifdef UNITY_UI_CLIP_RECT
                col.a *= Get2DClipping(i.localPos.xy, _ClipRect);
                #endif

                #ifdef UNITY_UI_ALPHACLIP
                clip(col.a - 0.001);
                #endif

                return col;
            }
        ENDHLSL
        }
    }
}
