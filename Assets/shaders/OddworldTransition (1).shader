Shader "Custom/OddworldTransition"
{
    Properties
    {
        _TexB ("Texture (Target Image)", 2D) = "black" {}
        _Freq ("Frequency", Float) = 8.0
        _Period ("Period", Float) = 8.0
        _Speed ("Speed", Float) = 2.0
        _Fade ("Fade", Float) = 4.0
        _Displacement ("Displacement", Float) = 0.2

        // Manual control: 0.0 = start of transition, 1.0 = fully revealed
        _ManualT ("Manual Time (0..1)", Range(0.0, 1.0)) = 0.0
        // 0 = auto (use real time), 1 = manual
        [Toggle] _UseManual ("Use Manual Control", Float) = 0.0

        // Strength of the additive glow on the wave ring (0 = no glow)
        _GlowStrength ("Wave Glow Strength", Range(0.0, 2.0)) = 0.5
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
        }
        LOD 100

        // Alpha blend so the image fades in; wave glow is baked into RGB brightness.
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _TexB;
            float _Freq;
            float _Period;
            float _Speed;
            float _Fade;
            float _Displacement;
            float _ManualT;
            float _UseManual;
            float _GlowStrength;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv     : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos       : SV_POSITION;
                float2 uv        : TEXCOORD0;
                float4 screenPos : TEXCOORD1;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos       = UnityObjectToClipPos(v.vertex);
                o.uv        = v.uv;
                o.screenPos = ComputeScreenPos(o.pos);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // ── Aspect-correct centered UV (replicates Shadertoy U) ──────────────
                float2 screenUV = i.screenPos.xy / i.screenPos.w;
                float  aspect   = _ScreenParams.x / _ScreenParams.y;
                float2 U        = float2((screenUV.x * 2.0 - 1.0) * aspect,
                                         screenUV.y * 2.0 - 1.0);
                float  D        = length(U);

                // ── Time: auto (loops) or manual (0→1 scrub) ─────────────────────────
                float raw_time;
                if (_UseManual > 0.5)
                {
                    // Map 0..1 to a single forward pass (no loop-back)
                    raw_time = _ManualT * _Period * _Speed;
                }
                else
                {
                    raw_time = _Time.y * _Speed;
                }

                float frame_time  = fmod(raw_time, _Period);
                float pixel_time  = max(0.0, frame_time - D);

                float wave_height = (cos(pixel_time * _Freq) + 1.0) / 2.0;
                float wave_scale  = 1.0 - min(1.0, pixel_time / _Fade);

                // frac: 0 = transparent / hidden, 1 = target image fully visible
                float frac = wave_height * wave_scale;
                if (fmod(raw_time, _Period * 2.0) > _Period)
                    frac = 1.0 - frac;

                // ── Warped texture coordinate ─────────────────────────────────────────
                float2 dir = (D > 0.0001) ? (U / D) : float2(0.0, 0.0);
                float2 tc  = i.uv + dir * -((sin(pixel_time * _Freq) / _Fade) * wave_scale) * _Displacement;

                fixed4 texColor = tex2D(_TexB, tc);

                // ── Output ────────────────────────────────────────────────────────────
                // • Alpha = frac  →  fully transparent before the wave arrives,
                //                    fully opaque once it settles.
                // • RGB is the target image + an additive glow on the active wave ring.
                //   wave_height * wave_scale peaks at the ring and is 0 where settled,
                //   so the glow naturally fades out as the image locks in.
                float  waveFront = wave_height * wave_scale;
                fixed3 rgb       = texColor.rgb + waveFront * _GlowStrength;

                return fixed4(rgb, frac);
            }
            ENDCG
        }
    }
}
