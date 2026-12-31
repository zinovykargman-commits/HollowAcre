Shader "Acre/Corium" {
 Properties {
   _Corium ("Dermal relief and capillaries",2D)="gray"{}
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

 sampler2D _Corium;
 float4 _WoundA,_WoundB,_WoundC;
 half stainAt(float3 x,float4 mark){
    float3 offset=x-mark.xyz;
    // A narrow, darker downward run follows the tissue through deformation.
    float drift=frac(dot(mark.xyz,float3(41.87,13.49,22.91)))-.5;
    float below=min(0.,offset.y);
    offset.x+=drift*below*.46;
    float3 core=offset*float3(1.31,1.1+drift*.58,1.16);
    float body=dot(core,core);
    offset.x+=below*drift*.29;
    offset.z-=below*.382;
    offset.xz*=float2(5.2,1.23);
    offset.y=below*.475+max(offset.y,0.)*2.;
    float run=dot(offset,offset);
    return mark.w>0.?saturate(1.-min(body,run*1.25+.00049)*mark.w):0.;
 }
 sampler2D _Occluders;
 float4 _Haze,_SunDir,_Emergency,_ShotPosition;
 float _LastSight;
 float4 _EyeLamp,_LampAxis,_LampRight;
 float4 _RemoteLamp0,_RemoteLamp1,_RemoteLamp2,_RemoteDir0,_RemoteDir1,_RemoteDir2;
 struct SkinVertex {
    float4 pos:POSITION;
    half3 normal:NORMAL;
    half4 color:COLOR;
    float2 uv:TEXCOORD0;
    float3 rest:TEXCOORD1;
    UNITY_VERTEX_INPUT_INSTANCE_ID
 };
 struct SkinSample {
    float4 pos:SV_POSITION;
    float3 world:TEXCOORD0;
    half3 normal:TEXCOORD1;
    float2 uv:TEXCOORD2;
    half4 tint:COLOR0;
    half3 bounce:TEXCOORD3;
    float3 rest:TEXCOORD4;
    UNITY_VERTEX_OUTPUT_STEREO
 };
 half flash(float4 origin,float4 axis,float4 reach,float3 world,half3 normal){
    float3 ray=world-origin.xyz;
    float sq=dot(ray,ray)+.005;
    half3 dir=ray*rsqrt(sq);
    half facing=saturate((dot(dir,axis.xyz)-.85)*8.14);
    return BeamTransmission(ray,axis,reach)*facing*facing*origin.w*saturate(.263-.737*dot(normal,dir))*2.13/(1.+.112*sq);
 }
 SkinSample vert(SkinVertex v){
    SkinSample o;
    UNITY_SETUP_INSTANCE_ID(v);
    UNITY_INITIALIZE_OUTPUT(SkinSample,o);
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.pos=UnityObjectToClipPos(v.pos);
    float3 p=mul(unity_ObjectToWorld,v.pos).xyz;
    o.world=p;
    o.uv=v.uv;
    o.rest=v.rest;
    o.normal=UnityObjectToWorldNormal(v.normal);
    o.tint=half4(GammaToLinearSpace(v.color.rgb),v.color.a);
    half roof=saturate(o.normal.y*.42+.58);
    half ember=saturate(1.-abs(p.x)*.086)*saturate(1.-abs(p.z-13)*.128);
    half3 night=half3(.033,.046,.07)+roof*half3(.028,.042,.066);
    half3 farm=half3(.188,.097,.041)*ember*(.43+.57*roof);
    half moon=saturate(dot(_SunDir.xyz,o.normal));
    o.bounce=(night+farm+half3(.099,.123,.162)*moon)*(1.-.819*_Emergency.y);
    o.bounce+=half3(.362,.481,.633)*(_Emergency.x*roof);
    half distant=0;
    [branch]if(_RemoteLamp0.w>0)distant+=flash(_RemoteLamp0,_RemoteDir0,_RemoteReach0,p,o.normal);
    [branch]if(_RemoteLamp1.w>0)distant+=flash(_RemoteLamp1,_RemoteDir1,_RemoteReach1,p,o.normal);
    [branch]if(_RemoteLamp2.w>0)distant+=flash(_RemoteLamp2,_RemoteDir2,_RemoteReach2,p,o.normal);
    o.bounce+=half3(.763,.867,.959)*distant*(1.-_LastSight);
    return o;
 }
 half4 frag(SkinSample i):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    float3 w=i.world;
    float3 viewRay=_WorldSpaceCameraPos-w;
    float dist=max(.001,length(viewRay));
    half3 V=viewRay/dist;
    half3 N=normalize(i.normal);
    half rough=i.tint.a;
    half translucent=smoothstep(.34,.465,rough)*(1.-step(.994,rough));
    half glaze=1.-smoothstep(.115,.523,rough);
    // Coarse branching and pore relief share one mipmapped mask. UV gradients
    // recover a local basis after skinning without two extra vertex streams.
    half4 root=tex2D(_Corium,i.uv*.729+float2(.037,.628));
    half4 pore=tex2D(_Corium,i.uv*3.236+float2(-.11,.165));
    float3 dx=ddx(w),dy=ddy(w);
    float2 tx=ddx(i.uv),ty=ddy(i.uv);
    float3 perpY=cross(dy,N),perpX=cross(N,dx);
    float3 tangent=perpY*tx.x+perpX*ty.x;
    float3 bitangent=perpY*tx.y+perpX*ty.y;
    float scale=rsqrt(max(dot(tangent,tangent),dot(bitangent,bitangent))+1e-18);
    half2 relief=(root.gb-.5)*.397+(pore.gb-.5)*.238;
    half3 delta=(tangent*relief.x+bitangent*relief.y)*scale;
    N=normalize(N+delta*(.4+.6*translucent)*(1.-.712*glaze));
    half blood=saturate((root.a-.609)*2.65+(pore.a-.561)*.543)*translucent;
    half vein=saturate((.439-root.a)*2.53+(.518-pore.a)*.435)*translucent;
    half grade=clamp(1.+(root.r-.538)*1.13+(pore.r-.534)*.663,.288,1.394);
    half3 tissue=i.tint.rgb*lerp(.988,grade,.31+.69*translucent);
    // On thin, dark tissue the branches merge into the underlying bruise.
    // Keep the capillaries clearer on the stretched, lighter surfaces.
    half blush=saturate(.312+2.57*tissue.g+.21*root.r);
    tissue*=1.-half3(.09,.561,.431)*(blood*blush);
    tissue*=1.-half3(.521,.381,.202)*(vein*blush);
    half damp=saturate(.196+(pore.r-.5)*.79+(.478-root.r)*.871+glaze*.845);
    // Let the spray leave an irregular dark centre and a thinner wet halo.
    // Both noise fields were already sampled for the skin's pore response.
    [branch] if(_WoundA.w>0.){
        float3 torn=i.rest+float3(root.r-.535,pore.r-.535,root.a-.5)*.073+
            float3(pore.gb-.5,root.g-.5)*.032;
        half stain=max(stainAt(torn,_WoundA),max(stainAt(torn,_WoundB),stainAt(torn,_WoundC)));
        half fleck=stain*(1.11+2.39*(root.r-.54)+1.83*(pore.a-.5)+1.579*(pore.r-.54));
        half wet=smoothstep(.29,.734,fleck)*translucent;
        half3 deposit=lerp(half3(.086,.005,.002),half3(.017,.0014,.001),smoothstep(.71,1.44,fleck));
        tissue=lerp(tissue,tissue*half3(.866,.297,.232),smoothstep(.119,.51,fleck)*translucent);
        tissue=lerp(tissue,deposit*(.68+.62*root.r),wet);
        damp=lerp(damp,.927,wet);
    }
    // Reflective points are embedded in the iris and fall off at grazing angles.
    half nv=saturate(dot(N,V));
    half fresnel=1.-nv;
    fresnel*=fresnel;
    float3 tracer=w-_EyeLamp.xyz;
    float d2=.001+dot(tracer,tracer);
    half3 L=-tracer*rsqrt(d2);
    half aim=dot(-L,_LampAxis.xyz);
    float u=dot(tracer,_LampRight.xyz)/max(.03,dot(tracer,_LampAxis.xyz));
    float v=dot(tracer,cross(_LampAxis.xyz,_LampRight.xyz))/max(.03,dot(tracer,_LampAxis.xyz));
    half blocker=tex2D(_Occluders,float2(.5+u*.56,.5+v*.61)).r;
    half clear=lerp(.034,1.,smoothstep(-.42,.16,blocker*40.-sqrt(d2)));
    half beam=smoothstep(.85,.983,aim)*.325+smoothstep(.953,.998,aim)*.927+.066*saturate((aim-.78)*5.);
    half lamp=beam*_EyeLamp.w*clear*3.863/(1.+d2*.049);
    half ndl=dot(N,L);
    half scatter=saturate((ndl+.34)*.743);
    half frontal=lerp(saturate(ndl*.88+.12),scatter,translucent);
    half moistEdge=saturate(1.-abs(ndl)*1.31)*translucent;
    half3 lighting=i.bounce;
    lighting+=half3(1.,.956,.862)*lamp*frontal;
    lighting+=half3(.115,.022,.009)*lamp*moistEdge;
    lighting+=SignalIrradiance(w,N)*(1.-_LastSight);
   float3 shot=w-_ShotPosition.xyz;
    lighting+=half3(1.,.421,.125)*min(2.516,_ShotPosition.w/(.117+dot(shot,shot)))*(1.-_LastSight);
    half3 visible=lighting*tissue*(1.-fresnel*.283);
    half3 H=normalize(L+V);
    half ndh=saturate(dot(N,H));
    half tight=pow(ndh,lerp(29.,173.,damp));
    half glimmer=tight*lamp*frontal*(.011+damp*.053+glaze*.047);
    // Recessed soft tissue gets a broad, dim wet highlight. Keep a much
    // stronger reflection on the cornea, enamel and skin caught in the beam.
    half lining=saturate((.065-tissue.g)*23.)*smoothstep(.185,.245,rough)*(1.-smoothstep(.292,.34,rough));
    visible+=half3(.914,.871,.734)*glimmer*(1.-.948*lining);
    half edge=pow(saturate(dot(reflect(-V,N),_SunDir.xyz)),33.);
    visible+=half3(.43,.634,.823)*(.028+.114*damp)*(edge+.45*fresnel*fresnel)*(1.-.944*lining)*(1.-.856*_Emergency.y)*saturate(.31+7.*tissue.r);
    half eye=step(.993,rough);
    half3 shine=lerp(half3(.039,.031,.018),i.tint.rgb,saturate(nv*nv*1.413));
    // The milky reflector flashes back toward the light source. A narrow,
    // offset highlight on the black cornea survives a glance to the side.
    half returned=saturate(dot(V,L));
    returned*=returned;
    half retina=.173+min(2.58,lamp*(.17+1.712*returned*returned));
    visible=lerp(visible,shine*retina*(.951+.12*pore.r),eye);
    half cornea=1.-smoothstep(.087,.112,rough);
    visible+=half3(.93,.957,.99)*cornea*lamp*tight*tight*.714;
    float fog=(1-exp2(-max(0.,dist-2.)*_Haze.w*(1.39-.52*saturate(w.y*.31))));
    fog=saturate(fog*(.67+.48*smoothstep(12.,44.,dist)));
    visible=lerp(visible,_Haze.rgb*(.87+.23*max(0.,N.y))*(1.-.82*_Emergency.y),fog);
    return half4(max(0.,visible),1.);
 }
 ENDCG
 }
 }
}
