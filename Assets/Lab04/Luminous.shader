Shader "StudyProject/Luminous"
{
    Properties
    {
        _BaseMap ("Particle mask", 2D) = "white" {}
        _Mode ("Trail", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Blend SrcAlpha One
            Cull Off
            ZWrite Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);
            CBUFFER_START(UnityPerMaterial)
            float _Mode;
            CBUFFER_END
            struct Data { float4 pos : POSITION; half4 color : COLOR; float2 uv : TEXCOORD0; };
            struct Pixel { float4 pos : SV_POSITION; half4 color : COLOR; float2 uv : TEXCOORD0; };
            Pixel vert(Data input)
            {
                Pixel o;
                o.pos = TransformObjectToHClip(input.pos.xyz);
                o.color = input.color;
                o.uv = input.uv;
                return o;
            }
            half4 frag(Pixel i) : SV_Target
            {
                // Grayscale masks have a black background. Use intensity as opacity.
                float a = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).r;
                #if !defined(UNITY_COLORSPACE_GAMMA)
                    a = sqrt(saturate(a));
                #endif
                if (_Mode > 1.5) a = saturate(1.0 - abs(i.uv.y * 2.0 - 1.0));
                return half4(i.color.rgb, i.color.a*a);
            }
            ENDHLSL
        }
    }
}
