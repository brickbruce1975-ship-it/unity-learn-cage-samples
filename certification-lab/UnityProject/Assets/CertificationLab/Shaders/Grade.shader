Shader "Hidden/CertificationLab/Grade" {
    Properties { _MainTex ("Source", 2D) = "white" {} }
    SubShader {
        Cull Off ZWrite Off ZTest Always
        Pass {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment demoGrade
            #include "UnityCG.cginc"
            fixed4 demoGrade(v2f_img input) : SV_Target {
                float4 color = tex2D(_MainTex, input.uv);
                float luma = dot(color.rgb, float3(.2126, .7152, .0722));
                color.rgb = saturate(lerp(luma.xxx, color.rgb, 1.15) * float3(.90, 1.04, 1.15));
                return color;
            }
            ENDCG
        }
    }
}
