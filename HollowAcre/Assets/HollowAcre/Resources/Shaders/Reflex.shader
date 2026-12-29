Shader "Acre/Reflex" {
 SubShader {
  Tags { "Queue"="Transparent+4" "RenderType"="Transparent" "DisableBatching"="True" }
  Pass { Cull Off ZWrite Off ZTest LEqual Blend SrcAlpha One
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.5
   #pragma multi_compile_instancing
   #include "UnityCG.cginc"
   struct Input { float4 p:POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
   struct Varying {
     float4 p:SV_POSITION; float2 angular:TEXCOORD0; half visibility:TEXCOORD1;
     UNITY_VERTEX_OUTPUT_STEREO
   };
   Varying vert(Input v) {
     Varying o;
     UNITY_SETUP_INSTANCE_ID(v);
     UNITY_INITIALIZE_OUTPUT(Varying,o);
     UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
     o.p=UnityObjectToClipPos(v.p);
     // Derive each eye's ray in sight space. The reticle lives at optical infinity,
     // clipped by the actual aperture, even when only one eye is in the sight box.
     float3 eye=mul(unity_WorldToObject,float4(_WorldSpaceCameraPos,1)).xyz;
     o.angular=(v.p.xy-eye.xy)*float2(.041,.0294)/max(.035,-eye.z);
     o.visibility=smoothstep(.035,.085,-eye.z);
     return o;
   }
   half4 frag(Varying i):SV_Target {
     UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
     float r=length(i.angular);
     float aa=clamp(fwidth(r)*.66,.00017,.00154);
     half core=1.-smoothstep(.00156-aa,.00156+aa,r);
     half light=exp2(-423.*r);
     return half4(2.13,.106,.021,(core+.45*light)*i.visibility);
   }
   ENDCG
  }
 }
}
