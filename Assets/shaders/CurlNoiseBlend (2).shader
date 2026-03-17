Shader "Custom/CurlNoiseBlend"
{
    Properties
    {
        // --- Textures ---
        _MainTex    ("Texture 0 (Channel 0)", 2D) = "white" {}
        _SecondTex  ("Texture 1 (Channel 1)", 2D) = "black" {}

        // --- Animation ---
        [Toggle(_ANIMATION_ON)] _AnimationEnabled ("Enable Animation", Float) = 1
        _TimeScale  ("Time Scale", Float) = 1.0

        // --- Manual Transition Slider ---
        _Transition ("Transition (0 = Tex0, 1 = Tex1)", Range(0.0, 1.0)) = 0.0
        [Toggle(_USE_MANUAL_TRANSITION)] _UseManualTransition ("Use Manual Transition Slider", Float) = 0

        // --- Curl / Waves ---
        [Toggle(_WAVES_ON)] _WavesEnabled ("Enable Waves / Curl Distortion", Float) = 1
        _NoiseScale  ("Noise Scale", Float) = 5.0
        _WaveStrength("Wave Strength", Range(0.0, 2.0)) = 1.0
        _Epsilon     ("Curl Epsilon (detail)", Range(0.001, 0.5)) = 0.1

        // --- Texture 0 Transform ---
        _Tex0Scale   ("Tex0 Scale", Vector) = (1,1,0,0)
        _Tex0Offset  ("Tex0 Offset", Vector) = (0,0,0,0)
        _Tex0Rotation("Tex0 Rotation (degrees)", Float) = 0.0

        // --- Texture 1 Transform ---
        _Tex1Scale   ("Tex1 Scale", Vector) = (1,1,0,0)
        _Tex1Offset  ("Tex1 Offset", Vector) = (0,0,0,0)
        _Tex1Rotation("Tex1 Rotation (degrees)", Float) = 0.0

        // --- Curl Axis ---
        [Toggle] _CurlAxisX ("Curl Distort X axis", Float) = 1
        [Toggle] _CurlAxisY ("Curl Distort Y axis", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "RenderType"="Transparent"
            "Queue"="Transparent"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma shader_feature _ANIMATION_ON
            #pragma shader_feature _WAVES_ON
            #pragma shader_feature _USE_MANUAL_TRANSITION

            #include "UnityCG.cginc"

            sampler2D _MainTex;
            sampler2D _SecondTex;

            float  _TimeScale;
            float  _NoiseScale;
            float  _WaveStrength;
            float  _Epsilon;
            float  _Transition;
            float4 _Tex0Scale;
            float4 _Tex0Offset;
            float  _Tex0Rotation;
            float4 _Tex1Scale;
            float4 _Tex1Offset;
            float  _Tex1Rotation;
            float  _CurlAxisX;
            float  _CurlAxisY;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv     : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv     : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            // --- Simplex 3D Noise ---
            float3 _mod289v3(float3 x) { return x - floor(x * (1.0/289.0)) * 289.0; }
            float4 _mod289v4(float4 x) { return x - floor(x * (1.0/289.0)) * 289.0; }
            float4 _permute(float4 x)  { return _mod289v4(((x * 34.0) + 1.0) * x); }
            float4 _tis(float4 r)      { return 1.79284291400159 - 0.85373472095314 * r; }

            float snoise(float3 v)
            {
                const float2 C = float2(1.0/6.0, 1.0/3.0);
                const float4 D = float4(0.0, 0.5, 1.0, 2.0);

                float3 i  = floor(v + dot(v, C.yyy));
                float3 x0 = v - i + dot(i, C.xxx);

                float3 g  = step(x0.yzx, x0.xyz);
                float3 l  = 1.0 - g;
                float3 i1 = min(g.xyz, l.zxy);
                float3 i2 = max(g.xyz, l.zxy);

                float3 x1 = x0 - i1 + C.xxx;
                float3 x2 = x0 - i2 + C.yyy;
                float3 x3 = x0 - D.yyy;

                i = _mod289v3(i);
                float4 p = _permute(_permute(_permute(
                    i.z + float4(0.0, i1.z, i2.z, 1.0))
                    + i.y + float4(0.0, i1.y, i2.y, 1.0))
                    + i.x + float4(0.0, i1.x, i2.x, 1.0));

                float  n_ = 0.142857142857;
                float3 ns = n_ * D.wyz - D.xzx;

                float4 j  = p - 49.0 * floor(p * ns.z * ns.z);
                float4 x_ = floor(j * ns.z);
                float4 y_ = floor(j - 7.0 * x_);

                float4 xs = x_ * ns.x + ns.yyyy;
                float4 ys = y_ * ns.x + ns.yyyy;
                float4 h  = 1.0 - abs(xs) - abs(ys);

                float4 b0 = float4(xs.xy, ys.xy);
                float4 b1 = float4(xs.zw, ys.zw);

                float4 s0 = floor(b0)*2.0 + 1.0;
                float4 s1 = floor(b1)*2.0 + 1.0;
                float4 sh = -step(h, float4(0,0,0,0));

                float4 a0 = b0.xzyw + s0.xzyw * sh.xxyy;
                float4 a1 = b1.xzyw + s1.xzyw * sh.zzww;

                float3 p0 = float3(a0.xy, h.x);
                float3 p1 = float3(a0.zw, h.y);
                float3 p2 = float3(a1.xy, h.z);
                float3 p3 = float3(a1.zw, h.w);

                float4 norm = _tis(float4(dot(p0,p0), dot(p1,p1), dot(p2,p2), dot(p3,p3)));
                p0 *= norm.x; p1 *= norm.y; p2 *= norm.z; p3 *= norm.w;

                float4 m = max(0.6 - float4(dot(x0,x0), dot(x1,x1), dot(x2,x2), dot(x3,x3)), 0.0);
                m = m * m;
                return 42.0 * dot(m*m, float4(dot(p0,x0), dot(p1,x1), dot(p2,x2), dot(p3,x3)));
            }

            // --- Curl Noise ---
            float3 curlNoise(float3 p, float e)
            {
                float n1 = snoise(float3(p.x, p.y+e, p.z));
                float n2 = snoise(float3(p.x, p.y-e, p.z));
                float n3 = snoise(float3(p.x, p.y, p.z+e));
                float n4 = snoise(float3(p.x, p.y, p.z-e));
                float n5 = snoise(float3(p.x+e, p.y, p.z));
                float n6 = snoise(float3(p.x-e, p.y, p.z));
                float cx = n2-n1-n4+n3;
                float cy = n4-n3-n6+n5;
                float cz = n6-n5-n2+n1;
                return normalize(float3(cx,cy,cz) * (1.0/(2.0*e)));
            }

            // --- UV helpers ---
            float2 rotateUV(float2 uv, float deg)
            {
                float r = deg * (3.14159265/180.0);
                float s = sin(r); float c = cos(r);
                uv -= 0.5;
                uv  = float2(c*uv.x - s*uv.y, s*uv.x + c*uv.y);
                return uv + 0.5;
            }

            float2 transformUV(float2 uv, float2 sc, float2 off, float rot)
            {
                uv = rotateUV(uv, rot);
                return uv * sc + off;
            }

            // --- Vertex ---
            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            // --- Fragment ---
            fixed4 frag(v2f i) : SV_Target
            {
                float2 uv = i.uv;

                // Time
                float t = _Time.y * _TimeScale;
                #if !defined(_ANIMATION_ON)
                    t = 0.0;
                #endif

                // Blend factor f: 0 = fully Tex0, 1 = fully Tex1
                float f;
                #ifdef _USE_MANUAL_TRANSITION
                    f = _Transition;
                #else
                    f = sin(t) * 0.5 + 0.5;
                #endif

                // Curl distortion
                float2 distort = float2(0.0, 0.0);
                #ifdef _WAVES_ON
                    float3 curl = curlNoise(float3(uv, 1.0) * _NoiseScale + t, _Epsilon);
                    distort.x = (_CurlAxisX > 0.5) ? curl.x * _WaveStrength : 0.0;
                    distort.y = (_CurlAxisY > 0.5) ? curl.y * _WaveStrength : 0.0;
                #endif

                // Sample Tex0 with its distortion and transform
                float2 uv0 = uv + float2(f * distort.y, f * distort.x);
                uv0 = transformUV(uv0, _Tex0Scale.xy, _Tex0Offset.xy, _Tex0Rotation);
                fixed4 col0 = tex2D(_MainTex, uv0);

                // Sample Tex1 with its distortion and transform
                float2 uv1 = uv + float2((1.0-f)*distort.y, (1.0-f)*distort.x);
                uv1 = transformUV(uv1, _Tex1Scale.xy, _Tex1Offset.xy, _Tex1Rotation);
                fixed4 col1 = tex2D(_SecondTex, uv1);

                // Blend colour channels
                fixed4 result = lerp(col0, col1, f);

                // Blend alpha: cross-fade so at f=0 we have col0's alpha,
                // at f=1 we have col1's alpha, and midpoint is transparent.
                // This gives a natural dissolve-through-transparency feel.
                result.a = lerp(col0.a, col1.a, f) * (1.0 - 2.0 * abs(f - 0.5)) + lerp(col0.a, col1.a, f) * abs(f - 0.5) * 2.0;
                // Simpler: just lerp alpha so it mirrors the colour blend
                result.a = lerp(col0.a, col1.a, f);

                return result;
            }
            ENDCG
        }
    }
    FallBack "Transparent/Diffuse"
}
