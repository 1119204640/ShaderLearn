Shader "OrbitalCircuit/Pulse"
{
    Properties
    {
        [HDR] _Tint ("Glow Color", Color) = (0.2, 1, 0.75, 1)
        _Speed ("Pulse Speed", Float) = 2
        _Activity ("Activity", Range(0, 1)) = 1
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent" }

        Pass
        {
            Tags { "LightMode" = "SRPDefaultUnlit" }
            Blend SrcAlpha One
            ZWrite Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Tint;
                float _Speed;
                float _Activity;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 centeredUV = input.uv * 2.0 - 1.0;
                float radius = length(centeredUV);
                float phase = _Time.y * _Speed;
                float angle = atan2(centeredUV.y, centeredUV.x);
                float pixelWidth = max(fwidth(radius), 0.003);

                float ring = 1.0 - smoothstep(0.018, 0.018 + pixelWidth, abs(radius - 0.62));
                float sweptRadius = 0.44 + 0.1 * sin(phase);
                float pulse = 1.0 - smoothstep(0.0, 0.06, abs(radius - sweptRadius));
                float ticks = smoothstep(0.48, 0.84, cos(angle * 12.0 - phase));
                ticks *= 1.0 - smoothstep(0.012, 0.045, abs(radius - 0.79));
                float halo = 1.0 - smoothstep(0.03, 0.21, abs(radius - 0.62));
                float opacity = ring * 0.82 + halo * 0.17 + ticks * 0.52 + pulse * _Activity * 0.45;
                return half4(_Tint.rgb, saturate(opacity) * _Tint.a);
            }
            ENDHLSL
        }
    }
}
