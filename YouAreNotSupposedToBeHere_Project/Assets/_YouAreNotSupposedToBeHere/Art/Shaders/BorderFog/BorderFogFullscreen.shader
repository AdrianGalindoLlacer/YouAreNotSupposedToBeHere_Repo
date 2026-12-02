Shader "Custom/URP/Border Fog Fullscreen"
{
    Properties
    {
        [Header(Color)]
        _EdgeColor            ("Edge Color", Color) = (0.62, 0.86, 0.87, 1)
        _FarColor             ("Far Color", Color) = (0.58, 0.65, 0.72, 1)
        _ColorGradientLength  ("Color Gradient Length", Float) = 8
        _MaxOpacity           ("Max Opacity", Range(0, 1)) = 1

        [Header(Edge)]
        _FadeLength           ("Fade Length", Float) = 5
        _EdgeOffset           ("Edge Offset", Float) = 0
        _EdgeNoiseStrength    ("Edge Noise Strength", Float) = 1.2
        _EdgeNoiseScale       ("Edge Noise Scale", Float) = 0.18

        [Header(Wisps)]
        _WispStrength         ("Wisp Strength", Range(0, 1)) = 0.35
        _WispScale            ("Wisp Scale", Float) = 0.55
        _WispContrast         ("Wisp Contrast", Range(0.5, 4)) = 1.5

        [Header(Noise)]
        [Toggle(_NOISE_TEXTURE)] _UseNoiseTexture ("Use Noise Texture", Float) = 0
        [NoScaleOffset] _NoiseTex ("Noise Texture", 2D) = "gray" {}
        _NoiseTextureTiling   ("Noise Texture Tiling", Float) = 0.25

        [Header(Animation)]
        _WindDirection        ("Wind Direction (XZ)", Vector) = (1, 0.3, 0, 0)
        _NoiseSpeed           ("Noise Speed", Float) = 0.35

        [Header(Height Fade)]
        [Toggle(_HEIGHT_FADE)] _UseHeightFade ("Use Height Fade", Float) = 0
        _HeightFadeStart      ("Height Fade Start", Float) = 2
        _HeightFadeEnd        ("Height Fade End", Float) = 6
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        ZWrite Off
        ZTest Always
        Cull Off
        Blend Off

        Pass
        {
            Name "BorderFogFullscreen"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment BorderFogFrag
            #pragma shader_feature_local _NOISE_TEXTURE
            #pragma shader_feature_local _HEIGHT_FADE

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            float4 _BorderFogCenter;
            float4 _BorderFogShape;

            TEXTURE2D(_NoiseTex);
            SAMPLER(sampler_NoiseTex);

            CBUFFER_START(UnityPerMaterial)
                half4  _EdgeColor;
                half4  _FarColor;
                float  _ColorGradientLength;
                half   _MaxOpacity;
                float  _FadeLength;
                float  _EdgeOffset;
                float  _EdgeNoiseStrength;
                float  _EdgeNoiseScale;
                float  _WispStrength;
                float  _WispScale;
                float  _WispContrast;
                float  _UseNoiseTexture;
                float  _NoiseTextureTiling;
                float4 _WindDirection;
                float  _NoiseSpeed;
                float  _UseHeightFade;
                float  _HeightFadeStart;
                float  _HeightFadeEnd;
            CBUFFER_END

            float Hash12(float2 p)
            {
                float3 p3 = frac(float3(p.xyx) * 0.1031);
                p3 += dot(p3, p3.yzx + 33.33);
                return frac((p3.x + p3.y) * p3.z);
            }

            float ValueNoise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                float2 u = f * f * (3.0 - 2.0 * f);
                float a = Hash12(i);
                float b = Hash12(i + float2(1.0, 0.0));
                float c = Hash12(i + float2(0.0, 1.0));
                float d = Hash12(i + float2(1.0, 1.0));
                return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y);
            }

            float Fbm(float2 p)
            {
                const float2x2 rot = float2x2(0.8, -0.6, 0.6, 0.8);
                float v = 0.0;
                float a = 0.5;
                [unroll]
                for (int i = 0; i < 4; i++)
                {
                    v += a * ValueNoise(p);
                    p = mul(rot, p) * 2.03 + 17.17;
                    a *= 0.5;
                }
                return v / 0.9375;
            }

            float SampleNoise(float2 p)
            {
            #if defined(_NOISE_TEXTURE)
                return SAMPLE_TEXTURE2D(_NoiseTex, sampler_NoiseTex, p * _NoiseTextureTiling).r;
            #else
                return Fbm(p);
            #endif
            }

            float SdRoundBox(float2 p, float2 halfSize, float r)
            {
                r = clamp(r, 0.0, min(halfSize.x, halfSize.y));
                float2 q = abs(p) - halfSize + r;
                return length(max(q, 0.0)) + min(max(q.x, q.y), 0.0) - r;
            }

            half4 BorderFogFrag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 uv = input.texcoord;
                half4 sceneColor = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv);

                if (_BorderFogShape.w < 0.5)
                    return sceneColor;

                float rawDepth = SampleSceneDepth(uv);
            #if !UNITY_REVERSED_Z
                rawDepth = lerp(UNITY_NEAR_CLIP_VALUE, 1.0, rawDepth);
            #endif
                float3 positionWS = ComputeWorldSpacePosition(uv, rawDepth, UNITY_MATRIX_I_VP);

                float2 offset = positionWS.xz - _BorderFogCenter.xy;
                float c = _BorderFogCenter.z;
                float s = _BorderFogCenter.w;
                float2 local = float2(offset.x * c - offset.y * s, offset.x * s + offset.y * c);

                float2 halfSize = max(_BorderFogShape.xy, 0.001);
                float dist = SdRoundBox(local, halfSize, _BorderFogShape.z) - _EdgeOffset;

                float2 wind = _WindDirection.xy;
                float windLength = length(wind);
                wind = windLength > 1e-4 ? wind / windLength : float2(1.0, 0.0);
                float t = _Time.y * _NoiseSpeed;

                float edgeNoise = SampleNoise(positionWS.xz * _EdgeNoiseScale + wind * t * 0.5);
                dist += (edgeNoise - 0.5) * 2.0 * _EdgeNoiseStrength;

                float2 windPerp = float2(-wind.y, wind.x);
                float wisp = SampleNoise(positionWS.xz * _WispScale - (wind + windPerp * 0.35) * t * 1.6 + 41.3);
                wisp = saturate((wisp - 0.5) * _WispContrast + 0.5);

                float fade = max(_FadeLength, 1e-3);
                float k = dist / fade + (wisp - 0.5) * 2.0 * _WispStrength;
                float fog = smoothstep(0.0, 1.0, saturate(k));

            #if defined(_HEIGHT_FADE)
                float heightFactor = saturate((positionWS.y - _HeightFadeStart) / max(_HeightFadeEnd - _HeightFadeStart, 1e-3));
                bool isBackground = rawDepth == UNITY_RAW_FAR_CLIP_VALUE;
                fog *= isBackground ? 1.0 : (1.0 - heightFactor);
            #endif

                float colorFactor = saturate(max(dist, 0.0) / max(_ColorGradientLength, 1e-3));
                half3 fogColor = lerp(_EdgeColor.rgb, _FarColor.rgb, colorFactor);

                half3 result = lerp(sceneColor.rgb, fogColor, fog * _MaxOpacity);
                return half4(result, sceneColor.a);
            }
            ENDHLSL
        }
    }

    FallBack Off
}
