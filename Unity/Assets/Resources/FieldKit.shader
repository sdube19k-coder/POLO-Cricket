Shader "Polo/FieldKit"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Cull Back
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Input
            {
                float3 position : POSITION;
                float3 normal : NORMAL;
                half4 tint : COLOR;
            };
            struct Output { float4 screen : SV_POSITION; half3 tint : COLOR; };
            Output vert(Input v)
            {
                Output o;
                o.screen = TransformObjectToHClip(v.position);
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
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
    }
}
