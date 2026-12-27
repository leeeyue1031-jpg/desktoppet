Shader "DesktopPet/Paper" {
 Properties { _Color ("Tint", Color)=(1,1,1,1) _Atlas ("Feature masks", 2D)="black" {} }
 SubShader { Cull Off Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma target 3.0
 #include "UnityCG.cginc"
 #include "AnimalCoat.cginc"
 struct Input {float4 vertex:POSITION;float3 normal:NORMAL;float2 uv:TEXCOORD0;float2 depth:TEXCOORD1;};
 struct Out {float4 pos:SV_POSITION;float shade:TEXCOORD0;float3 rest:TEXCOORD1;};
 float _TypingShade; float4 _Color,_BaseTint,_Second,_Mark,_FeatureTint[5],_Layout[5],_Feature[5]; float4 _Gaze;
 float _Part,_Coat;
 sampler2D _Atlas, _DecorationAtlas;
 float4 _Badge,_BadgeTint,_AccessoryOffset;
 float _BadgeIndex;
 Out vert(Input v){Out o;o.pos=UnityWorldToClipPos(mul(unity_ObjectToWorld,v.vertex).xyz+_AccessoryOffset.xyz);o.rest=float3((v.uv.x-.5)*4,(v.depth.x-.5)*4,v.uv.y*4);
 o.shade=.93+.07*dot(UnityObjectToWorldNormal(v.normal),normalize(float3(-.4,.75,.53)));return o;}
 float3 paint(float3 c,float2 pos,int row,float2 anchor,float2 extent){
    float4 layout=_Layout[row];
    float2 q=pos-anchor-layout.xy;
    float s=sin(layout.w), h=cos(layout.w);
    q=float2(h*q.x+s*q.y,-s*q.x+h*q.y)/(extent*max(.01,layout.z))+.5;
    if(any(q<=0)||any(q>=1))return c;
    float index=_Feature[row].x;
    float3 mask=tex2D(_Atlas,float2((index+q.x)/16,(4-row+q.y)/5)).rgb;
    c=lerp(c,_FeatureTint[row].rgb,mask.r);
    c=lerp(c,float3(.99,.53,.57),mask.g);
    return lerp(c,float3(.62,.83,.93),mask.b);
 }
 fixed4 frag(Out i):SV_Target{
    float3 c=_Color.rgb;
    if(_Part>0)c=fur(i.rest,_Part,_Coat,_BaseTint.rgb,_Second.rgb,_Mark.rgb);
    if (_Part==7 && _BadgeIndex>0 && i.rest.y<0) {
        // Use the skinned body's rest UVs so the decoration follows every morph.
        float2 d = i.rest.xz - _Badge.xy;
        float s = sin(_Badge.w), h = cos(_Badge.w);
        float2 uv = float2(h*d.x+s*d.y,h*d.y-s*d.x)/_Badge.z + .5;
        if (all(uv>0) && all(uv<1)) {
            float2 tile = float2(fmod(_BadgeIndex,8),7-floor(_BadgeIndex/8));
            float mask = tex2D(_DecorationAtlas,(tile+uv)/8).a;
            c = lerp(c,_BadgeTint.rgb,mask);
        }
    }
    if(_Part==1 && i.rest.y<-.16){
       float2 q=float2(abs(i.rest.x),i.rest.z); float2 qe=float2(abs(i.rest.x-_Gaze.x),i.rest.z-_Gaze.y);
       c=paint(c,q,4,float2(.44,1.365),float2(.24,.18));
       c=paint(c,qe,0,float2(.27,1.51),float2(.25,.268));
       float eye=_Feature[0].x;
       float upper=eye==2?.016:eye==3?.066:eye==6?.006:eye==7?-.012:eye==8?.025:eye==4 || eye==5?.015:.058;
       if(_Feature[1].x==6)upper=eye==2?-.018:-.058;
       float2 eyeDelta=qe-float2(.27,1.51)-_Layout[0].xy;
       float ang=_Layout[0].w;
       float2 relative=float2(eyeDelta.x*cos(ang)+eyeDelta.y*sin(ang),-eyeDelta.x*sin(ang)+eyeDelta.y*cos(ang))/_Layout[0].z;
       c=paint(c,relative,1,float2(.013,upper),float2(.23,.18));
       c=paint(c,float2(i.rest.x,i.rest.z),2,float2(0,1.406),float2(.295,.18));
       c=paint(c,q,3,float2(.55,1.395),float2(.20,.16));
    }
    if(_Part==5)c*=lerp(float3(1,1,1),float3(.96,.76,.67),_TypingShade);
    return fixed4(c*i.shade,1);
 }
 ENDCG
 } }
}
