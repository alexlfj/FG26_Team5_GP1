Shader "Custom/MythicalGold"
{
    Properties
    {
        [HDR] _BaseColor ("Base Gold", Color) = (1, 0.7, 0.15, 1)
        [HDR] _GlowColor ("Glow Color", Color) = (2.5, 1.6, 0.4, 1)

        _Gloss ("Shininess", Range(4, 256)) = 64

        _RimPower ("Rim Sharpness", Range(0.5, 8)) = 3
        _RimIntensity ("Rim Intensity", Range(0, 5)) = 1.5

        _PulseSpeed ("Pulse Speed", Range(0, 10)) = 2
        _PulseAmount ("Pulse Amount", Range(0, 1)) = 0.35

        _ShimmerScale ("Shimmer Scale", Range(1, 50)) = 12
        _ShimmerSpeed ("Shimmer Speed", Range(0, 5)) = 0.6
        _ShimmerIntensity ("Shimmer Intensity", Range(0, 5)) = 2
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _GlowColor;
                float _Gloss;
                float _RimPower;
                float _RimIntensity;
                float _PulseSpeed;
                float _PulseAmount;
                float _ShimmerScale;
                float _ShimmerSpeed;
                float _ShimmerIntensity;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 positionWS  : TEXCOORD0;
                float3 normalWS    : TEXCOORD1;
            };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionWS  = TransformObjectToWorld(IN.positionOS.xyz);
                OUT.positionHCS = TransformWorldToHClip(OUT.positionWS);
                OUT.normalWS    = TransformObjectToWorldNormal(IN.normalOS);
                return OUT;
            }

            // --- Simple 3D value noise, used for the sparkle effect ---
            float hash(float3 p)
            {
                return frac(sin(dot(p, float3(12.9898, 78.233, 45.164))) * 43758.5453);
            }

            float noise3D(float3 p)
            {
                float3 i = floor(p);
                float3 f = frac(p);
                f = f * f * (3.0 - 2.0 * f); // smooth interpolation

                float n000 = hash(i);
                float n100 = hash(i + float3(1, 0, 0));
                float n010 = hash(i + float3(0, 1, 0));
                float n110 = hash(i + float3(1, 1, 0));
                float n001 = hash(i + float3(0, 0, 1));
                float n101 = hash(i + float3(1, 0, 1));
                float n011 = hash(i + float3(0, 1, 1));
                float n111 = hash(i + float3(1, 1, 1));

                return lerp(lerp(lerp(n000, n100, f.x), lerp(n010, n110, f.x), f.y),
                            lerp(lerp(n001, n101, f.x), lerp(n011, n111, f.x), f.y), f.z);
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float3 N = normalize(IN.normalWS);
                float3 V = normalize(GetWorldSpaceViewDir(IN.positionWS));

                Light mainLight = GetMainLight();
                float3 L = mainLight.direction;

                // 1) Base gold with simple lighting
                float ndotl = saturate(dot(N, L));
                half3 col = _BaseColor.rgb * (0.35 + 0.65 * ndotl) * mainLight.color;

                // 2) Metallic highlight (Blinn-Phong)
                float3 H = normalize(L + V);
                float spec = pow(saturate(dot(N, H)), _Gloss);
                col += spec * _GlowColor.rgb;

                // 3) Pulsing rim glow (strongest at the edges of the object)
                float fresnel = pow(1.0 - saturate(dot(N, V)), _RimPower);
                float pulse = 1.0 + sin(_Time.y * _PulseSpeed) * _PulseAmount;
                col += fresnel * _RimIntensity * pulse * _GlowColor.rgb;

                // 4) Drifting sparkles
                float3 drift = float3(0, _Time.y * _ShimmerSpeed, 0);
                float n = noise3D(IN.positionWS * _ShimmerScale + drift);
                float sparkle = pow(n, 6.0) * _ShimmerIntensity;
                col += sparkle * _GlowColor.rgb;

                return half4(col, 1);
            }
            ENDHLSL
        }
    }
}