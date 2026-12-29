Shader "Acre/Shroud" {
 Properties { _Color ("Tone",Color)=(0,0,0,0) _Impact("Impulse",Float)=0 _Edge("Comfort",Float)=0 }
 SubShader {
 Tags{ "Queue"="Overlay+90" "IgnoreProjector"="True" "RenderType"="Transparent" }
 Pass {
 Cull Off ZWrite Off ZTest Always Blend SrcAlpha OneMinusSrcAlpha
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #include "UnityCG.cginc"
 struct app{float4 p:POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct pix{float4 p:SV_POSITION;float4 screen:TEXCOORD; UNITY_VERTEX_OUTPUT_STEREO};
 half4 _Color;half _Impact,_Edge;
 pix vert(app i){
    pix o;UNITY_SETUP_INSTANCE_ID(i);UNITY_INITIALIZE_OUTPUT(pix,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.p=UnityObjectToClipPos(i.p);o.screen=ComputeNonStereoScreenPos(o.p);return o;
 }
 half4 frag(pix i):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    half2 uv=(i.screen.xy/i.screen.w-.5)*2;
    half r=dot(uv,uv);
    half hit=saturate(_Impact)*smoothstep(.038,1.24,r);
    half edge=saturate(_Edge)*smoothstep(.254,1.2,r);
    half3 rgb=lerp(half3(.005,.008,.008),half3(.37,.022,.009),hit);
    return half4(lerp(rgb,_Color.rgb,_Color.a),saturate(_Color.a+hit*.814+edge));
 }
 ENDCG
 }
 }
}
