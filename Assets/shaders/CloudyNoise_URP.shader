Shader "Custom/CloudyNoise_URP"
{
    Properties
    {
        [Header(Animation)]
        [Toggle(_ENABLE_MOTION)] _EnableMotion ("Enable Motion", Float) = 1
        _TimeScale ("Time Scale", Range(0.001, 10.0)) = 1.0

        [Header(Clouds)]
        [Toggle(_ENABLE_WAVES)] _EnableWaves ("Enable Waves (FBM Layers)", Float) = 1
        _CloudScale ("Cloud Scale", Range(0.0001, 0.05)) = 0.007
        _CloudThreshold ("Cloud Threshold", Range(0.0, 1.0)) = 0.6
        _CloudSmoothing ("Cloud Edge Smoothing", Range(0.001, 0.5)) = 0.075
        _CloudBrightness ("Cloud Brightness", Range(0.0, 3.0)) = 1.0

        [Header(Sky Colors)]
        _SkyTop ("Sky Top Color", Color) = (0.06, 0.27, 0.54, 1.0)
        _SkyBottom ("Sky Bottom Color", Color) = (0.0, 0.27, 0.42, 1.0)
        _SkyBlend ("Sky Gradient Blend", Range(0.0, 1.0)) = 0.7

        [Header(Fake Lighting)]
        [Toggle(_ENABLE_LIGHTING)] _EnableLighting ("Enable Fake Lighting", Float) = 1
        _LightStrength ("Light Strength", Range(0.0, 3.0)) = 0.5
        _LightDirX ("Light Direction X", Range(-1.0, 1.0)) = 1.0
        _LightDirY ("Light Direction Y", Range(-1.0, 1.0)) = 1.0

        [Header(Texture Transform)]
        _TexOffsetX ("Texture Offset X", Range(-5.0, 5.0)) = 0.0
        _TexOffsetY ("Texture Offset Y", Range(-5.0, 5.0)) = 0.0
        _TexScale ("Texture Scale", Range(0.01, 10.0)) = 1.0
        _TexRotation ("Texture Rotation (Degrees)", Range(-180.0, 180.0)) = 0.0
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Geometry"
        }

        Pass
        {
            Name "CloudyNoise"
            Tags { "LightMode" = "UniversalForward" }

            Cull Off
            ZWrite On
            ZTest LEqual

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma shader_feature_local _ENABLE_MOTION
            #pragma shader_feature_local _ENABLE_WAVES
            #pragma shader_feature_local _ENABLE_LIGHTING

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            // ---- Properties ----
            CBUFFER_START(UnityPerMaterial)
                float  _EnableMotion;
                float  _TimeScale;
                float  _EnableWaves;
                float  _CloudScale;
                float  _CloudThreshold;
                float  _CloudSmoothing;
                float  _CloudBrightness;
                float4 _SkyTop;
                float4 _SkyBottom;
                float  _SkyBlend;
                float  _EnableLighting;
                float  _LightStrength;
                float  _LightDirX;
                float  _LightDirY;
                float  _TexOffsetX;
                float  _TexOffsetY;
                float  _TexScale;
                float  _TexRotation;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv          : TEXCOORD0;
            };

            // ---- Math helpers ----
            float2 Rotate2D(float2 v, float deg)
            {
                float rad = deg * PI / 180.0;
                float s = sin(rad);
                float c = cos(rad);
                return float2(v.x * c - v.y * s, v.x * s + v.y * c);
            }

            // ---- Noise core ----
            float cloudyNoise(float2 uv)
            {
                float sx = cos(500.0 * uv.x);
                float sy = sin(500.0 * uv.y);
                sx = lerp(sx, cos(uv.y * 1000.0), 0.5);
                sy = lerp(sy, sin(uv.x * 1000.0), 0.5);

                float2 b  = float2(sx, sy);
                float2 bn = normalize(b);
                float2 _b = b;
                b.x = _b.x * bn.x - _b.y * bn.y;
                b.y = _b.x * bn.y + _b.y * bn.x;

                float2 l = uv - float2(sin(b.x), cos(b.y));
                return length(l - b) - 0.5;
            }

            float cloudyFbm(float2 uv)
            {
                float  f       = 0.0;
                float2 rotator = float2(0.91, 1.5);

                UNITY_UNROLL
                for (int i = 0; i < 5; ++i)
                {
                    float2 tmp = uv;
                    uv.x = tmp.x * rotator.x - tmp.y * rotator.y;
                    uv.y = tmp.x * rotator.y + tmp.y * rotator.x;
                    f += 0.5 * cloudyNoise(uv) * pow(0.5, (float)(i + 1));
                }
                return f;
            }

            float clouds(float2 uv, float T)
            {
                float x = 0.0;

                #if _ENABLE_WAVES
                    x += cloudyFbm(0.5 * uv + float2( 0.10, -0.01) * T) * 0.500000;
                    x += cloudyFbm(1.0 * uv + float2( 0.12,  0.03) * T) * 0.250000;
                    x += cloudyFbm(2.0 * uv + float2( 0.15, -0.02) * T) * 0.125000;
                    x += cloudyFbm(4.0 * uv + float2( 0.20,  0.01) * T) * 0.062500;
                    x += cloudyFbm(8.0 * uv + float2( 0.15, -0.01) * T) * 0.031250;
                #else
                    x += cloudyFbm(0.5 * uv) * 0.5;
                #endif

                x = smoothstep(0.0, _CloudThreshold, x);
                float f = _CloudThreshold;
                x = (x - f) / max(1.0 - f, 0.0001);
                float _x = x;
                float lo = 0.4;
                float hi = lo + _CloudSmoothing;
                x = smoothstep(lo, hi, x);
                return saturate(x * _x * _CloudBrightness);
            }

            // ---- Vertex ----
            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv          = IN.uv;
                return OUT;
            }

            // ---- Fragment ----
            half4 frag(Varyings IN) : SV_Target
            {
                float2 ouv = IN.uv; // 0..1 original

                // Centrar UV en (0,0)
                float2 uv = ouv - float2(0.5, 0.5);

                // Corregir aspect ratio usando el tamaño de pantalla
                float aspect = _ScreenParams.x / _ScreenParams.y;
                uv.y /= aspect;

                // Transform: scale → rotate → offset
                uv  = uv * _TexScale;
                uv  = Rotate2D(uv, _TexRotation);
                uv += float2(_TexOffsetX, _TexOffsetY);

                float2 cloudUV = uv * _CloudScale;

                // Tiempo
                #if _ENABLE_MOTION
                    float T = _Time.y * _TimeScale * 0.001;
                #else
                    float T = 0.0;
                #endif

                // Nubes
                float x = clouds(cloudUV, T);

                // Gradiente de cielo (usa ouv.y para que sea siempre 0..1 desde abajo)
                half4 col = lerp(_SkyBottom, _SkyTop, smoothstep(0.0, _SkyBlend, ouv.y));

                // Compositar nubes sobre el cielo
                col   += x;
                col    = lerp(half4(x, x, x, 1.0), col, 1.0 - x);

                // Iluminación falsa
                #if _ENABLE_LIGHTING
                    float2 ld = 0.005 * normalize(float2(_LightDirX, _LightDirY))
                                * (1.0 / _ScreenParams.xy);
                    float f = 0.0;
                    UNITY_UNROLL
                    for (int k = 1; k <= 4; ++k)
                    {
                        float c = clouds(cloudUV - (float)(k * k) * ld, T)
                                  * pow(0.55, (float)k);
                        f += max(c, 0.0);
                    }
                    f   = saturate(f);
                    f   = 1.0 - f;
                    f   = pow(f, 1.2);
                    col += half4(f, f, f, 0.0) * x * _LightStrength;
                #endif

                col.a = 1.0;
                return col;
            }
            ENDHLSL
        }
    }

    FallBack "Universal Render Pipeline/Unlit"
}
