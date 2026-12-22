Shader "Lab/SoftParticle" {
 SubShader {
  Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
  Pass {
   ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   struct Input {float4 vertex:POSITION; float4 color:COLOR;float2 uv:TEXCOORD0;};
   struct Output {float4 pos:SV_POSITION; float4 color:COLOR;float2 uv:TEXCOORD0;};
   Output vert(Input i){Output o;o.pos=UnityObjectToClipPos(i.vertex);o.uv=i.uv*2-1;o.color=i.color;return o;}
   fixed4 frag(Output i):SV_Target{
    float soft=saturate(1-dot(i.uv,i.uv));
    return float4(i.color.rgb,i.color.a*soft*soft);
   }
   ENDCG
  }
 }
}