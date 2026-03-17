Shader "Custom/Ocean2D"
{
    Properties
    {
        [Header(Colors)]
        _WaterColor ("Water Color", Color) = (0.0, 0.4453, 0.7305, 1.0)
        _WaterColor2 ("Water Color 2", Color) = (0.0, 0.4180, 0.6758, 1.0)
        _FoamColor ("Foam Color", Color) = (0.8125, 0.9609, 0.9648, 1.0)

        [Header(Texture Transform)]
        _TextureScale ("Texture Scale", Float) = 32.0
        _UVScale ("UV Scale", Vector) = (0.25, 0.25, 0, 0)
        _UVOffset ("UV Offset (Pan)", Vector) = (0.0, 0.0, 0, 0)
        _UVRotation ("UV Rotation (degrees)", Float) = 0.0

        [Header(Wave Settings)]
        [Toggle] _EnableWaves ("Enable Waves", Float) = 1.0
        _WaveParallaxStrength ("Wave Parallax Strength", Range(0.0, 0.1)) = 0.025
        _WaveSpeed ("Wave Speed", Range(0.0, 5.0)) = 1.0
        _WaveAngle ("Wave Angle (cos factor)", Range(0.5, 1.5)) = 0.841471

        [Header(Distortion Settings)]
        _DistortionSpeed1 ("Distortion Speed 1", Range(0.0, 1.0)) = 0.07
        _DistortionSpeed2 ("Distortion Speed 2", Range(0.0, 2.0)) = 0.5
        _DistortionStrength1 ("Distortion Strength 1", Range(0.0, 0.5)) = 0.15
        _DistortionStrength2 ("Distortion Strength 2", Range(0.0, 0.5)) = 0.05
        _DistortionScale2 ("Distortion Scale 2", Range(0.5, 3.0)) = 1.3

        [Header(Animation)]
        [Toggle] _EnableAnimation ("Enable Animation", Float) = 1.0
        _TimeScale ("Time Scale", Range(0.0, 5.0)) = 1.0

        [Header(Camera Direction)]
        _CamDir ("Camera Direction (XYZ)", Vector) = (0.0, 1.0, 0.0, 0.0)
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            // --- Properties ---
            fixed4 _WaterColor;
            fixed4 _WaterColor2;
            fixed4 _FoamColor;

            float _TextureScale;
            float4 _UVScale;
            float4 _UVOffset;
            float _UVRotation;

            float _EnableWaves;
            float _WaveParallaxStrength;
            float _WaveSpeed;
            float _WaveAngle;

            float _DistortionSpeed1;
            float _DistortionSpeed2;
            float _DistortionStrength1;
            float _DistortionStrength2;
            float _DistortionScale2;

            float _EnableAnimation;
            float _TimeScale;

            float4 _CamDir;

            // --- Constants ---
            #define M_2PI 6.283185307
            #define M_6PI 18.84955592

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                // Map screen position similarly to fragCoord / 32.0 in GLSL
                // We use the clip-space position to reconstruct a screen-like UV
                float2 screenUV = ComputeScreenPos(o.pos).xy / ComputeScreenPos(o.pos).w;
                // screenUV in [0,1]; scale to pixel-like coords then divide by TextureScale
                // We'll pass raw uv from vertex and handle scaling in frag
                o.uv = v.uv;
                return o;
            }

            // --- UV Rotation helper ---
            float2 rotateUV(float2 uv, float angleDeg)
            {
                float angle = radians(angleDeg);
                float s = sin(angle);
                float c = cos(angle);
                float2 center = float2(0.5, 0.5);
                uv -= center;
                float2 rotated = float2(c * uv.x - s * uv.y, s * uv.x + c * uv.y);
                return rotated + center;
            }

            // --- Circle SDF for foam pattern ---
            float circ(float2 pos, float2 c, float s)
            {
                c = abs(pos - c);
                c = min(c, 1.0 - c);
                return smoothstep(0.0, 0.002, sqrt(s) - sqrt(dot(c, c))) * -1.0;
            }

            // --- Foam/water layer pattern ---
            float waterlayer(float2 uv)
            {
                uv = fmod(uv, 1.0);
                // fmod can return negatives in HLSL for negative inputs
                uv = uv - floor(uv);

                float ret = 1.0;
                ret += circ(uv, float2(0.37378, 0.277169), 0.0268181);
                ret += circ(uv, float2(0.0317477, 0.540372), 0.0193742);
                ret += circ(uv, float2(0.430044, 0.882218), 0.0232337);
                ret += circ(uv, float2(0.641033, 0.695106), 0.0117864);
                ret += circ(uv, float2(0.0146398, 0.0791346), 0.0299458);
                ret += circ(uv, float2(0.43871, 0.394445), 0.0289087);
                ret += circ(uv, float2(0.909446, 0.878141), 0.028466);
                ret += circ(uv, float2(0.310149, 0.686637), 0.0128496);
                ret += circ(uv, float2(0.928617, 0.195986), 0.0152041);
                ret += circ(uv, float2(0.0438506, 0.868153), 0.0268601);
                ret += circ(uv, float2(0.308619, 0.194937), 0.00806102);
                ret += circ(uv, float2(0.349922, 0.449714), 0.00928667);
                ret += circ(uv, float2(0.0449556, 0.953415), 0.023126);
                ret += circ(uv, float2(0.117761, 0.503309), 0.0151272);
                ret += circ(uv, float2(0.563517, 0.244991), 0.0292322);
                ret += circ(uv, float2(0.566936, 0.954457), 0.00981141);
                ret += circ(uv, float2(0.0489944, 0.200931), 0.0178746);
                ret += circ(uv, float2(0.569297, 0.624893), 0.0132408);
                ret += circ(uv, float2(0.298347, 0.710972), 0.0114426);
                ret += circ(uv, float2(0.878141, 0.771279), 0.00322719);
                ret += circ(uv, float2(0.150995, 0.376221), 0.00216157);
                ret += circ(uv, float2(0.119673, 0.541984), 0.0124621);
                ret += circ(uv, float2(0.629598, 0.295629), 0.0198736);
                ret += circ(uv, float2(0.334357, 0.266278), 0.0187145);
                ret += circ(uv, float2(0.918044, 0.968163), 0.0182928);
                ret += circ(uv, float2(0.965445, 0.505026), 0.006348);
                ret += circ(uv, float2(0.514847, 0.865444), 0.00623523);
                ret += circ(uv, float2(0.710575, 0.0415131), 0.00322689);
                ret += circ(uv, float2(0.71403, 0.576945), 0.0215641);
                ret += circ(uv, float2(0.748873, 0.413325), 0.0110795);
                ret += circ(uv, float2(0.0623365, 0.896713), 0.0236203);
                ret += circ(uv, float2(0.980482, 0.473849), 0.00573439);
                ret += circ(uv, float2(0.647463, 0.654349), 0.0188713);
                ret += circ(uv, float2(0.651406, 0.981297), 0.00710875);
                ret += circ(uv, float2(0.428928, 0.382426), 0.0298806);
                ret += circ(uv, float2(0.811545, 0.62568), 0.00265539);
                ret += circ(uv, float2(0.400787, 0.74162), 0.00486609);
                ret += circ(uv, float2(0.331283, 0.418536), 0.00598028);
                ret += circ(uv, float2(0.894762, 0.0657997), 0.00760375);
                ret += circ(uv, float2(0.525104, 0.572233), 0.0141796);
                ret += circ(uv, float2(0.431526, 0.911372), 0.0213234);
                ret += circ(uv, float2(0.658212, 0.910553), 0.000741023);
                ret += circ(uv, float2(0.514523, 0.243263), 0.0270685);
                ret += circ(uv, float2(0.0249494, 0.252872), 0.00876653);
                ret += circ(uv, float2(0.502214, 0.47269), 0.0234534);
                ret += circ(uv, float2(0.693271, 0.431469), 0.0246533);
                ret += circ(uv, float2(0.415, 0.884418), 0.0271696);
                ret += circ(uv, float2(0.149073, 0.41204), 0.00497198);
                ret += circ(uv, float2(0.533816, 0.897634), 0.00650833);
                ret += circ(uv, float2(0.0409132, 0.83406), 0.0191398);
                ret += circ(uv, float2(0.638585, 0.646019), 0.0206129);
                ret += circ(uv, float2(0.660342, 0.966541), 0.0053511);
                ret += circ(uv, float2(0.513783, 0.142233), 0.00471653);
                ret += circ(uv, float2(0.124305, 0.644263), 0.00116724);
                ret += circ(uv, float2(0.99871, 0.583864), 0.0107329);
                ret += circ(uv, float2(0.894879, 0.233289), 0.00667092);
                ret += circ(uv, float2(0.246286, 0.682766), 0.00411623);
                ret += circ(uv, float2(0.0761895, 0.16327), 0.0145935);
                ret += circ(uv, float2(0.949386, 0.802936), 0.0100873);
                ret += circ(uv, float2(0.480122, 0.196554), 0.0110185);
                ret += circ(uv, float2(0.896854, 0.803707), 0.013969);
                ret += circ(uv, float2(0.292865, 0.762973), 0.00566413);
                ret += circ(uv, float2(0.0995585, 0.117457), 0.00869407);
                ret += circ(uv, float2(0.377713, 0.00335442), 0.0063147);
                ret += circ(uv, float2(0.506365, 0.531118), 0.0144016);
                ret += circ(uv, float2(0.408806, 0.894771), 0.0243923);
                ret += circ(uv, float2(0.143579, 0.85138), 0.00418529);
                ret += circ(uv, float2(0.0902811, 0.181775), 0.0108896);
                ret += circ(uv, float2(0.780695, 0.394644), 0.00475475);
                ret += circ(uv, float2(0.298036, 0.625531), 0.00325285);
                ret += circ(uv, float2(0.218423, 0.714537), 0.00157212);
                ret += circ(uv, float2(0.658836, 0.159556), 0.00225897);
                ret += circ(uv, float2(0.987324, 0.146545), 0.0288391);
                ret += circ(uv, float2(0.222646, 0.251694), 0.00092276);
                ret += circ(uv, float2(0.159826, 0.528063), 0.00605293);
                return max(ret, 0.0);
            }

            // --- Main water function ---
            fixed3 water(float2 uv, float3 cdir, float iTime)
            {
                uv *= _UVScale.xy;

                float2 a = float2(0, 0);
                if (_EnableWaves > 0.5)
                {
                    // Parallax offset from camera direction
                    a = _WaveParallaxStrength * cdir.xz / cdir.y;
                    float h = sin(uv.x + iTime * _WaveSpeed);
                    uv += a * h;
                    float sinA = sin(_WaveAngle);
                    float cosA = cos(_WaveAngle);
                    h = sin(_WaveAngle * uv.x - cosA * uv.y + iTime * _WaveSpeed);
                    uv += a * h;
                }

                // Distortion
                float d1 = fmod(uv.x + uv.y, M_2PI);
                float d2 = fmod((uv.x + uv.y + 0.25) * _DistortionScale2, M_6PI);
                d1 = iTime * _DistortionSpeed1 + d1;
                d2 = iTime * _DistortionSpeed2 + d2;
                float2 dist = float2(
                    sin(d1) * _DistortionStrength1 + sin(d2) * _DistortionStrength2,
                    cos(d1) * _DistortionStrength1 + cos(d2) * _DistortionStrength2
                );

                fixed3 ret = lerp(_WaterColor.rgb, _WaterColor2.rgb, waterlayer(uv + dist.xy));
                ret = lerp(ret, _FoamColor.rgb, waterlayer(float2(1.0, 1.0) - uv - dist.yx));
                return ret;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // Reconstruct a fragCoord-like value from UV * TextureScale
                float2 fragCoord = i.uv * _TextureScale;

                // Apply UV offset and rotation
                float2 uv = fragCoord / _TextureScale;
                uv = rotateUV(uv, _UVRotation);
                uv += _UVOffset.xy;
                uv *= _TextureScale; // re-scale back to fragCoord space

                // Time control
                float iTime = _EnableAnimation > 0.5 ? _Time.y * _TimeScale : 0.0;

                float3 cdir = normalize(_CamDir.xyz);
                // Safety: avoid division by zero in parallax
                if (abs(cdir.y) < 0.001) cdir.y = 0.001;

                fixed3 col = water(uv / _TextureScale, cdir, iTime);

                return fixed4(col, 1.0);
            }

            ENDCG
        }
    }

    FallBack "Diffuse"
}
