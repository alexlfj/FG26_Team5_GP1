Shader "Custom/MythicalGoldTransparent"
{
    Properties
    {
        // --- Textures ---
        [MainTexture] _BaseMap ("Base Color Texture", 2D) = "white" {}
        [Normal] _BumpMap ("Normal Map", 2D) = "bump" {}
        _BumpScale ("Normal Strength", Range(0, 2)) = 1

        // --- Colors ---
        [HDR] _BaseColor ("Gold Tint", Color) = (1, 0.7, 0.15, 1)
        [HDR] _GlowColor ("Glow Color", Color) = (2.5, 1.6, 0.4, 1)

        _GoldAmount ("Gold Tint (0 = only texture)", Range(0, 1)) = 0.5
        _Opacity ("Body Opacity", Range(0, 1)) = 0.45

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
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }

            Blend One OneMinusSrcAlpha
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_BaseMap);  SAMPLER(sampler_BaseMap);
            TEXTURE2D(_BumpMap);  SAMPLER(sampler_BumpMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                float4 _BumpMap_ST;
                float _BumpScale;
                half4 _BaseColor;
                half4 _GlowColor;
                float _GoldAmount;
                float _Opacity;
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
                float4 tangentOS  : TANGENT;   // NEW: needed for the normal map
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 positionWS  : TEXCOORD0;
                float3 normalWS    : TEXCOORD1;
                float4 tangentWS   : TEXCOORD2; // NEW: xyz = tangent, w = bitangent sign
                float2 uv          : TEXCOORD3;
            };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionWS  = TransformObjectToWorld(IN.positionOS.xyz);
                OUT.positionHCS = TransformWorldToHClip(OUT.positionWS);

                // Normal + tangent in world space (used to build the TBN matrix)
                VertexNormalInputs nrm = GetVertexNormalInputs(IN.normalOS, IN.tangentOS);
                OUT.normalWS  = nrm.normalWS;
                OUT.tangentWS = float4(nrm.tangentWS, IN.tangentOS.w * GetOddNegativeScale());

                OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);
                return OUT;
            }

            float hash(float3 p)
            {
                return frac(sin(dot(p, float3(12.9898, 78.233, 45.164))) * 43758.5453);
            }

            float noise3D(float3 p)
            {
                float3 i = floor(p);
                float3 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);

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
                // --- Normal map: turn the texture into a world-space normal ---
                float3 normalWS    = normalize(IN.normalWS);
                float3 tangentWS   = normalize(IN.tangentWS.xyz);
                float3 bitangentWS = cross(normalWS, tangentWS) * IN.tangentWS.w;

                half3 normalTS = UnpackNormalScale(
                    SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, IN.uv), _BumpScale);

                float3 N = normalize(mul(normalTS, float3x3(tangentWS, bitangentWS, normalWS)));
                float3 V = normalize(GetWorldSpaceViewDir(IN.positionWS));

                Light mainLight = GetMainLight();
                float3 L = mainLight.direction;

                // 1) Base color texture, tinted with gold
                half3 tex = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv).rgb;
                half3 body = lerp(tex, tex * _BaseColor.rgb * 2.0, _GoldAmount);

                float ndotl = saturate(dot(N, L));
                body *= (0.35 + 0.65 * ndotl) * mainLight.color;

                // 2) Metallic highlight (uses the normal map)
                float3 H = normalize(L + V);
                float spec = pow(saturate(dot(N, H)), _Gloss);
                half3 glow = spec * _GlowColor.rgb;

                // 3) Pulsing rim glow (uses the normal map)
                float fresnel = pow(1.0 - saturate(dot(N, V)), _RimPower);
                float pulse = 1.0 + sin(_Time.y * _PulseSpeed) * _PulseAmount;
                glow += fresnel * _RimIntensity * pulse * _GlowColor.rgb;

                // 4) Drifting sparkles
                float3 drift = float3(0, _Time.y * _ShimmerSpeed, 0);
                float n = noise3D(IN.positionWS * _ShimmerScale + drift);
                float sparkle = pow(n, 6.0) * _ShimmerIntensity;
                glow += sparkle * _GlowColor.rgb;

                // 5) Transparency
                float alpha = saturate(_Opacity + fresnel * 0.5 + spec + sparkle * 0.3);

                half3 finalColor = body * alpha + glow;
                return half4(finalColor, alpha);
            }
            ENDHLSL
        }
    }
}