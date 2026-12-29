Shader "Acre/Suspension" {
 SubShader {
 Tags { "Queue"="Transparent" "RenderType"="Transparent" }
 Pass { Cull Back ZWrite Off Blend One One
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #pragma target 3.5
 #include "UnityCG.cginc"
 float4 _Emergency;
 struct app {float4 p:POSITION;half4 tint:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct pix {float4 p:SV_POSITION;float3 surface:TEXCOORD0;float3 eye:TEXCOORD1;half3 tint:COLOR;UNITY_VERTEX_OUTPUT_STEREO};
 pix vert(app i){
  pix o;UNITY_SETUP_INSTANCE_ID(i);UNITY_INITIALIZE_OUTPUT(pix,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
  o.p=UnityObjectToClipPos(i.p);o.surface=i.p.xyz;
  o.eye=mul(unity_WorldToObject,float4(_WorldSpaceCameraPos,1)).xyz;
  float edge=max(abs(o.eye.x),max(abs(o.eye.y),abs(o.eye.z)));
  o.tint=GammaToLinearSpace(i.tint.rgb)*i.tint.a*smoothstep(.51,.94,edge)*(1.-_Emergency.y);
  return o;
 }
 half4 frag(pix i):SV_Target {
  UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
  float3 v=normalize(i.surface-i.eye);
  float3 q=i.eye-dot(i.eye,v)*v;
  half height=saturate(.5+q.y);
  half width=.31+height*.50;
  half rad=saturate(1.-dot(q.xz,q.xz)*width*width*27.);
  half caps=saturate(1.-4.16*q.y*q.y);
  return half4(i.tint*(rad*rad*caps*caps*(.18+height*height*1.87)),1);
 }
 ENDCG
 }
 }
}
