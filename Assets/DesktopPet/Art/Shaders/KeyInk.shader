Shader "DesktopPet/KeyInk"{
 Properties{_MainTex("Font",2D)="white"{}}
 SubShader{
 Tags{"Queue"="Transparent" "RenderType"="Transparent"}
 Cull Off ZWrite Off ZTest LEqual Blend SrcAlpha OneMinusSrcAlpha
 Pass{
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex;
 struct V{float4 pos:POSITION;float2 uv:TEXCOORD0;fixed4 color:COLOR;};
 struct O{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;fixed4 color:COLOR;};
 O vert(V v){O o;o.pos=UnityObjectToClipPos(v.pos);o.color=v.color;o.uv=v.uv;return o;}
 fixed4 frag(O o):SV_Target{return fixed4(o.color.rgb,tex2D(_MainTex,o.uv).a*o.color.a);}
 ENDCG
 }
 }
}
