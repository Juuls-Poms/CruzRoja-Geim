Shader "Custom/Cascata"
{
    Properties
    {
        [Header(Animation)]
        [Toggle] _EnableAnimation ("Enable Animation", Float) = 1
        _TimeScale ("Time Scale", Range(0, 5)) = 1.0

        [Header(Waves)]
        [Toggle] _EnableWaves ("Enable Waves", Float) = 1
        _WaveAmplitude ("Wave Amplitude", Range(0, 2)) = 1.0

        [Header(Texture Transform)]
        _TexScale ("Texture Scale", Vector) = (1, 1, 0, 0)
        _TexOffset ("Texture Offset", Vector) = (0, 0, 0, 0)
        _TexRotation ("Texture Rotation (degrees)", Range(-180, 180)) = 0

        [Header(Colors)]
        _ColBase    ("Base Color",     Color) = (0.71, 0.80, 0.56, 1)
        _ColShadow1 ("Shadow 1 Color", Color) = (0.57, 0.64, 0.47, 1)
        _ColShadow2 ("Shadow 2 Color", Color) = (0.47, 0.52, 0.36, 1)
        _ColShadow3 ("Shadow 3 Color", Color) = (0.51, 0.59, 0.48, 1)
        _ColFoam    ("Foam Color",     Color) = (0.90, 0.97, 0.77, 1)
        _ColLight   ("Light Color",    Color) = (1.00, 1.00, 0.83, 1)
        _ColSplash  ("Splash Color",   Color) = (0.77, 0.86, 0.68, 1)

        [Header(Shadow Layers)]
        _LightShadowThreshold ("Light Shadow Threshold", Range(-1, 1)) = 0.2
        _MidShadowThreshold   ("Mid Shadow Threshold",   Range(-1, 1)) = 0.5
        _DarkShadowThreshold  ("Dark Shadow Threshold",  Range(-1, 1)) = 0.4

        [Header(Noise Frequencies)]
        _NoiseFreq1 ("Noise Freq 1 (Light Shadow)", Range(1, 30)) = 10
        _NoiseFreq2 ("Noise Freq 2 (Mid Shadow)",   Range(1, 40)) = 15
        _NoiseFreq3 ("Noise Freq 3 (Dark/Foam)",    Range(1, 100)) = 50
        _NoiseFreq4 ("Noise Freq 4 (Foam Speed)",   Range(1, 200)) = 90
        _NoiseFreq5 ("Noise Freq 5 (Foam Base)",    Range(0.1, 20)) = 2
        _NoiseFreq6 ("Noise Freq 6 (Foam Shape)",   Range(1, 30)) = 10
        _NoiseFreq7 ("Noise Freq 7 (Splash)",       Range(1, 30)) = 10
        _BubbleFreq ("Bubble Frequency",            Range(1, 50))  = 20

        [Header(Foam)]
        _FoamSpeedThreshold ("Foam Speed Threshold", Range(-2, 2)) = 0.6
        _FoamThreshold       ("Foam Threshold",       Range(-2, 2)) = 0.9

        [Header(Reflections)]
        _MidReflectionY  ("Mid Reflection Y",  Range(0, 1)) = 0.5
        _MidReflectionBW ("Mid Reflection BW", Range(0.01, 0.5)) = 0.16
        _TopReflectionY  ("Top Reflection Y",  Range(0, 1)) = 0.95
        _TopReflectionBW ("Top Reflection BW", Range(0.01, 0.5)) = 0.1

        [Header(Edges)]
        _EdgeCutoff ("Edge Cutoff", Range(0.3, 0.9)) = 0.6
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            // ──────────────────────────────────────────
            // Simplex Noise (3D) – Stefan Gustavson / Ian McEwan
            // Public domain
            // ──────────────────────────────────────────
            float3 mod289_3(float3 x) { return x - floor(x / 289.0) * 289.0; }
            float4 mod289_4(float4 x) { return x - floor(x / 289.0) * 289.0; }
            float4 permute(float4 x)  { return mod289_4((x * 34.0 + 1.0) * x); }
            float4 taylorInvSqrt(float4 r) { return 1.79284291400159 - 0.85373472095314 * r; }

            float snoise(float3 v)
            {
                const float2 C = float2(1.0/6.0, 1.0/3.0);
                const float4 D = float4(0.0, 0.5, 1.0, 2.0);

                float3 i  = floor(v + dot(v, C.yyy));
                float3 x0 = v - i + dot(i, C.xxx);

                float3 g = step(x0.yzx, x0.xyz);
                float3 l = 1.0 - g;
                float3 i1 = min(g.xyz, l.zxy);
                float3 i2 = max(g.xyz, l.zxy);

                float3 x1 = x0 - i1 + C.xxx;
                float3 x2 = x0 - i2 + C.yyy;
                float3 x3 = x0 - D.yyy;

                i = mod289_3(i);
                float4 p = permute(permute(permute(
                    i.z + float4(0.0, i1.z, i2.z, 1.0)) +
                    i.y + float4(0.0, i1.y, i2.y, 1.0)) +
                    i.x + float4(0.0, i1.x, i2.x, 1.0));

                float  n_ = 0.142857142857;
                float3 ns = n_ * D.wyz - D.xzx;

                float4 j = p - 49.0 * floor(p * ns.z * ns.z);
                float4 x_ = floor(j * ns.z);
                float4 y_ = floor(j - 7.0 * x_);

                float4 x4 = x_ * ns.x + ns.yyyy;
                float4 y4 = y_ * ns.x + ns.yyyy;
                float4 h  = 1.0 - abs(x4) - abs(y4);

                float4 b0 = float4(x4.xy, y4.xy);
                float4 b1 = float4(x4.zw, y4.zw);

                float4 s0 = floor(b0) * 2.0 + 1.0;
                float4 s1 = floor(b1) * 2.0 + 1.0;
                float4 sh = -step(h, float4(0,0,0,0));

                float4 a0 = b0.xzyw + s0.xzyw * sh.xxyy;
                float4 a1 = b1.xzyw + s1.xzyw * sh.zzww;

                float3 p0 = float3(a0.xy, h.x);
                float3 p1 = float3(a0.zw, h.y);
                float3 p2 = float3(a1.xy, h.z);
                float3 p3 = float3(a1.zw, h.w);

                float4 norm = taylorInvSqrt(float4(
                    dot(p0,p0), dot(p1,p1), dot(p2,p2), dot(p3,p3)));
                p0 *= norm.x; p1 *= norm.y; p2 *= norm.z; p3 *= norm.w;

                float4 m = max(0.6 - float4(
                    dot(x0,x0), dot(x1,x1), dot(x2,x2), dot(x3,x3)), 0.0);
                m = m * m;
                return 42.0 * dot(m*m, float4(dot(p0,x0), dot(p1,x1), dot(p2,x2), dot(p3,x3)));
            }
            // ──────────────────────────────────────────

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f    { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };

            // Properties
            float  _EnableAnimation, _TimeScale;
            float  _EnableWaves, _WaveAmplitude;
            float2 _TexScale, _TexOffset;
            float  _TexRotation;

            float4 _ColBase, _ColShadow1, _ColShadow2, _ColShadow3;
            float4 _ColFoam, _ColLight, _ColSplash;

            float _LightShadowThreshold, _MidShadowThreshold, _DarkShadowThreshold;

            float _NoiseFreq1, _NoiseFreq2, _NoiseFreq3, _NoiseFreq4;
            float _NoiseFreq5, _NoiseFreq6, _NoiseFreq7, _BubbleFreq;

            float _FoamSpeedThreshold, _FoamThreshold;
            float _MidReflectionY, _MidReflectionBW, _TopReflectionY, _TopReflectionBW;
            float _EdgeCutoff;

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv  = v.uv;
                return o;
            }

            // Smooth step wrapper matching original
            float S(float a) { return smoothstep(0.0, 0.1, a); }

            // 2D UV transform: scale → rotate → offset
            float2 transformUV(float2 uv)
            {
                // Center, scale
                uv = (uv - 0.5) * _TexScale + 0.5;
                // Rotate around center
                float rad = _TexRotation * 3.14159265 / 180.0;
                float cosA = cos(rad), sinA = sin(rad);
                float2 centered = uv - 0.5;
                uv = float2(
                    centered.x * cosA - centered.y * sinA,
                    centered.x * sinA + centered.y * cosA
                ) + 0.5;
                // Offset
                uv += _TexOffset;
                return uv;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 uv = transformUV(i.uv);

                // Time
                float t = _EnableAnimation ? _Time.y * _TimeScale : 0.0;

                // Wave mask — can disable wavy lines
                float waveAmp = _EnableWaves ? _WaveAmplitude : 0.0;

                // ── Noise signals ──
                float n1 = (1.0 - uv.y) * -snoise(float3(uv.x * _NoiseFreq1 + t,
                                                           0.0,
                                                           uv.y * 0.2 + t * 0.5));

                float lightShadow = n1 + smoothstep(0.2, 0.0, uv.y);
                lightShadow = S(lightShadow - _LightShadowThreshold);

                float n2 = (1.0 - uv.y) * -snoise(float3(uv.x * _NoiseFreq2 + t * 2.0,
                                                           0.0,
                                                           uv.y * 0.2 + t * 0.5));
                float midShadow = n2 + smoothstep(0.04, 0.0, uv.y);
                midShadow = S(midShadow - _MidShadowThreshold);

                float n3 = snoise(float3(uv.x * _NoiseFreq3 + t,
                                         0.0,
                                         uv.y * 0.1 + t * 1.5));

                float darkShadow = n3 * smoothstep(0.25, 0.0,
                    abs((uv.y - 0.15) + sin(uv.x * 20.0 + t * 4.0) * 0.045 * waveAmp));
                darkShadow = S(darkShadow - _DarkShadowThreshold);

                float n4 = snoise(float3(uv.x * _NoiseFreq4 + t * 2.0,
                                         0.0,
                                         uv.y * 0.1 + t * 1.5));
                float n5 = snoise(float3(uv.x * _NoiseFreq5,
                                         0.0,
                                         uv.y * 1.0 + t * 1.0));
                float foamSpeed = S(n4 - n5 - _FoamSpeedThreshold);

                float n6 = snoise(float3(uv.x * _NoiseFreq6 + t * 0.5,
                                         t * 0.1,
                                         uv.y * 0.5 + t * 1.5));
                float foam = sin(n6 * 3.14159265 * 2.0) - _FoamThreshold;
                foam = S(foam);

                // ── Reflections ──
                float midReflection = abs(n3) * smoothstep(_MidReflectionBW, 0.0,
                    abs((uv.y - _MidReflectionY) + sin(uv.x * 10.0 + t * 1.0) * 0.08 * waveAmp));
                midReflection *= 1.0 + sin(uv.x * 3.14159265 * 4.0);
                midReflection = S(midReflection - 0.1);

                float topReflection = abs(n3) * smoothstep(_TopReflectionBW, 0.0,
                    abs((uv.y - _TopReflectionY) + sin(uv.x * 30.0 + t * 0.5) * 0.045 * waveAmp));
                topReflection *= cos(uv.x * 3.14159265 * 4.0);
                topReflection = S(topReflection - 0.1);

                // ── Splash ──
                float n7 = snoise(float3(uv.x * _NoiseFreq7 - t * 2.0,
                                         uv.y + t * 0.5,
                                         t * 2.0));
                float splash1 = smoothstep(0.10, 0.09, uv.y + 0.03 + n7 * n1 * 0.09);
                float splash2 = smoothstep(0.07, 0.06, uv.y + 0.03 + n7 * n1 * 0.09);

                // ── Bubbles ──
                float bubbles = snoise(float3(uv.x * _BubbleFreq + t * 0.3,
                                              uv.y * 10.0 - t * 3.0,
                                              t * 0.5));
                bubbles = S(bubbles - 0.72);
                bubbles *= smoothstep(0.2, 0.0, abs(uv.y - 0.15)) - splash1;

                // ── Composite ──
                float3 col = lerp(_ColBase.rgb,    _ColShadow1.rgb, lightShadow);
                col = lerp(col, _ColShadow2.rgb, midShadow);
                col = lerp(col, _ColShadow3.rgb, darkShadow);
                col = lerp(col, _ColFoam.rgb,    foamSpeed);
                col = lerp(col, _ColFoam.rgb,    foam);
                col = lerp(col, _ColLight.rgb,   midReflection + topReflection + splash1 + bubbles);
                col = lerp(col, _ColSplash.rgb,  splash2);
                float alpha = smoothstep(0.0, 0.01, sin(uv.x * 3.14159265) - _EdgeCutoff);

                return float4(col, alpha);
            }
            ENDCG
        }
    }

    CustomEditor "CascataShaderGUI"
    FallBack Off
}
