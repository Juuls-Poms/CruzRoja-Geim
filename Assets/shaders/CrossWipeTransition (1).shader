Shader "Custom/URP/CrossWipeTransition"
{
    Properties
    {
        [Header(Textures)]
        _MainTex  ("Texture A (From)", 2D) = "white" {}
        _TextureB ("Texture B (To)",   2D) = "white" {}

        [Header(Transition)]
        [Toggle] _AutoAnimate ("Auto Animate", Float) = 1
        _Progress  ("Manual Progress (0-1)",  Range(0, 1)) = 0.0
        _Duration  ("Animation Duration (s)", Float)       = 2.0
        _EdgeWidth ("Edge Width (w)",         Range(0.0, 0.5)) = 0.05

        [Header(Zone Colors)]
        [Toggle] _UseTintA    ("Tint Texture A Zone",      Float) = 0
        _TintA         ("Tint Color A",                    Color) = (1, 1, 1, 1)
        _TintAStrength ("Tint A Strength",           Range(0,1)) = 0.5

        // Mode 0 = Texture B as-is | 1 = Flat color (set alpha=0 for transparent) | 2 = Texture B x color
        [Enum(Texture B,0, Flat Color,1, Texture x Color,2)]
        _TexBMode ("Texture B Zone Mode", Float) = 1
        _TintB    ("Tint / Flat Color B", Color) = (0, 0, 0, 0)

        [Header(Cross Color Overlay)]
        [Toggle] _ShowCrossColor ("Show Cross Color Overlay", Float) = 0
        _CrossColor         ("Cross Color",         Color)      = (1, 1, 1, 1)
        _CrossColorStrength ("Cross Color Strength", Range(0,1)) = 0.5

        [Header(Cross Transform)]
        _CrossScale    ("Cross Scale",          Range(0.1, 10.0)) = 1.0
        _CrossRotation ("Cross Rotation (deg)", Range(0, 360))    = 0.0
        _CrossOffsetX  ("Cross Offset X",       Range(-1, 1))     = 0.0
        _CrossOffsetY  ("Cross Offset Y",       Range(-1, 1))     = 0.0

        [Header(Advanced)]
        _GammaA ("Gamma Correction (Tex A)", Range(0.1, 4.0)) = 1.5
    }

    SubShader
    {
        Tags
        {
            "RenderType"     = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "Queue"          = "Transparent"
        }

        Pass
        {
            Name "CrossWipe"
            Tags { "LightMode" = "UniversalForward" }

            Cull Off
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);  SAMPLER(sampler_MainTex);
            TEXTURE2D(_TextureB); SAMPLER(sampler_TextureB);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                float4 _TextureB_ST;

                float  _AutoAnimate;
                float  _Progress;
                float  _Duration;
                float  _EdgeWidth;

                float  _UseTintA;
                float4 _TintA;
                float  _TintAStrength;

                float  _TexBMode;
                float4 _TintB;

                float  _ShowCrossColor;
                float4 _CrossColor;
                float  _CrossColorStrength;

                float  _CrossScale;
                float  _CrossRotation;
                float  _CrossOffsetX;
                float  _CrossOffsetY;

                float  _GammaA;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv         : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv          : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                UNITY_SETUP_INSTANCE_ID(IN);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = TRANSFORM_TEX(IN.uv, _MainTex);
                return OUT;
            }

            float2 RotateUV(float2 uv, float angleDeg)
            {
                float rad = angleDeg * (3.14159265 / 180.0);
                float s = sin(rad), c = cos(rad);
                return float2(c*uv.x - s*uv.y, s*uv.x + c*uv.y);
            }

            float CrossSDF(float2 uv)
            {
                float2 p = uv - float2(0.5, 0.5);
                p -= float2(_CrossOffsetX, _CrossOffsetY);
                p  = RotateUV(p, _CrossRotation);
                p /= _CrossScale;
                return min(abs(p.x), abs(p.y));
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float2 uv = IN.uv;

                // ── Texture A (gamma + optional tint) ────────────────────────
                half4 colorA = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv);
                colorA = pow(max(colorA, 0.0001), _GammaA);
                if (_UseTintA > 0.5)
                    colorA.rgb = lerp(colorA.rgb, _TintA.rgb * colorA.rgb, _TintAStrength);

                // ── Texture B / color B zone ──────────────────────────────────
                half4 rawB = SAMPLE_TEXTURE2D(_TextureB, sampler_TextureB, uv);
                half4 colorB;
                if      (_TexBMode < 0.5) colorB = rawB;            // Texture B as-is
                else if (_TexBMode < 1.5) colorB = _TintB;          // Flat color (alpha=0 → transparent)
                else                      colorB = rawB * _TintB;   // Texture B × color

                // ── Transition t ──────────────────────────────────────────────
                float t = (_AutoAnimate > 0.5)
                    ? fmod(_Time.y, _Duration) / _Duration
                    : saturate(_Progress);

                // ── Cross SDF ─────────────────────────────────────────────────
                float w          = _EdgeWidth;
                float correction = lerp(w, -w, t);
                float d          = CrossSDF(uv);
                float choose     = smoothstep(t*0.5 - w, t*0.5 + w, d + correction);

                // ── Blend RGB + Alpha ─────────────────────────────────────────
                // choose=0 → colorB zone (can be transparent alpha=0)
                // choose=1 → colorA zone (fully visible)
                half4 result = half4(
                    lerp(colorB.rgb, colorA.rgb, choose),
                    lerp(colorB.a,   colorA.a,   choose)
                );

                // ── Cross edge colour overlay ─────────────────────────────────
                if (_ShowCrossColor > 0.5)
                {
                    float edge = saturate((1.0 - abs(choose - 0.5) * 2.0) * 4.0);
                    float str  = edge * _CrossColorStrength * _CrossColor.a;
                    result.rgb = lerp(result.rgb, _CrossColor.rgb, str);
                    result.a   = max(result.a, str);
                }

                return result;
            }
            ENDHLSL
        }
    }

    FallBack "Hidden/Universal Render Pipeline/FallbackError"
    CustomEditor "CrossWipeTransitionGUI"
}
