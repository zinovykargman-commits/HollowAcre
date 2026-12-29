Shader "Acre/Glass" {
 Properties { _Tint ("Ink",Color)=(1,1,1,1) }
 SubShader {
 Tags {"Queue"="Transparent+305" "RenderType"="Transparent" "IgnoreProjector"="True"}
 Pass { Cull Back ZTest Always ZWrite Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #include "UnityCG.cginc"
 struct app{float4 p:POSITION; half4 col:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct pix{float4 p:SV_POSITION;half3 col:COLOR;UNITY_VERTEX_OUTPUT_STEREO};
 half4 _Tint;
 pix vert(app i){pix o;UNITY_SETUP_INSTANCE_ID(i);UNITY_INITIALIZE_OUTPUT(pix,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);o.p=UnityObjectToClipPos(i.p);o.col=GammaToLinearSpace(i.col.rgb)*_Tint.rgb;return o;}
 half4 frag(pix i):SV_Target{UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);return half4(i.col,1);}
 ENDCG
 }
 }
}
