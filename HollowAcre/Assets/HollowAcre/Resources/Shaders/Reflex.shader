Shader "Acre/Reflex" {
 Properties { _Lens("Aperture, elevation, model",Vector)=(.041,.0294,0,1) }
 SubShader {
  Tags { "Queue"="Transparent+4" "RenderType"="Transparent" "DisableBatching"="True" }
  Pass { Cull Off ZWrite Off ZTest LEqual Blend SrcAlpha OneMinusSrcAlpha
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.5
   #pragma multi_compile_instancing
   #include "UnityCG.cginc"
   float4 _Lens;
   struct Input { float4 p:POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
   struct Varying {
     float4 p:SV_POSITION; float2 angular:TEXCOORD0; float3 glass:TEXCOORD1;
     UNITY_VERTEX_OUTPUT_STEREO
   };
   Varying vert(Input v) {
     Varying o;
     UNITY_SETUP_INSTANCE_ID(v);
     UNITY_INITIALIZE_OUTPUT(Varying,o);
     UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
     o.p=UnityObjectToClipPos(v.p);
     // In single-pass stereo, use each eye after selecting the instance.
     // The window clips a distant luminous point. No screen-space cursor.
     float3 eye=mul(unity_WorldToObject,float4(_WorldSpaceCameraPos,1)).xyz;
     o.angular=(v.p.xy-eye.xy)*_Lens.xy/max(.028,-eye.z)-float2(0,_Lens.z);
     o.glass=float3(v.p.xy*2,smoothstep(.026,.062,-eye.z));
     return o;
   }
   half4 frag(Varying i):SV_Target {
     UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
     float2 a=i.angular;
     float r=length(a);
     float footprint=max(length(ddx(a)),length(ddy(a)));
     float radius=max(.00220,1.36*min(footprint,.0031));
     float aa=clamp(footprint*.58,.00011,.0023);
     float dotMask=1.-smoothstep(radius-aa,radius+aa,r);
     float glow=exp2(-1.79*r/radius);
     float2 q=abs(i.glass.xy);
     float bevel=smoothstep(.76,1.03,max(q.x,q.y));
     half coating=(.055+.114*bevel+.065*saturate(i.glass.y))*i.glass.z;
     half led=saturate(dotMask+.75*glow)*i.glass.z;
     half opacity=lerp(coating,1.,led);
     half3 tint=half3(.035,.129,.16)*(.53+.26*i.glass.y);
     half3 ink=half3(1.55,.015,.004)+half3(.67,.138,.044)*exp2(-4.6*r/radius);
     return half4(lerp(tint,ink,led/max(opacity,.001)),opacity);
   }
   ENDCG
  }
 }
}
