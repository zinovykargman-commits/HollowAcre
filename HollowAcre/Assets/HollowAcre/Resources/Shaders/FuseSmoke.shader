Shader "Acre/FuseSmoke" {
 SubShader {Tags {"Queue"="Transparent+4" "RenderType"="Transparent"}
 Pass {Cull Off ZWrite Off Blend One OneMinusSrcAlpha
 CGPROGRAM
 #pragma target 3.5
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #include "UnityCG.cginc"
 struct Input { float4 pos:POSITION; float4 uv:TEXCOORD0; half4 col:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
 struct Output { float4 pos:SV_POSITION; float4 uv:TEXCOORD0; half4 col:COLOR; UNITY_VERTEX_OUTPUT_STEREO };
 Output vert(Input v){
    Output o;UNITY_SETUP_INSTANCE_ID(v);UNITY_INITIALIZE_OUTPUT(Output,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.pos=UnityObjectToClipPos(v.pos);o.uv=v.uv;o.col=v.col;return o;
 }
 float hash(float2 p){float3 x=frac(float3(p.xyx)*.1031);x+=dot(x,x.yzx+33.33);return frac((x.x+x.y)*x.z);}
 float cloud(float2 p){
    float2 a=floor(p),t=frac(p);t=t*t*(3.-2.*t);
    return lerp(lerp(hash(a),hash(a+float2(1,0)),t.x),lerp(hash(a+float2(0,1)),hash(a+1.),t.x),t.y);
 }
 half4 frag(Output i):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    float2 xy=i.uv.xy;
    half r=dot(xy,xy),k=saturate(1.-r);
    if(i.uv.z<.5){
        float2 f=xy*2.+i.uv.w*float2(.27,-.85);
        half body=cloud(f)*.73+cloud(f*2.43+2.+i.uv.w*.23)*.34;
        half a=saturate(k*k*(body-.17)*1.87)*i.col.a;
        return half4(i.col.rgb*a,a);
    }
    if(i.uv.z<1.5)return half4(i.col.rgb*(k*k*i.col.a*2.1),0.);
    if(i.uv.z<2.5)return half4(i.col.rgb*(i.col.a*k*k*k/(.115+r*24.)),0.);
    half fire=saturate(1.12-r+cloud(float2(xy.x*2.36,xy.y*3.5-i.uv.w*6.))*.63-.44);
    return half4(i.col.rgb*i.col.a*fire*fire*2.65,0.);
 }
 ENDCG
 }
 }
}
