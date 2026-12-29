Shader "Acre/Field"
{
 Properties { _Style ("Style",Float)=0 _Tint("Tint", Color)=(1,1,1,1) _Glow ("Glow",Float)=1 }
 SubShader {
 Tags { "RenderType"="Opaque" "Queue"="Geometry" }
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma target 3.5
 #pragma multi_compile_instancing
 #pragma multi_compile_local __ ACRE_TERRAIN
 #include "UnityCG.cginc"
 UNITY_DECLARE_TEX2DARRAY(_GroundAlbedo);
 UNITY_DECLARE_TEX2DARRAY(_GroundNormal);
 sampler2D _Tissue;
 sampler2D _Occluders;
 sampler2D _Footprint;
 float4 _EyeLamp, _LampAxis, _LampRight, _ShotPosition, _Emergency;
 float4 _RemoteLamp0,_RemoteLamp1,_RemoteLamp2,_RemoteDir0,_RemoteDir1,_RemoteDir2;
 float4 _Haze,_SunDir;
 half _Style,_Glow;half4 _Tint;
 struct app {
   float4 pos:POSITION; half3 normal:NORMAL;float4 uv:TEXCOORD0;float4 irradiance:TEXCOORD1;half4 color:COLOR;
   UNITY_VERTEX_INPUT_INSTANCE_ID
 };
 struct pix {
   float4 pos:SV_POSITION;
   float3 world:TEXCOORD0;half3 nor:TEXCOORD1;float3 tex:TEXCOORD2;
   half4 col:COLOR;half4 light:TEXCOORD3;
   UNITY_VERTEX_OUTPUT_STEREO
 };
 half3 spot(float4 from, float4 axis, float3 p){
   float3 d=p-from.xyz;
   float sq=dot(d,d)+.001;
   half aim=saturate((dot(d*rsqrt(sq),axis.xyz)-.86)*9);
   return half3(.83,.89,1.0)*(aim*aim*from.w*2.1/(1+sq*.115));
 }
 pix vert(app v) {
   pix o;UNITY_SETUP_INSTANCE_ID(v);UNITY_INITIALIZE_OUTPUT(pix,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
   o.pos=UnityObjectToClipPos(v.pos);
   o.world=mul(unity_ObjectToWorld,v.pos).xyz;
   o.nor=UnityObjectToWorldNormal(v.normal);
   o.tex=v.uv.xyz;
   o.col=half4(GammaToLinearSpace(v.color.rgb)*_Tint.rgb,v.color.a);
   float3 p=o.world;
   #ifdef ACRE_TERRAIN
     o.light=v.irradiance;
   #else
     half indoor=step(p.z,-60.0);
     half edge=saturate(max(abs(p.x),abs(p.z+77)*.9)*.15);
     half3 hangar=lerp(half3(.70,.82,.86),half3(.28,.36,.4),edge);
     half3 yard=half3(.065,.09,.12)+half3(.218,.126,.045)*saturate(1-abs(p.x)*.08)*saturate(1-abs(p.z-13)*.14);
     o.light=half4(lerp(yard,hangar,indoor),1-indoor);
   #endif
   [branch] if (_RemoteLamp0.w>0)o.light.rgb+=spot(_RemoteLamp0,_RemoteDir0,p);
   [branch] if (_RemoteLamp1.w>0)o.light.rgb+=spot(_RemoteLamp1,_RemoteDir1,p);
   [branch] if (_RemoteLamp2.w>0)o.light.rgb+=spot(_RemoteLamp2,_RemoteDir2,p);
   return o;
 }
 half4 frag(pix i):SV_Target {
   UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
   float3 w=i.world;
   half3 n=normalize(i.nor);
   float3 toEye=_WorldSpaceCameraPos-w;
   float dist=max(.001,length(toEye));
   half3 V=toEye/dist;
   half3 albedo=i.col.rgb;
   half rough=i.col.a;
   half luminous=step(.991,rough);
   half skin=0;
   half ground=1;
   #ifdef ACRE_TERRAIN
    [branch]if(i.tex.z>-.5){
      half3 base=UNITY_SAMPLE_TEX2DARRAY(_GroundAlbedo,i.tex).rgb;
      half3 nm=UNITY_SAMPLE_TEX2DARRAY(_GroundNormal,i.tex).xyz*2-1;
      [branch] if(w.y<.195 && w.z> -31.5 && w.z<31.5 && abs(w.x)<31.5){
          half2 floorData=tex2D(_Footprint,w.xz*(1.0/64.)+.5).rg;
          half contact=saturate((.195-w.y)*5.75);
          ground=lerp(1.,floorData.r,contact);
          half stain=floorData.g*contact*saturate(2*n.y-.62);
          albedo=lerp(albedo,half3(.065,.0071,.0046)*(.55+base.r),saturate(stain*1.68));
          rough=lerp(rough,.22,stain);
      }
      half3 ax=abs(n.y)>.7?half3(1,0,0):normalize(cross(half3(0,1,0),n));
      half3 ay=cross(n,ax);
      n=normalize(n+(nm.x*ax+nm.y*ay)*.65);
      albedo*=base*1.72;
      rough=clamp(rough*(.88+base.g*.23),.115,.96);
      if (i.tex.z>4.5 && i.tex.z<7.5) {
         half a=tex2D(_Tissue,w.xz*.057).g;
         albedo*=.36+a*1.12;
         rough=lerp(rough,.19,saturate((.44-a)*7));
      }
    }
   #else
    skin=step(.5,_Style)*(1-step(1.5,_Style));
    half3 detail=tex2D(_Tissue,i.tex.xy*lerp(3.0,1.18,skin)).rgb;
    half3 micro=tex2D(_Tissue,i.tex.xy*6.8).rgb;
    half weave=micro.r;
    // Broad wear is object-locked and both scales use the same mipmapped texture.
    half kit=step(1.5,_Style);
    half glint=1-smoothstep(.16,.76,rough);
    half hard=step(2.5,_Style);
    half abrasive=lerp(weave-.5,micro.g-.5,hard);
    albedo*=1+kit*((detail.b-.5)*.34+abrasive*.324);
    rough=lerp(saturate(rough+kit*abrasive*.135),rough,luminous);
    albedo*=lerp(half3(.79,.78,.75)+detail.r*.33+weave*.11,
      half3(.17,.15,.142)+detail.g*.758+detail.b*half3(.18,.21,.235)+weave*.311+micro.g*.321+micro.b*.178,skin);
    n=normalize(n+half3(detail.r-.5,detail.b-.5,weave-.5)*lerp(.145,.412,skin)*(1-glint*kit*.782));
   #endif
   float3 dl=w-_EyeLamp.xyz;
   float ls=.001+dot(dl,dl);
   half3 L=dl*rsqrt(ls);
   half aim=dot(L,_LampAxis.xyz);
   half f=saturate((aim-.815)*5.6);
   half spill=smoothstep(.847,.982,aim);
   half core=smoothstep(.954,.9987,aim);
   float u=dot(dl,_LampRight.xyz)/max(.03,dot(dl,_LampAxis.xyz));
   half blocker=tex2D(_Occluders,float2(.5+u*.56,.5)).r;
   half occlusion=lerp(.035,1,smoothstep(-.42,.16,blocker*40.-sqrt(ls)));
   half cone=(spill*.328+core*.971+.048*f)*_EyeLamp.w*occlusion;
   half lamp=cone*4.7/(1+ls*.047);
   half ldiff=saturate(dot(-L,n)*.82+.18);
   half front=lerp(ldiff,saturate(ldiff*.817+.183),skin);
   half hemi=saturate(.55+.45*n.y);
   half3 amb=i.light.rgb*(.57+.62*hemi);
   half moon=saturate(dot(n,_SunDir.xyz));
   amb+=half3(.079,.122,.189)*moon*i.light.w;
   amb*=lerp(.77,1.0,step(w.z,-60.0));
   amb+=(_Emergency.x*half3(.29,.42,.54))*i.light.w*hemi;
   amb*=1-.843*_Emergency.y;
   half3 illum=amb*ground+half3(.98,.955,.865)*lamp*front*(.71+.29*ground);
   float3 fire=w-_ShotPosition.xyz;
   half flash=_ShotPosition.w/(.1+dot(fire,fire));
   illum+=half3(1,.42,.118)*min(2.8,flash);
   half3 col=albedo*illum;
   col*=1.-skin*.47*smoothstep(.54,.91,1.-abs(n.y))*saturate(1.-dot(n,V));
   half rim=1-saturate(dot(n,V));rim*=rim;
   half refl=saturate(dot(reflect(-V,n),_SunDir.xyz));
   half gloss=1-rough;
   half wet=pow(saturate(dot(reflect(L,n),V)),lerp(11.0,104.0,gloss));
   col+=half3(.70,.85,1)*(gloss*(rim*rim*(.051+moon*.12)+pow(refl,26.)*.31*i.light.w)+moon*.015)*(.38+.62*i.light.w)*ground*(1.-.62*_Emergency.y);
   col+=half3(1,.96,.84)*lamp*(.012+gloss*.105)*wet*front;
   col+=half3(.04,.006,.002)*skin*lamp*rim*front;
   #ifndef ACRE_TERRAIN
     // The station's cool strip lights and amber window catch the curved faceplate.
     // In the yard they give way to a much dimmer reflection of the night sky.
     half3 r=reflect(-V,n);
     half station=1-i.light.w;
     half panel=1-smoothstep(.038,.114,abs(r.y-.571));
     half side=1-smoothstep(.043,.169,abs(r.x+.712));
     half backdrop=saturate(.6+r.y);
     half metal=kit*gloss*gloss;
     half softbox=panel*saturate(1.21-abs(r.x));
     half3 skyLight=half3(.182,.264,.338)*backdrop;
     half3 sheen=lerp(skyLight*.353,skyLight+softbox*half3(.368,.53,.613)+side*half3(.144,.064,.019),station);
     col+=sheen*(.397+.81*rim)*metal;
     col+=kit*half3(.011,.017,.023)*saturate(n.y+.22)*station;
     col+=half3(.017,.028,.041)*rim*kit*(.28+.72*station);
     col+=half3(.042,.021,.012)*kit*station*saturate(n.x*.89+.03)*saturate(rim*1.7+.12);
     col+=half3(.075,.052,.037)*wet*skin*front*lamp*gloss;
   #endif
   col=lerp(col,albedo*_Glow*(1.15+_Emergency.x*.1),luminous);
   float fog=(1-exp2(-max(0.,dist-2.)*_Haze.w*(1.39-.52*saturate(w.y*.31))));
   fog*=w.z<-60?.22:1;
   col=lerp(col,_Haze.rgb*(.87+.23*max(0,n.y))*(1-.82*_Emergency.y),saturate(fog));
   #ifdef ACRE_TERRAIN
    col*=1-.89*luminous*_Emergency.y;
   #endif
   return half4(max(0,col),1);
 }
 ENDCG
 }
 }
}
