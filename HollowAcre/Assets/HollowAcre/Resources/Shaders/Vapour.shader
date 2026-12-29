Shader "Acre/Vapour" {
 Properties { _Tissue("Turbulence",2D)="white" {} _Progress("Cold",Vector)=(0,0,0,0) }
 SubShader {
 Tags { "Queue"="Transparent-1" "RenderType"="Transparent" }
 Pass { ZWrite Off Blend SrcAlpha OneMinusSrcAlpha Cull Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #pragma target 3.5
 #include "UnityCG.cginc"
 sampler2D _Tissue;
 float4 _Progress,_EyeLamp,_LampAxis,_Emergency;
 struct app {float4 vertex:POSITION;float2 uv:TEXCOORD0;float4 scatter:TEXCOORD1;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct pix {float4 pos:SV_POSITION;half4 fog:COLOR;float4 st:TEXCOORD0;half3 sheet:TEXCOORD1;UNITY_VERTEX_OUTPUT_STEREO};
 pix vert(app i) {
    pix o;UNITY_SETUP_INSTANCE_ID(i);UNITY_INITIALIZE_OUTPUT(pix,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    float age=frac(_Progress.x*i.scatter.w+i.scatter.z);
    float high=step(.001,i.vertex.z);
    float3 base=mul(unity_ObjectToWorld,float4(0,0,0,1)).xyz;
    float swell=sin(UNITY_PI*age);
    float2 dir=i.scatter.xy;
    float2 crossDir=float2(-dir.y,dir.x);
    float r=.318+age*lerp(1.161,.411,high);
    float height=lerp(.31-.223*age+.118*swell,.302+.445*swell-.097*age,high);
    float3 centre=base+float3(dir.x*r,height,dir.y*r);
    centre.xz+=crossDir*(.071*sin(4.8*age+i.scatter.z*44.))+.13*age*float2(.4,1.);
    // Both eyes use the same physical transform. Each wisp turns along the
    // stream as it loses lift, flattens and spreads along the cold floor.
    float3 tangent=float3(crossDir.x,0,crossDir.y);
    float3 broad=normalize(float3(dir.x*.494,.714,dir.y*.494));
    float3 settle=normalize(lerp(broad,float3(dir.x,.122,dir.y),age*(1.-high)));
    float width=(.437+.506*age)*(.85+.22*i.scatter.z);
    float3 world=centre+tangent*i.vertex.x*width+settle*i.vertex.y*(.244+.253*age);
    o.pos=UnityWorldToClipPos(world);
    float3 beam=world-_EyeLamp.xyz;
    float d2=dot(beam,beam)+.001;
    float cone=smoothstep(.858,.974,dot(beam*rsqrt(d2),_LampAxis.xyz));
    half gain=.368+.48*(_EyeLamp.w*cone)/(1.+.055*d2)-.175*_Emergency.y;
    half fade=saturate((d2-.034)*3.1)*saturate(world.y*9.8);
    half strength=lerp(1.,.29,_Progress.z)*lerp(1.,.71,high);
    o.fog=half4(half3(.64,.769,.813)*gain,fade*strength*swell*_Progress.y);
    o.st.xy=i.uv;
    o.st.zw=world.xz*float2(.557,.697)+world.y*float2(.17,.63)+i.scatter.z*9.18;
    o.sheet=half3(age,world.y,high);
    return o;
 }
 half4 frag(pix i):SV_Target {
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    half2 uv=(i.st.xy-.5)*2.;
    half2 drift=half2(.026,-.04)*_Progress.w;
    half2 base=i.st.zw;
    half3 wave=tex2D(_Tissue,base*.595+drift).rgb-.5;
    half3 folds=tex2D(_Tissue,base*1.582+wave.xy*.139-i.sheet.xx*.145-drift).rgb-.5;
    half filaments=tex2D(_Tissue,base*3.47+folds.xz*.177+drift).g;
    half2 edge=uv+wave.yz*.61+folds.xy*.264;
    half falloff=saturate(1.-dot(edge,edge));
    half height=smoothstep(-.017,.127,i.sheet.y);
    half cloud=saturate(.436+wave.x*1.382+folds.z*.906+filaments*.322);
    half alpha=(falloff*falloff)*cloud*height*i.fog.a;
    return half4(i.fog.rgb*(.86+filaments*.24),alpha*.612);
 }
 ENDCG
 }
 }
}
