Shader "Acre/Contrast" {
 SubShader {
  Tags {"Queue"="Transparent+310" "RenderType"="Transparent" "IgnoreProjector"="True"}
  Pass { Cull Off ZTest Always ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_instancing
   #include "UnityCG.cginc"
   struct Input {float4 p:POSITION;float2 uv:TEXCOORD0;UNITY_VERTEX_INPUT_INSTANCE_ID};
   struct Pixel {float4 p:SV_POSITION;half2 uv:TEXCOORD0;UNITY_VERTEX_OUTPUT_STEREO};
   Pixel vert(Input i) {
    Pixel o;UNITY_SETUP_INSTANCE_ID(i);UNITY_INITIALIZE_OUTPUT(Pixel,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.p=UnityObjectToClipPos(i.p);o.uv=i.uv;return o;
   }
   half4 frag(Pixel i):SV_Target {
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    half2 edge=abs(i.uv*2.-1.);
    half col=(1.-smoothstep(.852,1.,edge.x))*(1.-smoothstep(.55,1.,edge.y));
    return half4(.002,.006,.009,.811*col);
   }
   ENDCG
  }
 }
}
