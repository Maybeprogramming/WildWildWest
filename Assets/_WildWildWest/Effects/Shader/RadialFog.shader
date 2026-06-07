Shader "WildWildWest/Effects/Fog/RadialFog"
{
    Properties
    {
        [Header(Radial Gradient)]
        _Center         ("Arena Center (XZ used, Y optional)", Vector) = (0, 0, 0, 0)
        _RadiusStart    ("Radius Start (no fog inside)",       Float)  = 10
        _Step1Offset    ("Step 1 Offset (alpha 0.3 to 0.6)",   Float)  = 5
        _Step2Offset    ("Step 2 Offset (alpha 0.6 to 1.0)",   Float)  = 5

        [Header(Appearance)]
        [HDR] _FogColor ("Fog Color (HDR)",      Color)        = (1, 1, 1, 1)
        _AmbientColor   ("Ambient Color",        Color)        = (0.25, 0.25, 0.32, 1)
        _AlphaFactor    ("Alpha Factor",         Range(0, 1))  = 1
        _FogDensity     ("Fog Density Multiplier", Range(0, 5)) = 1

        [Header(Lighting)]
        [Toggle] _UseMainLight ("Use Main Light Scattering", Float) = 1
        _ScatterStrength ("Forward Scatter Strength", Range(0, 5))  = 1.5
        _ScatterPower    ("Forward Scatter Power",    Range(1, 32)) = 8
    }

    SubShader
    {
        Tags
        {
            "RenderType"      = "Transparent"
            "Queue"           = "Transparent"
            "RenderPipeline"  = "UniversalPipeline"
            "IgnoreProjector" = "True"
        }

        Pass
        {
            Name "RadialFogForward"
            Tags { "LightMode" = "UniversalForward" }

            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest LEqual
            Cull Front

            HLSLPROGRAM
            #pragma vertex   vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            // Stage alpha thresholds (3-stage transparency ramp)
            static const half ARENAFOG_STAGE1_ALPHA = 0.3h;
            static const half ARENAFOG_STAGE2_ALPHA = 0.6h;
            static const half ARENAFOG_STAGE3_ALPHA = 1.0h;

            // Math guards
            #define ARENAFOG_EPSILON 1e-4h

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _Center;
                float  _RadiusStart;
                float  _Step1Offset;
                float  _Step2Offset;
                float4 _FogColor;
                float4 _AmbientColor;
                float  _AlphaFactor;
                float  _FogDensity;
                float  _UseMainLight;
                float  _ScatterStrength;
                float  _ScatterPower;
            CBUFFER_END

            // Compute alpha for the 3-stage radial fog.
            // dist = XZ distance from the fragment to _Center.
            half ComputeRadialAlpha(float dist, float b1, float b2, float b3)
            {
                half alpha = (half)0.0h;

                if (dist <= b1)
                {
                    alpha = (half)0.0h;
                }
                else if (dist <= b2)
                {
                    half t = (half)saturate((dist - b1) / max(b2 - b1, ARENAFOG_EPSILON));
                    alpha = lerp(ARENAFOG_STAGE1_ALPHA, ARENAFOG_STAGE2_ALPHA, t);
                }
                else if (dist <= b3)
                {
                    half t = (half)saturate((dist - b2) / max(b3 - b2, ARENAFOG_EPSILON));
                    alpha = lerp(ARENAFOG_STAGE2_ALPHA, ARENAFOG_STAGE3_ALPHA, t);
                }
                else
                {
                    alpha = ARENAFOG_STAGE3_ALPHA;
                }

                return alpha;
            }

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                VertexPositionInputs positionInputs = GetVertexPositionInputs(IN.positionOS.xyz);
                OUT.positionCS = positionInputs.positionCS;
                OUT.positionWS = positionInputs.positionWS;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                // XZ-plane distance from this fragment to arena center
                float2 toCenter = IN.positionWS.xz - _Center.xz;
                float  dist     = length(toCenter);

                // Stage boundaries
                float b1 = _RadiusStart;
                float b2 = b1 + _Step1Offset;
                float b3 = b2 + _Step2Offset;

                // Compute alpha (3-stage ramp) and apply user multipliers
                half alpha = ComputeRadialAlpha(dist, b1, b2, b3);
                alpha      = saturate(alpha * (half)_AlphaFactor * (half)_FogDensity);

                // Skip fully transparent fragments to save fillrate
                if (alpha < 0.001h) discard;

                // Sphere normal (radial from arena center) for fog lighting
                float3 sphereNormal = normalize(IN.positionWS - _Center.xyz);

                // Main directional light
                Light mainLight = GetMainLight();

                // Lambert diffuse + ambient base color
                half  NdotL       = saturate(dot(sphereNormal, mainLight.direction));
                half3 baseLit     = _FogColor.rgb * (mainLight.color * NdotL + _AmbientColor.rgb);

                // Forward scattering: bright glow when looking through fog towards the light
                half3 finalColor  = baseLit;

                if (_UseMainLight > 0.5h)
                {
                    float3 viewDir   = normalize(IN.positionWS - _WorldSpaceCameraPos);
                    half   forward   = saturate(dot(-viewDir, mainLight.direction));
                    forward          = pow(forward, (half)_ScatterPower);
                    half3 scatter    = mainLight.color * forward * (half)_ScatterStrength;
                    finalColor      += scatter * alpha;
                }

                return half4(finalColor, alpha);
            }
            ENDHLSL
        }
    }
    FallBack "Universal Render Pipeline/Unlit"
}
