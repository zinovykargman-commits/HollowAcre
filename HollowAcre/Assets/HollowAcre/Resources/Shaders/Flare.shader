Shader "Acre/Flare" {
 Properties { _Color ("Color",Color)=(1,1,1,1) _Power ("Power",Float)=1.0 }
 SubShader {
 Tags { "Queue"="Transparent+3" "RenderType"="Transparent" }
 Pass { Cull Off ZWrite Off Blend SrcAlpha One 
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #include "UnityCG.cginc"
 half4 _Color;half _Power;
 struct a { float4 vertex:POSITION;float2 uv:TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
 struct v { float4 pos:SV_POSITION;float2 uv:TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };
 v vert(a i){v o;UNITY_SETUP_INSTANCE_ID(i); UNITY_INITIALIZE_OUTPUT(v,o); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);o.pos=UnityObjectToClipPos(i.vertex);o.uv=i.uv;return o;}
 half4 frag(v i):SV_Target{UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i); half2 s=i.uv*2-1;half r=saturate(1-dot(s,s));return half4(_Color.rgb*_Power,_Color.a*r*r*r*.55/(.35+dot(s,s)*7));}
 ENDCG
 }
 }
}
