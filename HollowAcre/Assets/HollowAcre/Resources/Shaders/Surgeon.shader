Shader "Acre/Surgeon" {
 Properties {
    _Crust ("Salt relief, compressed tangent shift and chitin markings",2D)="gray"{}
    _Molt ("Phenotype",Vector)=(1,1,1,0)
 }
 SubShader {
 Tags {"RenderType"="Opaque" "Queue"="Geometry"}
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma target 3.5
 #pragma multi_compile_instancing
 #include "UnityCG.cginc"
 #include "Signal.cginc"
 #include "BeamCut.cginc"

 sampler2D _Crust;
 sampler2D _Occluders;
 float4 _Haze,_Emergency,_ShotPosition;
 float _LastSight;
 float4 _EyeLamp,_LampAxis,_LampRight;
 float4 _RemoteLamp0,_RemoteLamp1,_RemoteLamp2,_RemoteDir0,_RemoteDir1,_RemoteDir2;
 half4 _Molt;
 struct inputShell {
    float4 pos:POSITION;
    half3 norm:NORMAL;
    half4 color:COLOR;
    float2 uv:TEXCOORD0;
    UNITY_VERTEX_INPUT_INSTANCE_ID
 };
 struct beamShell {
    float4 pos:SV_POSITION;
    float3 world:TEXCOORD0;
    half3 normal:TEXCOORD1;
    float2 uv:TEXCOORD2;
    half4 tint:COLOR0;
    half3 bounce:TEXCOORD3;
    UNITY_VERTEX_OUTPUT_STEREO
 };
 half lantern(float4 origin,float4 axis,float4 reach,float3 world,half3 normal){
    float3 ray=world-origin.xyz;
    float sq=dot(ray,ray)+.005;
    half3 dir=ray*rsqrt(sq);
    half facing=saturate((dot(dir,axis.xyz)-.85)*8.14);
    return BeamTransmission(ray,axis,reach)*facing*facing*origin.w*saturate(.184-.816*dot(normal,dir))*1.912/(1.+.125*sq);
 }
 beamShell vert(inputShell v){
    beamShell o;
    UNITY_SETUP_INSTANCE_ID(v);
    UNITY_INITIALIZE_OUTPUT(beamShell,o);
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.pos=UnityObjectToClipPos(v.pos);
    float3 p=mul(unity_ObjectToWorld,v.pos).xyz;
    o.world=p;
    o.uv=v.uv+half2(_Molt.w,_Molt.w*.637);
    o.normal=UnityObjectToWorldNormal(v.norm);
    o.tint=half4(GammaToLinearSpace(v.color.rgb),v.color.a);
    half roof=saturate(o.normal.y*.5+.5);
    half beam=.43+.57*saturate(1.-abs(p.x)*.059);
    half3 sky=(half3(.027,.038,.046)+half3(.098,.144,.161)*roof*roof)*beam;
    half3 rust=half3(.134,.067,.032)*saturate(1.-abs(p.z-1.79)*.073)*saturate(o.normal.z*.6+.4);
    o.bounce=(sky+rust)*(1.-.719*_Emergency.y);
    half distant=0;
    [branch]if(_RemoteLamp0.w>0)distant+=lantern(_RemoteLamp0,_RemoteDir0,_RemoteReach0,p,o.normal);
    [branch]if(_RemoteLamp1.w>0)distant+=lantern(_RemoteLamp1,_RemoteDir1,_RemoteReach1,p,o.normal);
    [branch]if(_RemoteLamp2.w>0)distant+=lantern(_RemoteLamp2,_RemoteDir2,_RemoteReach2,p,o.normal);
    o.bounce+=half3(.79,.865,.956)*distant*(1.-_LastSight);
    return o;
 }
 half4 frag(beamShell i):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    float3 p=i.world;
    float3 eye=_WorldSpaceCameraPos-p;
    float d=max(.001,length(eye));
    half3 V=eye/d;
    half3 N=normalize(i.normal);
    half rough=i.tint.a;
    half hard=saturate((.48-rough)*5.88);
    half iris=step(.994,rough);
    half enamel=saturate((i.tint.g-.23)*4.6);
    half4 plates=tex2D(_Crust,i.uv*1.287);
    half4 pits=tex2D(_Crust,i.uv*5.17+float2(.127,.385));
    float3 dx=ddx(p),dy=ddy(p);
    float2 tx=ddx(i.uv),ty=ddy(i.uv);
    float3 v=cross(dy,N),u=cross(N,dx);
    float3 tangent=v*tx.x+u*ty.x;
    float3 bitangent=v*tx.y+u*ty.y;
    float scale=rsqrt(max(dot(tangent,tangent),dot(bitangent,bitangent))+1.e-18);
    half2 relief=(plates.gb-.5)*.846+(pits.gb-.5)*.324;
    float3 delta=(tangent*relief.x+bitangent*relief.y)*scale;
    N=normalize(N+delta*(.841-.431*enamel)*(1.-iris));
    half layer=saturate((plates.a-.53)*2.37+(pits.r-.5)*.73);
    half tint=clamp(.98+(plates.r-.524)*2.38+(pits.r-.5)*.864,.142,1.54);
    half3 material=i.tint.rgb*_Molt.rgb*tint;
    material*=lerp(half3(.56,.747,.884),half3(1.087,.986,.839),smoothstep(.24,.575,plates.a));
    half3 stain=half3(.189,.207,.194)*smoothstep(.293,.553,plates.a)*hard;
    material=lerp(material,stain+material*.361,layer*hard*.684*(1.-enamel)*saturate(i.tint.r*7.51));
    float3 ray=p-_EyeLamp.xyz;
    float sq=dot(ray,ray)+.001;
    half3 L=-ray*rsqrt(sq);
    float depth=max(.03,dot(ray,_LampAxis.xyz));
    float2 map=float2(dot(ray,_LampRight.xyz),dot(ray,cross(_LampAxis.xyz,_LampRight.xyz)))/depth;
    half block=tex2D(_Occluders,.5+map*float2(.56,.61)).r;
    half clear=lerp(.031,1.,smoothstep(-.423,.162,block*40.-sqrt(sq)));
    half projection=dot(-L,_LampAxis.xyz);
    half beam=smoothstep(.85,.982,projection)*.327+smoothstep(.953,.998,projection)*.919+.06*saturate((projection-.78)*5.);
    half lamp=beam*_EyeLamp.w*clear*2.273/(1.+sq*.064);
    half front=saturate(.116+.884*dot(N,L));
    half3 light=i.bounce+half3(.975,.967,.916)*lamp*front;
    light+=SignalIrradiance(p,N)*(1.-_LastSight);
   float3 shot=p-_ShotPosition.xyz;
    light+=half3(1.,.421,.125)*min(2.516,_ShotPosition.w/(.115+dot(shot,shot)))*(1.-_LastSight);
    half wet=saturate(.28+.677*hard+(pits.r-.5)*.884-.18*layer);
    half glint=pow(saturate(dot(N,normalize(V+L))),lerp(46.,132.,wet));
    half rim=1.-saturate(dot(N,V));
    half3 reflection=reflect(-V,N);
    half stripe=pow(saturate(dot(reflection,half3(-.304,.929,.211))),43.);
    half edge=pow(saturate(dot(reflection,half3(.776,.554,-.301))),26.);
    half3 reflected=half3(.422,.741,.855)*(.098*rim*rim+.334*stripe)+half3(.827,.533,.293)*.169*edge;
    half3 visible=material*light+reflected*wet*(1.-.641*_Emergency.y)+half3(.974,.917,.842)*(.012+.25*wet)*glint*lamp;
    half3 eyeSpot=i.tint.rgb*(.16+saturate(dot(N,V))*(.418+.93*lamp))*(.54+.66*plates.r);
    visible=lerp(visible,eyeSpot,iris);
    half fog=saturate(1-exp2(-max(0.,d-1.7)*_Haze.w*1.34));
    return half4(lerp(visible,_Haze.rgb*(.94+.15*N.y)*(1.-.81*_Emergency.y),fog),1);
 }
 ENDCG
 }
 }
}
