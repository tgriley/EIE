// Everything in the 3D world: walls, floor, ceiling and billboards. Brightness
// falls to black at _FogEnd (the player's sight range), and nearby surfaces
// pick up a warm torch tint. Working in view depth, not distance, keeps the
// fog flat across the screen.
Shader "FindTheExit/TorchLit"
{
    Properties
    {
        [MainTexture] _BaseMap ("Texture", 2D) = "white" {}
        _WarmTint ("Torch tint", Vector) = (0, 0, 0, 0)
        _SideShade ("Brightness of north and south faces", Range(0, 1)) = 1
        _Cutoff ("Alpha cutoff", Range(0, 1)) = 0
        [Enum(UnityEngine.Rendering.CompareFunction)] _StencilComp ("Stencil test against countdown", Float) = 8
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "TransparentCutout" "Queue" = "AlphaTest" }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }

            Stencil
            {
                Ref 1
                Comp [_StencilComp]
            }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                float4 _WarmTint;
                float _SideShade;
                float _Cutoff;
                float _StencilComp;
            CBUFFER_END

            float _FogEnd;

            static const float FogStart = 1.5;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv         : TEXCOORD0;
                float  shade      : TEXCOORD1;
                float  depth      : TEXCOORD2;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(positionWS);
                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
                output.shade = abs(input.normalOS.z) > 0.5 ? _SideShade : 1.0;
                output.depth = -TransformWorldToView(positionWS).z;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float4 color = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv);
                clip(color.a - _Cutoff);

                float fog = saturate(1.0 - (input.depth - FogStart) / (_FogEnd - FogStart));
                float warmth = clamp(0.3 - input.depth * 0.04, 0.0, 0.3);
                return half4(saturate(color.rgb * fog * input.shade + warmth * _WarmTint.rgb), 1.0);
            }
            ENDHLSL
        }
    }
}
