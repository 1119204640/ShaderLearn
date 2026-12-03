Shader "OrbitalCircuit/Grid"
{
    Properties
    {
        _BaseColor ("Board Color", Color) = (0.02, 0.05, 0.09, 1)
        _LineColor ("Grid Color", Color) = (0.1, 0.28, 0.37, 1)
        _Spacing ("Grid Spacing", Float) = 1
        _Width ("Line Width", Range(0.002, 0.12)) = 0.025
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _LineColor;
                float _Spacing;
                float _Width;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 positionXZ : TEXCOORD0;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(positionWS);
                output.positionXZ = positionWS.xz;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 grid = input.positionXZ / max(_Spacing, 0.001);
                float2 distanceToLine = abs(frac(grid + 0.5) - 0.5);
                float2 pixelWidth = max(fwidth(grid), 0.001);
                float2 lineCoverage = 1.0 - smoothstep(_Width, _Width + pixelWidth, distanceToLine);
                float laneFade = 1.0 - saturate(length(grid * float2(0.065, 0.11)));
                half3 board = _BaseColor.rgb * (0.88 + 0.25 * laneFade);
                return half4(lerp(board, _LineColor.rgb, max(lineCoverage.x, lineCoverage.y)), 1.0);
            }
            ENDHLSL
        }
    }
}
