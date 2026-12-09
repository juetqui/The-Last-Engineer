// Interferencia / estatica / glitch para paneles UI (fondo de caja de dialogo).
// Funciona con paneles lisos, Sliced (9-slice) o Tiled: el efecto se calcula sobre
// el rectangulo completo gracias a los datos que pone UIGlitchPanel.cs en TEXCOORD1.
// Compatible con Mask y RectMask2D.
Shader "UI/GlitchPanel"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)

        [Header(Intensidad (la controla el script))]
        _Intensity ("Intensidad", Range(0,1)) = 0.15
        _Speed ("Velocidad del glitch (saltos/seg)", Range(1,60)) = 15

        [Header(Cortes horizontales)]
        _BlockCount ("Cantidad de bandas", Range(1,80)) = 20
        _TearAmount ("Desplazamiento de corte", Range(0,0.3)) = 0.06
        _BandColorA ("Color de banda A", Color) = (0,1,1,1)
        _BandColorB ("Color de banda B", Color) = (1,0,1,1)
        _BandColorStrength ("Fuerza color de bandas", Range(0,1)) = 0.35

        [Header(Estatica)]
        _StaticStrength ("Fuerza de estatica", Range(0,1)) = 0.5
        _StaticSize ("Tamano del grano (unidades UI)", Range(1,16)) = 2

        [Header(Siempre activos (0 para quitar))]
        _ScanlineSpacing ("Separacion scanlines (unidades UI)", Range(1,20)) = 4
        _ScanlineStrength ("Fuerza scanlines", Range(0,1)) = 0.2
        _RollSpeed ("Velocidad barra rodante", Range(0,2)) = 0.25
        _RollWidth ("Ancho barra rodante", Range(0.01,0.5)) = 0.1
        _RollStrength ("Fuerza barra rodante", Range(0,1)) = 0.12

        [Header(Parpadeo)]
        _Flicker ("Parpadeo de brillo", Range(0,1)) = 0.25
        _AlphaFlicker ("Parpadeo de transparencia", Range(0,1)) = 0.4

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
                float4 vertex    : POSITION;
                float4 color     : COLOR;
                float2 texcoord  : TEXCOORD0;
                float4 panel     : TEXCOORD1; // xy = posicion 0-1 en el panel, zw = tamano del panel
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex        : SV_POSITION;
                fixed4 color         : COLOR;
                float2 texcoord      : TEXCOORD0;
                float4 panel         : TEXCOORD1;
                float4 worldPosition : TEXCOORD2;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;
            fixed4 _TextureSampleAdd;
            float4 _ClipRect;

            float _Intensity, _Speed;
            float _BlockCount, _TearAmount;
            fixed4 _BandColorA, _BandColorB;
            float _BandColorStrength;
            float _StaticStrength, _StaticSize;
            float _ScanlineSpacing, _ScanlineStrength;
            float _RollSpeed, _RollWidth, _RollStrength;
            float _Flicker, _AlphaFlicker;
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
                OUT.panel = v.panel;
                OUT.color = v.color * _Color;
                return OUT;
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                float2 p    = IN.panel.xy;
                float2 size = max(IN.panel.zw, 1.0);
                float  T    = _GlitchTime;
                float  I    = _Intensity;

                // Tiempo a saltos (acotado para no perder precision en partidas largas)
                float t = fmod(floor(T * _Speed), 1000.0);

                fixed4 col = (tex2D(_MainTex, IN.texcoord) + _TextureSampleAdd) * IN.color;

                // 1) Cortes horizontales: bandas que se corren y recortan el borde del panel
                float band   = floor(p.y * _BlockCount);
                float active = step(1.0 - I * 0.6, hash(float2(band, t + 7.0)));
                float shift  = (hash(float2(band, t)) - 0.5) * 2.0 * _TearAmount * active;
                float px     = p.x + shift;
                col.a *= step(0.0, px) * step(px, 1.0);

                // Color en las bandas afectadas (cian / magenta por defecto)
                float3 bandCol = hash(float2(band, t + 3.0)) > 0.5 ? _BandColorA.rgb : _BandColorB.rgb;
                col.rgb += bandCol * active * _BandColorStrength;

                // 2) Estatica (grano en unidades UI, no se estira con el panel)
                float2 cell = floor(p * size / _StaticSize);
                float  seed = frac(floor(T * 30.0) * 0.1234) * 100.0;
                float  n    = hash(cell + seed);
                col.rgb = lerp(col.rgb, n.xxx, _StaticStrength * I);

                // 3) Scanlines (siempre activas)
                float scan = sin(p.y * size.y / _ScanlineSpacing * 3.14159) * 0.5 + 0.5;
                col.rgb *= 1.0 - scan * _ScanlineStrength;

                // 4) Barra rodante tipo VHS (siempre activa)
                float roll = smoothstep(1.0 - _RollWidth, 1.0, frac(p.y + T * _RollSpeed));
                col.rgb += roll * _RollStrength;

                // 5) Parpadeo de brillo y caidas de transparencia (con los picos)
                col.rgb *= 1.0 - _Flicker * I * hash(float2(t, 9.3));
                col.a   *= 1.0 - _AlphaFlicker * I * step(0.7, hash(float2(t, 4.1)));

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
