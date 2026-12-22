Shader "Lab/Resonance" {
 Properties { _Tint("Tint",Color)=(0,1,1,1) _Progress("Progress",Float)=0 }
 SubShader {
  Tags { "Queue"="Transparent+10" "RenderType"="Transparent" "IgnoreProjector"="True" }
  Pass {
   Cull Off ZWrite Off Blend SrcAlpha One
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   float4 _Tint;float _Progress;
   struct v2f { float4 pos:SV_POSITION;float2 uv:TEXCOORD0; };
   v2f vert(appdata_base v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord.xy*2-1;return o;}
   float4 frag(v2f i):SV_Target{
     float p=_Progress,r=length(i.uv),a=atan2(i.uv.y,i.uv.x)*.159155;
     float edge=.22+.68*(1-(1-p)*(1-p));
     float d=abs(r-edge);
     float aa=max(fwidth(r),.002);
     float core=1-smoothstep(.005,.007+aa,d);
     float halo=exp(-d*34);
     float segments=smoothstep(.13,.2,frac(8*a-p*1.25));
     float ticks=step(.73,frac(60*a+p*2))*step(.012,edge-r)*step(edge-r,.052);
     float inner=segments*(1-smoothstep(.004,.007+aa,abs(r-edge*.79)));
     float sweep=pow(frac(a-p*1.3),6)*smoothstep(edge-.18,edge,r)*step(r,edge);
     float strength=core*.95+halo*.52+ticks*.52+inner*.68+sweep*.78;
     return float4(_Tint.rgb+core*.24,strength*smoothstep(0,.065,p)*(1-smoothstep(.36,1,p)));
   }
   ENDCG
  }
 }
}