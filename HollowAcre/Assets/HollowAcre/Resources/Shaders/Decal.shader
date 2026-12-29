Shader "Acre/Decal" {
 Properties { _Color("Color",Color)=(1,1,1,1) _MainTex("Surface",2D)="white"{} _Radial("Falloff",Float)=0 }
 SubShader {
 Tags{"Queue"="Transparent" "RenderType"="Transparent"}
 Pass { ZWrite Off Blend SrcAlpha OneMinusSrcAlpha Cull Off 
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #include "UnityCG.cginc"
 struct a {float4 vertex:POSITION;float2 uv:TEXCOORD0;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct v {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;UNITY_VERTEX_OUTPUT_STEREO};
 half4 _Color; sampler2D _MainTex;half _Radial;
 v vert(a i){v o;UNITY_SETUP_INSTANCE_ID(i);UNITY_INITIALIZE_OUTPUT(v,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);o.pos=UnityObjectToClipPos(i.vertex);o.uv=i.uv;return o;}
 half4 frag(v i):SV_Target {UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);half4 c=tex2D(_MainTex,i.uv)*_Color;half2 r=i.uv*2-1;c.a*=lerp(1,saturate(1-dot(r,r)),_Radial);return c;}
 ENDCG
 }
 }
}
