Shader "Custom/CloudyNoise"
{
    Properties
    {
        // --- Movimiento ---
        [Header(Animation)]
        [Toggle] _EnableMotion ("Enable Motion", Float) = 1
        _TimeScale ("Time Scale", Range(0.0, 5.0)) = 1.0

        // --- Nubes ---
        [Header(Clouds)]
        [Toggle] _EnableWaves ("Enable Waves (FBM Layers)", Float) = 1
        _CloudScale ("Cloud Scale", Float) = 0.007
        _CloudThreshold ("Cloud Threshold", Range(0.0, 1.0)) = 0.6
        _CloudSmoothing ("Cloud Edge Smoothing", Range(0.0, 0.5)) = 0.075
        _CloudBrightness ("Cloud Brightness", Range(0.0, 2.0)) = 1.0

        // --- Color del cielo ---
        [Header(Sky Colors)]
        _SkyTop ("Sky Top Color", Color) = (0.06, 0.27, 0.54, 1.0)
        _SkyBottom ("Sky Bottom Color", Color) = (0.0, 0.27, 0.42, 1.0)
        _SkyBlend ("Sky Gradient Blend", Range(0.0, 1.0)) = 0.7

        // --- Iluminación falsa ---
        [Header(Fake Lighting)]
        [Toggle] _EnableLighting ("Enable Fake Lighting", Float) = 1
        _LightStrength ("Light Strength", Range(0.0, 2.0)) = 0.5
        _LightDir ("Light Direction", Vector) = (1.0, 1.0, 0.0, 0.0)

        // --- Transformación de textura ---
        [Header(Texture Transform)]
        _TexOffset ("Texture Offset (XY)", Vector) = (0.0, 0.0, 0.0, 0.0)
        _TexScale ("Texture Scale", Range(0.01, 10.0)) = 1.0
        _TexRotation ("Texture Rotation (Degrees)", Range(-180.0, 180.0)) = 0.0
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Background" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            // Properties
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
            float4 _LightDir;

            float4 _TexOffset;
            float  _TexScale;
            float  _TexRotation;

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
                o.uv  = v.uv;
                return o;
            }

            // ---- Helpers ----
            float2 Rotate2D(float2 v, float angleDeg)
            {
                float rad = angleDeg * 3.14159265 / 180.0;
                float c = cos(rad);
                float s = sin(rad);
                return float2(v.x * c - v.y * s, v.x * s + v.y * c);
            }

            // ---- Core noise ----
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
                float  f        = 0.0;
                float2 rotator  = float2(0.91, 1.5);

                for (int i = 0; i < 5; ++i)
                {
                    float2 tmp = uv;
                    uv.x = tmp.x * rotator.x - tmp.y * rotator.y;
                    uv.y = tmp.x * rotator.y + tmp.y * rotator.x;
                    f += 0.5 * cloudyNoise(uv) * pow(0.5, float(i + 1));
                }
                return f;
            }

            float clouds(float2 uv, float T)
            {
                float x = 0.0;

                if (_EnableWaves > 0.5)
                {
                    x += cloudyFbm(0.5 * uv + float2( 0.10, -0.01) * T) * 0.500000;
                    x += cloudyFbm(1.0 * uv + float2( 0.12,  0.03) * T) * 0.250000;
                    x += cloudyFbm(2.0 * uv + float2( 0.15, -0.02) * T) * 0.125000;
                    x += cloudyFbm(4.0 * uv + float2( 0.20,  0.01) * T) * 0.062500;
                    x += cloudyFbm(8.0 * uv + float2( 0.15, -0.01) * T) * 0.031250;
                }
                else
                {
                    x += cloudyFbm(0.5 * uv) * 0.5;
                }

                x = smoothstep(0.0, _CloudThreshold, x);
                float f = _CloudThreshold;
                x = (x - f) / (1.0 - f);
                float _x = x;
                float lo = 0.4;
                float hi = lo + _CloudSmoothing;
                x = smoothstep(lo, hi, x);
                return x * _x * _CloudBrightness;
            }

            // ---- Fake fwidth approximation (screen-space derivative) ----
            // We approximate a small delta for the lighting pass
            fixed4 frag(v2f i) : SV_Target
            {
                float2 ouv = i.uv;

                // Center UV
                float2 uv = ouv - float2(0.5, 0.5);
                // Maintain aspect ratio (assume square; for non-square use _ScreenParams)
                float aspect = _ScreenParams.x / _ScreenParams.y;
                uv.y /= aspect;

                // Texture transform: scale → rotate → offset
                uv = uv * _TexScale;
                uv = Rotate2D(uv, _TexRotation);
                uv += _TexOffset.xy;

                float2 cloudUV = uv * _CloudScale;

                // Time
                float rawT = _EnableMotion > 0.5 ? _Time.y * _TimeScale : 0.0;
                float T    = rawT * 0.001;

                // Cloud value
                float x = clouds(cloudUV, T);

                // Sky gradient
                fixed4 top    = _SkyTop;
                fixed4 bottom = _SkyBottom;
                fixed4 col    = lerp(bottom, top, smoothstep(0.0, _SkyBlend, ouv.y));

                // Composite clouds
                col    += x;
                col     = lerp(float4(x, x, x, 1.0), col, 1.0 - x);

                // Fake lighting
                if (_EnableLighting > 0.5)
                {
                    float2 ld = 0.005 * normalize(_LightDir.xy) * (1.0 / _ScreenParams.xy);
                    float  f  = 0.0;
                    for (int k = 1; k <= 4; ++k)
                    {
                        float c = clouds(cloudUV - float(k * k) * ld, T) * pow(0.55, float(k));
                        f += max(c, 0.0);
                    }
                    f = clamp(f, 0.0, 1.0);
                    f = 1.0 - f;
                    f = pow(f, 1.2);
                    col += float4(f, f, f, 0.0) * x * _LightStrength;
                }

                col.a = 1.0;
                return col;
            }
            ENDCG
        }
    }
    FallBack "Unlit/Color"
}
