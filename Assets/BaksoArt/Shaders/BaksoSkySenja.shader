Shader "Bakso/SkySenja"
{
    Properties
    {
        _Zenith ("Zenith", Color) = (0.16, 0.10, 0.42, 1)
        _Mid ("Mid", Color) = (0.62, 0.22, 0.48, 1)
        _Horizon ("Horizon", Color) = (1.0, 0.52, 0.26, 1)
        _Ground ("Ground", Color) = (0.12, 0.08, 0.16, 1)
        _SunColor ("Sun Color", Color) = (1.0, 0.82, 0.55, 1)
        _SunDir ("Sun Dir", Vector) = (0.50, 0.21, -0.84, 0)
        _SunSize ("Sun Size", Range(0.001, 0.3)) = 0.035
        _GlowPower ("Glow Power", Float) = 8
        _GlowIntensity ("Glow Intensity", Float) = 1.2
        _MidStart ("Mid Start", Float) = 0.04
        _ZenithStart ("Zenith Start", Float) = 0.22
        _ZenithEnd ("Zenith End", Float) = 0.85
        _Exposure ("Exposure", Float) = 1
    }

    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" "RenderPipeline" = "UniversalPipeline" }
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Zenith;
                half4 _Mid;
                half4 _Horizon;
                half4 _Ground;
                half4 _SunColor;
                float4 _SunDir;
                float _SunSize;
                float _GlowPower;
                float _GlowIntensity;
                float _MidStart;
                float _ZenithStart;
                float _ZenithEnd;
                float _Exposure;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 dir : TEXCOORD0;
            };

            Varyings vert(Attributes input)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                o.dir = input.positionOS.xyz;
                return o;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float3 d = normalize(input.dir);
                float h = d.y;
                float3 sunDir = normalize(_SunDir.xyz);

                // azimuth closeness to the sun (horizontally)
                float2 dh = normalize(d.xz + 1e-5);
                float2 sh = normalize(sunDir.xz + 1e-5);
                float az = dot(dh, sh) * 0.5 + 0.5;

                // vertical gradient: horizon -> mid -> zenith
                half3 sky = lerp(_Horizon.rgb, _Mid.rgb, smoothstep(_MidStart, _ZenithStart, h));
                sky = lerp(sky, _Zenith.rgb, smoothstep(_ZenithStart, _ZenithEnd, h));

                // warm sunset band near horizon, strongest toward the sun
                half band = pow(az, 3.0) * (1.0 - smoothstep(0.0, 0.38, h));
                sky = lerp(sky, _Horizon.rgb * 1.35, band * 0.65);

                // opposite side of the sky is cooler / pinker
                sky = lerp(sky, _Mid.rgb, (1.0 - az) * (1.0 - smoothstep(0.0, 0.5, h)) * 0.25);

                // below horizon fades to ground
                sky = lerp(_Ground.rgb, sky, smoothstep(-0.10, 0.015, h));

                // sun halo + disk
                float sd = saturate(dot(d, sunDir));
                float glow = pow(sd, _GlowPower) * _GlowIntensity;
                float wide = pow(sd, 2.0) * 0.22 * _GlowIntensity * saturate(1.0 - h * 1.2);
                float disk = smoothstep(1.0 - _SunSize, 1.0 - _SunSize * 0.55, sd);

                half3 col = sky + _SunColor.rgb * (glow + wide) + _SunColor.rgb * disk * 6.0;
                col *= _Exposure;
                return half4(col, 1);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
