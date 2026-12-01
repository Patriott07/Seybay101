Shader "Seybay/Interactable Highlight"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (0.5, 0.5, 0.55, 1)
        _Highlight ("Highlight", Range(0, 1)) = 0
        _RimColor ("Outline Color", Color) = (1, 1, 1, 1)
        _RimPower ("Outline Thickness", Range(0.5, 8)) = 2
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            ZWrite On
            Cull Back

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half _Highlight;
                half4 _RimColor;
                half _RimPower;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float3 viewDirWS : TEXCOORD1;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                VertexPositionInputs position = GetVertexPositionInputs(input.positionOS.xyz);
                output.positionCS = position.positionCS;
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.viewDirWS = _WorldSpaceCameraPos.xyz - position.positionWS;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half3 normalWS = normalize(input.normalWS);
                half3 viewDirWS = normalize(input.viewDirWS);
                half rim = pow(1.0h - saturate(dot(normalWS, viewDirWS)), _RimPower);

                half3 base = lerp(_BaseColor.rgb, half3(0.9h, 0.9h, 0.9h), _Highlight * 0.45h);
                half3 color = lerp(base, _RimColor.rgb, saturate(rim * _Highlight));
                return half4(color, 1);
            }
            ENDHLSL
        }
    }
}
