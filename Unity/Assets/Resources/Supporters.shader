Shader "Polo/Supporters"
{
    Properties { _Cheer("Arm lift", Range(0,1)) = 0 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Cheer;
            CBUFFER_END
            struct Input
            {
                float3 position : POSITION;
                float3 normal : NORMAL;
                float3 lift : TEXCOORD1;
                half4 tint : COLOR;
            };
            struct Output { float4 screen : SV_POSITION; half3 tint : COLOR; };
            Output vert(Input v)
            {
                Output o;
                o.screen = TransformObjectToHClip(v.position + v.lift * _Cheer);
                half key = saturate(dot(v.normal,half3(-.53,.77,-.35)));
                half3 color = v.tint.rgb;
                #ifndef UNITY_COLORSPACE_GAMMA
                    color = SRGBToLinear(color);
                #endif
                o.tint=color*(half3(.47,.51,.62)+key*half3(.65,.59,.52));
                return o;
            }
            half4 frag(Output i) : SV_Target { return half4(i.tint,1); }
            ENDHLSL
        }
    }
}
