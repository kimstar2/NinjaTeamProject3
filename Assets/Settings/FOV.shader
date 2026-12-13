Shader "Custom/New SRP Blit Shader"
{   
    SubShader
    {
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
        ENDHLSL

        Tags { "RenderType"="Opaque" }
        LOD 100
        ZWrite Off Cull Off
        Pass
        {
            Name "New SRP Blit Shader"
Cull Off
ZWrite Off
ZTest Always

Stencil
{
    Ref 3
    Comp NotEqual
    Pass Keep
}
            HLSLPROGRAM
            
            #pragma vertex Vert
            #pragma fragment Frag

            float4 Frag (Varyings input) : SV_Target
            {
                return half4(0, 0, 0, 0.5f);
            }
            
            ENDHLSL
        }
    }
}
