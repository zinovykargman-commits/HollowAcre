Shader "Acre/Type" {
 Properties { [Enum(UnityEngine.Rendering.CompareFunction)] _ZTest ("Depth test", Float) = 4 _MainTex("Font",2D)="white"{} }
 SubShader {
 Tags {"Queue"="Transparent+12" "IgnoreProjector"="True" "RenderType"="Transparent"}
 Pass { Cull Off ZWrite Off ZTest [_ZTest] Blend SrcAlpha OneMinusSrcAlpha
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #include "UnityCG.cginc"
 sampler2D _MainTex;
 struct app {float4 vertex:POSITION;float2 tex:TEXCOORD0;half4 color:COLOR;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct pix {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;half4 col:COLOR;UNITY_VERTEX_OUTPUT_STEREO};
 pix vert(app i){pix o;UNITY_SETUP_INSTANCE_ID(i);UNITY_INITIALIZE_OUTPUT(pix,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
 o.pos=UnityObjectToClipPos(i.vertex);o.uv=i.tex;o.col=half4(GammaToLinearSpace(i.color.rgb),i.color.a);return o;}
 half4 frag(pix i):SV_Target {UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);return half4(i.col.rgb,tex2D(_MainTex,i.uv).a*i.col.a);}
 ENDCG
 }
 }
}
