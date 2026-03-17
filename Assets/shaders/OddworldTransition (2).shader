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

        // Ripple origin in UV space: (0.5, 0.5) = centre of the plane
        _RippleOrigin ("Ripple Origin (UV)", Vector) = (0.5, 0.5, 0, 0)

        // Manual control: 0.0 = start of transition, 1.0 = fully revealed
        _ManualT ("Manual Time (0..1)", Range(0.0, 1.0)) = 0.0
        [Toggle] _UseManual ("Use Manual Control", Float) = 0.0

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
            float4    _TexB_ST;
            float     _Freq;
            float     _Period;
            float     _Speed;
            float     _Fade;
            float     _Displacement;
            float2    _RippleOrigin;
            float     _ManualT;
            float     _UseManual;
            float     _GlowStrength;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv     : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv  : TEXCOORD0;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv  = TRANSFORM_TEX(v.uv, _TexB);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // ── UV-space vector from ripple origin to this pixel ──────────────────
                // Remap UVs to -1..1 range centred on _RippleOrigin so D is normalised.
                float2 U = (i.uv - _RippleOrigin) * 2.0;
                float  D = length(U);

                // ── Time ─────────────────────────────────────────────────────────────
                float raw_time;
                if (_UseManual > 0.5)
                    raw_time = _ManualT * _Period * _Speed;
                else
                    raw_time = _Time.y * _Speed;

                float frame_time = fmod(raw_time, _Period);
                float pixel_time = max(0.0, frame_time - D);

                float wave_height = (cos(pixel_time * _Freq) + 1.0) / 2.0;
                float wave_scale  = 1.0 - min(1.0, pixel_time / _Fade);

                float frac = wave_height * wave_scale;
                if (fmod(raw_time, _Period * 2.0) > _Period)
                    frac = 1.0 - frac;

                // ── Warped texture coordinate ─────────────────────────────────────────
                float2 dir = (D > 0.0001) ? (U / D) : float2(0.0, 0.0);
                float2 tc  = i.uv + dir * -((sin(pixel_time * _Freq) / _Fade) * wave_scale) * _Displacement;

                fixed4 texColor = tex2D(_TexB, tc);

                float  waveFront = wave_height * wave_scale;
                fixed3 rgb       = texColor.rgb + waveFront * _GlowStrength;

                return fixed4(rgb, frac);
            }
            ENDCG
        }
    }
}
