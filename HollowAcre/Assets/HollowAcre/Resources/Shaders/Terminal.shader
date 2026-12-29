Shader "Acre/Terminal" {
 Properties {
     _Mode("Surface",Float)=0
     _Tint("Silk",Color)=(1,1,1,1)
 }
 SubShader {
 Tags {"Queue"="Transparent+301" "RenderType"="Transparent" "IgnoreProjector"="True"}
 Pass { Cull Off ZTest Always ZWrite Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #include "UnityCG.cginc"
 struct app{float4 p:POSITION; half4 col:COLOR; half3 n:NORMAL; UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct pix{float4 p:SV_POSITION;half3 base:COLOR;float2 uv:TEXCOORD0;half3 v:TEXCOORD1;UNITY_VERTEX_OUTPUT_STEREO};
 half4 _Tint;
 half _Mode;
 pix vert(app a){
    pix o; UNITY_SETUP_INSTANCE_ID(a); UNITY_INITIALIZE_OUTPUT(pix,o); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.p=UnityObjectToClipPos(a.p);
    o.base=GammaToLinearSpace(a.col.rgb)*_Tint.rgb;
    o.uv=a.p.xy;
    o.v=normalize(ObjSpaceViewDir(a.p));
    return o;
 }
 half4 frag(pix i):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    half3 c=i.base;
    if(_Mode<.5h){
        // The molded edge gets a weak moving reflection from an overhead strip.
        half x=dot(i.v,half3(-.45h,.88h,.18h));
        half l=saturate(1.0h-abs((x-.07h)*3.6h));
        c*=.92h+l*l*.23h;
    }else if(_Mode<1.5h){
        // Smoked glass. Local scale is in metres at the standard reading distance.
        half2 p=i.uv*half2(1.19h,1.93h);
        half edge=saturate(dot(p,p)*.48h);
        half d=saturate(.8h+.23h*p.y-.31h*p.x-.22h*edge);
        c=lerp(half3(.0027h,.0048h,.0049h),half3(.0101h,.0147h,.0125h),d);
        half k=saturate(.84h-abs(i.v.y+.26h*i.v.x+.31h)*6.0h);
        c+=half3(.0034h,.0041h,.0038h)*k*k;
    }else c=_Tint.rgb;
    return half4(c,1);
 }
 ENDCG
 }
 }
}
