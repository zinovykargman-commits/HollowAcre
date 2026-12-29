Shader "Acre/LowWaterWear" {
 Properties {
   _Flake ("Scale masks", 2D) = "black" {}
 }
 SubShader {
  Tags {"RenderType"="Opaque" "Queue"="Geometry+351" "IgnoreProjector"="True"}
  Pass {
   Blend DstColor Zero
   ZWrite Off
   Cull Back
   Offset -1, -1
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_instancing
   #pragma target 3.5
   #include "UnityCG.cginc"
   sampler2D _Flake;
   struct App {
      float4 p:POSITION;
      float2 uv:TEXCOORD0;
      half4 tint:COLOR;
      UNITY_VERTEX_INPUT_INSTANCE_ID
   };
   struct Pixel {
      float4 pos:SV_POSITION;
      float2 uv:TEXCOORD0;
      half4 tint:COLOR;
      UNITY_VERTEX_OUTPUT_STEREO
   };
   Pixel vert(App v) {
      Pixel o;
      UNITY_SETUP_INSTANCE_ID(v);
      UNITY_INITIALIZE_OUTPUT(Pixel,o);
      UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
      o.pos=UnityObjectToClipPos(v.p);
      o.uv=v.uv;
      o.tint=v.tint;
      return o;
   }
   half4 frag(Pixel i):SV_Target {
      UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
      half weight=tex2D(_Flake,i.uv).r*i.tint.a;
      return half4(lerp(1.,i.tint.rgb,weight),1);
   }
   ENDCG
  }
 }
}
