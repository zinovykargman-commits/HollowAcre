Shader "Acre/Boughs" {
 Properties {_MainTex("Branches",2D)="black"{}}
 SubShader { Tags {"Queue"="AlphaTest" "RenderType"="TransparentCutout"}
 Pass { Cull Off ZWrite On AlphaToMask On
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma target 3.5
 #pragma multi_compile_instancing
 #include "UnityCG.cginc"
 sampler2D _MainTex;
 float4 _Haze,_Emergency;
 struct vin{float4 v:POSITION;float2 uv:TEXCOORD0;half4 c:COLOR;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct vout{float4 p:SV_POSITION;float2 uv:TEXCOORD0;half3 light:TEXCOORD1;UNITY_VERTEX_OUTPUT_STEREO};
 vout vert(vin v){
    vout o;UNITY_SETUP_INSTANCE_ID(v);UNITY_INITIALIZE_OUTPUT(vout,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.p=UnityObjectToClipPos(v.v);o.uv=v.uv;
    float3 world=mul(unity_ObjectToWorld,v.v).xyz;
    float dist=distance(_WorldSpaceCameraPos,world);
    half fog=saturate((1.-exp2(-max(0.,dist-2.)*_Haze.w*(1.33-.47*saturate(world.y*.31))))*(.72+.39*smoothstep(13.,44.,dist)));
    o.light=lerp(half3(.005,.01,.008)*v.c.r,_Haze.rgb*.87,fog);
    return o;
 }
 half4 frag(vout i):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    half raw=tex2D(_MainTex,i.uv).r;
    half a=saturate(raw*4.26-.31);
    clip(a-.022);
    return half4(i.light*(.91+.16*raw)*(1.-.83*_Emergency.y)+half3(.028,.036,.044)*_Emergency.x,a);
 }
 ENDCG
 }
 }
}
