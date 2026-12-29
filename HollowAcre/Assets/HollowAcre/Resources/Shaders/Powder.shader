Shader "Acre/Powder" {
 Properties { _Flight("Clock",Vector)=(0,1,.9,0) }
 SubShader {
 Tags {"Queue"="Transparent+22" "RenderType"="Transparent" "IgnoreProjector"="True"}
 Pass { Cull Back ZTest LEqual ZWrite Off Blend One OneMinusSrcAlpha
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #include "UnityCG.cginc"
 float4 _Flight;
 struct app{float4 p:POSITION; half4 c:COLOR; half2 uv:TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct pix{float4 p:SV_POSITION; half4 c:COLOR;UNITY_VERTEX_OUTPUT_STEREO};
 pix vert(app a){
    pix o;UNITY_SETUP_INSTANCE_ID(a);UNITY_INITIALIZE_OUTPUT(pix,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    float t=_Flight.x;
    float3 v=a.p.xyz;
    float3 rise=0;
    if(a.uv.y<.5h){
        half e=saturate(1.0h-23.2h*t);
        v.xy*=.46+.54*e;
        v.z*=.61+.39*e;
        o.c=half4(a.c.rgb*(a.c.a*e*e*_Flight.z),0);
    }else{
        // Smoke rises in world space even if the receiver was tilted.
        float u=saturate(t*3.1);
        v.xy*=.38+2.9*u;
        v.z*=.28+1.09*u;
        rise=float3(u*u*.023,u*(.032+.08*a.uv.x),0);
        half d=half(a.c.a)*.21h*(1-u)*(1-u)*saturate(t*32);
        o.c=half4(half3(.34h,.36h,.37h)*d,d);
    }
    v*=_Flight.y;
    v.z*=_Flight.w;
    float3 p=mul(unity_ObjectToWorld,float4(v,1)).xyz+rise;
    o.p=UnityWorldToClipPos(p);
    return o;
 }
 half4 frag(pix i):SV_Target{UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);return i.c;}
 ENDCG
 }
 }
}
