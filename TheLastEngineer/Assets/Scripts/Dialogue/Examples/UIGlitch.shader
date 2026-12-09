// Shader de interferencia / glitch para elementos UI (Image, RawImage) dentro de un Canvas.
// Compatible con Mask, RectMask2D y todos los modos de Canvas.
Shader "UI/Glitch"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)

        [Header(Glitch)]
        _Intensity ("Intensidad (la controla el script)", Range(0,1)) = 0
        _RGBSplit ("Separacion RGB", Range(0,0.1)) = 0.02
        _LineShift ("Desplazamiento de bandas", Range(0,0.3)) = 0.06
        _BlockCount ("Cantidad de bandas", Range(1,100)) = 25
        _Speed ("Velocidad (saltos por segundo)", Range(1,60)) = 15
        _ScanlineCount ("Cantidad de scanlines", Range(0,800)) = 250
        _ScanlineStrength ("Fuerza de scanlines", Range(0,1)) = 0.35
        _NoiseStrength ("Ruido (estatica)", Range(0,1)) = 0.2
        _Flicker ("Parpadeo", Range(0,1)) = 0.15

        // Tiempo que manda el script (no depende de Time.timeScale)
        [HideInInspector] _GlitchTime ("Glitch Time", Float) = 0

        // --- Requerido por el sistema de UI de Unity ---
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
        CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0

            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP

            struct appdata_t
            {
                float4 vertex   : POSITION;
                float4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex        : SV_POSITION;
                fixed4 color         : COLOR;
                float2 texcoord      : TEXCOORD0;
                float4 worldPosition : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;
            fixed4 _TextureSampleAdd;
            float4 _ClipRect;

            float _Intensity;
            float _RGBSplit;
            float _LineShift;
            float _BlockCount;
            float _Speed;
            float _ScanlineCount;
            float _ScanlineStrength;
            float _NoiseStrength;
            float _Flicker;
            float _GlitchTime;

            float hash(float2 p)
            {
                return frac(sin(dot(p, float2(12.9898, 78.233))) * 43758.5453);
            }

            v2f vert(appdata_t v)
            {
                v2f OUT;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);
                OUT.worldPosition = v.vertex;
                OUT.vertex = UnityObjectToClipPos(OUT.worldPosition);
                OUT.texcoord = TRANSFORM_TEX(v.texcoord, _MainTex);
                OUT.color = v.color * _Color;
                return OUT;
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                float2 uv = IN.texcoord;

                // Tiempo "a saltos" para que el glitch se vea entrecortado
                float t = floor(_GlitchTime * _Speed);

                // 1) Bandas horizontales que se desplazan
                float band   = floor(uv.y * _BlockCount);
                float active = step(1.0 - _Intensity * 0.6, hash(float2(band, t + 7.0)));
                float shift  = (hash(float2(band, t)) - 0.5) * 2.0 * _LineShift * active;

                // Pequeño temblor de toda la imagen
                shift += (hash(float2(t, 1.7)) - 0.5) * 0.01 * _Intensity;

                // 2) Separacion de canales RGB (aberracion cromatica)
                float split = _RGBSplit * _Intensity * (0.5 + hash(float2(t, 3.1)));

                fixed4 cR = tex2D(_MainTex, uv + float2(shift + split, 0)) + _TextureSampleAdd;
                fixed4 cG = tex2D(_MainTex, uv + float2(shift, 0))         + _TextureSampleAdd;
                fixed4 cB = tex2D(_MainTex, uv + float2(shift - split, 0)) + _TextureSampleAdd;

                fixed4 col;
                col.a   = max(cG.a, max(cR.a, cB.a));
                col.rgb = float3(cR.r * cR.a, cG.g * cG.a, cB.b * cB.a) / max(col.a, 0.001);
                col *= IN.color;

                // 3) Scanlines
                float scan = sin((uv.y * _ScanlineCount + _GlitchTime * 10.0) * 3.14159) * 0.5 + 0.5;
                col.rgb *= 1.0 - scan * _ScanlineStrength * _Intensity;

                // 4) Ruido / estatica
                float n = hash(uv * 512.0 + t);
                col.rgb = lerp(col.rgb, n.xxx, _NoiseStrength * _Intensity);

                // 5) Parpadeo de brillo
                col.rgb *= 1.0 - _Flicker * _Intensity * hash(float2(t, 9.3));

                #ifdef UNITY_UI_CLIP_RECT
                col.a *= UnityGet2DClipping(IN.worldPosition.xy, _ClipRect);
                #endif

                #ifdef UNITY_UI_ALPHACLIP
                clip(col.a - 0.001);
                #endif

                return col;
            }
        ENDCG
        }
    }
}
