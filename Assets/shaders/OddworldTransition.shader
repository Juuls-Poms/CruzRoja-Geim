Shader "Custom/OddworldTransition"
{
    Properties
    {
        _TexA ("Texture A (From)", 2D) = "white" {}
        _TexB ("Texture B (To)", 2D) = "black" {}
        _Freq ("Frequency", Float) = 8.0
        _Period ("Period", Float) = 8.0
        _Speed ("Speed", Float) = 2.0
        _Fade ("Fade", Float) = 4.0
        _Displacement ("Displacement", Float) = 0.2
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _TexA;
            sampler2D _TexB;
            float _Freq;
            float _Period;
            float _Speed;
            float _Fade;
            float _Displacement;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                // Pass screen position for aspect-correct UV math
                float4 screenPos : TEXCOORD1;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.screenPos = ComputeScreenPos(o.pos);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // Reconstruct Shadertoy-style UV coordinates
                // R = resolution, fragCoord = pixel position
                // U = ((2 * fragCoord) - R) / min(R.x, R.y)  -- aspect-corrected, centered
                float2 screenUV = i.screenPos.xy / i.screenPos.w; // 0..1
                float aspect = _ScreenParams.x / _ScreenParams.y;

                // Centered, aspect-correct coordinate (like Shadertoy U)
                float2 U;
                U.x = (screenUV.x * 2.0 - 1.0) * aspect;
                U.y = screenUV.y * 2.0 - 1.0;
                // Shadertoy divides by min(R.x,R.y)/R.y => when landscape, that's 1.0 on Y
                // The above already matches that convention.

                float D = length(U);

                // T is just the standard 0..1 UV mapped to aspect space for sampling
                // In Shadertoy: T = fragCoord / R.y  (so x goes 0..aspect, y goes 0..1)
                // We'll use the mesh UV directly for texture sampling base.
                float2 T = i.uv;

                float frame_time = fmod(_Time.y * _Speed, _Period);
                float pixel_time = max(0.0, frame_time - D);

                float wave_height = (cos(pixel_time * _Freq) + 1.0) / 2.0;
                float wave_scale = 1.0 - min(1.0, pixel_time / _Fade);
                float frac = wave_height * wave_scale;

                if (fmod(_Time.y * _Speed, _Period * 2.0) > _Period)
                {
                    frac = 1.0 - frac;
                }

                // Displacement offset — guard against D == 0 at center
                float2 dir = (D > 0.0001) ? (U / D) : float2(0, 0);
                float2 tc = T + dir * -((sin(pixel_time * _Freq) / _Fade) * wave_scale) * _Displacement;

                fixed4 colA = tex2D(_TexA, tc);
                fixed4 colB = tex2D(_TexB, tc);

                return lerp(colA, colB, frac);
            }
            ENDCG
        }
    }
}
