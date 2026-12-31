Shader "Acre/Field"
{
 Properties { _Contact ("Soft shadow",2D)="white" {}  _Style ("Style",Float)=0 _Tint("Tint", Color)=(1,1,1,1) _Glow ("Glow",Float)=1 }
 SubShader {
 Tags { "RenderType"="Opaque" "Queue"="Geometry" }
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma target 3.5
 #pragma multi_compile_instancing
 #pragma multi_compile_local __ ACRE_TERRAIN ACRE_WEAVE
 #include "UnityCG.cginc"
 #include "Signal.cginc"
 UNITY_DECLARE_TEX2DARRAY(_GroundAlbedo);
 UNITY_DECLARE_TEX2DARRAY(_GroundNormal);
 sampler2D _Tissue;
 sampler2D _Ripstop;
 sampler2D _Contact;
 sampler2D _Print;
 sampler2D _Occluders;
 sampler2D _Footprint;
 #if defined(ACRE_WEAVE)
 samplerCUBE _GlassSurvey;
 #endif
 float4 _EyeLamp, _LampAxis, _LampRight, _ShotPosition, _Emergency;
 float4 _RemoteLamp0,_RemoteLamp1,_RemoteLamp2,_RemoteDir0,_RemoteDir1,_RemoteDir2;
 #include "BeamCut.cginc"
 float4 _Haze,_SunDir;
 half4 _AcreMains;
 half _Style,_Glow,_Rime;half4 _Tint;
 struct app {
   float4 pos:POSITION; half3 normal:NORMAL;float4 uv:TEXCOORD0;float4 irradiance:TEXCOORD1;float2 chart:TEXCOORD2;half4 color:COLOR;
   UNITY_VERTEX_INPUT_INSTANCE_ID
 };
 struct pix {
   float4 pos:SV_POSITION;
   float3 world:TEXCOORD0;half3 nor:TEXCOORD1;float3 tex:TEXCOORD2;
   half4 col:COLOR;half4 light:TEXCOORD3;float2 mapUV:TEXCOORD4;
   UNITY_VERTEX_OUTPUT_STEREO
 };
 half3 spot(float4 from, float4 axis, float4 reach, float3 p){
   float3 d=p-from.xyz;
   float sq=dot(d,d)+.001;
   float depth=dot(d,axis.xyz);
   half aim=saturate((depth*rsqrt(sq)-.86)*9);
   half open=BeamTransmission(d,axis,reach);
   return half3(.83,.89,1.0)*(open*aim*aim*from.w*2.1/(1+sq*.115));
 }
 pix vert(app v) {
   pix o;UNITY_SETUP_INSTANCE_ID(v);UNITY_INITIALIZE_OUTPUT(pix,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
   o.pos=UnityObjectToClipPos(v.pos);
   o.world=mul(unity_ObjectToWorld,v.pos).xyz;
   o.nor=UnityObjectToWorldNormal(v.normal);
   o.tex=v.uv.xyz;o.mapUV=v.chart;
   o.col=half4(GammaToLinearSpace(v.color.rgb)*_Tint.rgb,v.color.a);
   float3 p=o.world;
   #ifdef ACRE_TERRAIN
     o.light=v.irradiance;
     // Only the farm opts into circuit codes. Lamp power multiplies the
     // stationary contribution here, before any of the players' lights.
     if(v.irradiance.w<-.5){
       half4 circuit=saturate(1.-abs(v.irradiance.w+half4(1.,2.,3.,4.)));
       half blackout=dot(circuit,_AcreMains);
       o.light.rgb*=1.-.937*blackout;
       o.light.w=.035;
       o.col.rgb*=1.-.982*blackout*step(.991,v.color.a);
     }
   #else
     half indoor=step(p.z,-60.0);
     half edge=saturate(max(abs(p.x),abs(p.z+77)*.9)*.15);
     half3 hangar=lerp(half3(.53,.49,.407),half3(.16,.171,.164),edge);
     half3 yard=half3(.065,.09,.12)+half3(.218,.126,.045)*saturate(1-abs(p.x)*.08)*saturate(1-abs(p.z-13)*.14);
     // The officer and rack weapons stand under one bank. Use its real
     // position on moving meshes so their orientation matters.
     float3 unit=float3(-.31,2.81,-76.4)-p;
     half upFace=saturate(dot(normalize(unit),o.nor));
     half pool=1./(1.+.53*dot(unit,unit));
     hangar*=.42+.59*saturate(o.nor.y*.53+.5);
     hangar+=half3(1.82,1.62,1.16)*pool*upFace;
     hangar+=half3(.128,.202,.248)*saturate(o.nor.z)*saturate((p.z+79)*.28);
     o.light=half4(lerp(yard,hangar,indoor),1-indoor);
   #endif
   [branch] if (_RemoteLamp0.w>0)o.light.rgb+=spot(_RemoteLamp0,_RemoteDir0,_RemoteReach0,p);
   [branch] if (_RemoteLamp1.w>0)o.light.rgb+=spot(_RemoteLamp1,_RemoteDir1,_RemoteReach1,p);
   [branch] if (_RemoteLamp2.w>0)o.light.rgb+=spot(_RemoteLamp2,_RemoteDir2,_RemoteReach2,p);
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
    half lightMask=tex2D(_Contact,i.mapUV).r;
    half2 runoff=0;
    [branch]if(i.tex.z< -3.5){
      // Farm safety glass. The mineral deposits and reinforced mesh stay on
      // the frame while the diffuse view through the pane has binocular depth.
      bool service=abs(n.z)>.65;
      float2 pane=service?w.xy:w.zy;
      float2 grainUV=pane*float2(.643,.307);
      half2 grain=tex2D(_Tissue,grainUV).gb;
      half streak=tex2D(_Tissue,pane*float2(2.98,.207)).g;
      float2 room=pane-.834*(service?V.xy:V.zy)/max(.33,abs(service?V.z:V.x));
      room+=(grain-.46)*float2(.108,.073);
      half inside=service?step(n.z,0.):step(0.,w.x*n.x);
      half pump=step(w.x,0.);
      half away=step(0.,w.z);
      float center=service?-19.69:lerp(-6.53,2.71,away)+lerp(-.65,.53,pump);
      float2 d=room-float2(center,service?2.21:2.68);
      d*=float2(.976,2.09);
      half glow=exp2(-dot(d,d));
      half track=smoothstep(.038,.294,abs(frac(room.x*.762+.054*room.y)-.5));
      half skyline=smoothstep(1.19,2.83,room.y+.154*grain.x);
      half2 wireCell=abs(frac(float2(pane.x+pane.y,pane.x-pane.y)*6.37)-.5);
      half aa=min(.48,.74*fwidth(pane.x)*6.37);
      half wire=smoothstep(.014-aa,.039+aa,min(wireCell.x,wireCell.y));
      half3 fill=lerp(half3(.104,.127,.116),half3(.141,.104,.06),pump);
      half strength=lerp(.34,.951,abs(pump-away));
      half3 diff=half3(.009,.012,.011)+fill*strength*(.17+.57*skyline+.227*track+1.361*glow);
      half3 sky=half3(.008,.015,.021)+half3(.071,.084,.091)*skyline*(.51+.48*track);
      half circuit=service?_AcreMains.w:(w.z>10.?_AcreMains.z:lerp(_AcreMains.y,_AcreMains.x,pump));
      diff=lerp(diff*(1.-.877*circuit),sky,inside);
      diff*=.328+.669*grain.x+.323*grain.y+.325*streak;
      diff*=.61+.39*wire;
      diff*=.63+.37*smoothstep(1.383,1.967,w.y+.19*streak);
      diff+=half3(.028,.031,.034)*pow(1.-saturate(dot(V,n)),2.);
      albedo=diff*albedo;
      luminous=.768;
      rough=.39;
    }else if(i.tex.z< -2.5){
      // Translucent wired glass. Fogged figures in the next room sit on a
      // separate, parallax-correct depth plane behind the fixed lattice.
      float2 glass=w.xy;
      half2 grit=tex2D(_Tissue,glass*half2(.81,.236)).gb;
      float2 room=glass-.81*V.xy/max(.38,-V.z)+(grit.x-.5)*.064;
      half2 phase=abs(frac(float2(glass.x+glass.y,glass.x-glass.y)*12.)-.5);
      half aa=min(.41,.74*fwidth(glass.x)*12.);
      half wire=smoothstep(.025-aa,.038+aa,min(phase.x,phase.y));
      half2 e=(room-float2(-1.87,2.62))*float2(1.05,4.13);
      half underglow=exp2(-dot(e,e));
      half rack=smoothstep(.17,.42,abs(frac(room.x*.94)-.5));
      half shade=smoothstep(1.04,2.81,room.y+.12*grit.y);
      half3 diff=half3(.026,.038,.038)+half3(.098,.143,.148)*(shade*(.6+.4*rack));
      diff+=half3(.33,.386,.341)*underglow;
      diff*=.53+.69*grit.x+.26*grit.y;
      diff*=.66+.34*wire;
      diff*=.62+.38*saturate((w.y-1.02)*2.48);
      diff+=half3(.028,.029,.022)*pow(1.-saturate(dot(V,n)),2.);
      albedo=diff*albedo;
      luminous=1;
    }else if(i.tex.z< -1.5){
      albedo*=tex2D(_Print,i.tex.xy).rgb*(.77+.46*tex2D(_Tissue,w.xy*.66+w.z*.17).r)*(1.-.36*saturate(n.y));
    }else if(i.tex.z>-.5){
      half3 base=UNITY_SAMPLE_TEX2DARRAY(_GroundAlbedo,i.tex).rgb;
      half3 nm=UNITY_SAMPLE_TEX2DARRAY(_GroundNormal,i.tex).xyz*2-1;
      half2 stainUV=half2(w.x*.189+w.z*.121,w.y*.31+w.z*.07);
      half2 age=tex2D(_Tissue,stainUV).gb;
      // Only the shoulders of the farm lanes use layer 7.25. Texture arrays
      // pick clay (7) while the fourth vertex channel carries its coverage.
      // Break the edge with pigment noise, keeping either endpoint exact.
      [branch] if(i.tex.z>7.08 && i.tex.z<7.4){
          float3 edgeUV=float3(i.tex.xy,5.);
          half3 stones=UNITY_SAMPLE_TEX2DARRAY(_GroundAlbedo,edgeUV).rgb;
          half3 detailN=UNITY_SAMPLE_TEX2DARRAY(_GroundNormal,edgeUV).xyz*2-1;
          half clay=saturate(rough*1.0625);
          half wear=(age.x-.5)*.93+(age.y-.5)*.57+(base.g-stones.g)*1.12;
          clay=saturate(clay+wear*clay*(1.-clay)*3.52);
          base=lerp(stones,base,clay);
          nm=lerp(detailN,nm,clay);
          rough=lerp(.697,.576,clay);
      }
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
      albedo*=base*1.85;
      // Broken patina and tide marks on exposed faces. Keep all dirt surface-locked.
      half lower=saturate(1.06-w.y*1.04+1.38*(age.x-.49))*(1-abs(i.nor.y));
      albedo*= (0.77+age.y*.43)*(1.-lower*half3(.49,.52,.56));
      if (i.tex.z>9.5 && i.tex.z<10.5){
          half rust=smoothstep(.56,.81,age.y*.515+base.r*.518+.18*lower);
          albedo=lerp(albedo*half3(1.27,1.04,.87),half3(.049,.032,.016)*(.53+age.x),rust*.58);
      }
      rough=clamp(rough*(.88+base.g*.23),.115,.96);
      if (i.tex.z>4.5 && i.tex.z<7.5) {
         half a=tex2D(_Tissue,w.xz*.057).g*.75+tex2D(_Tissue,w.xz*.214).b*.25;
         albedo*=.36+a*1.12;
         half mud=saturate((.43-a)*8.);
         if (i.tex.z>6.5 && i.tex.z<7.5 && w.z<14.5 && abs(w.x)<3.){
            // Ruts bend up the lane. The water catches the sky between broken edges.
            float track=w.x+.38*sin(w.z*.29)+.13*sin(w.z*1.06)+.36;
            half s=abs(abs(track)-.93)+(age.y-.5)*.19;
            half trackMask=1-smoothstep(.138,.314,s);
            half groove=saturate(2.5*sin(28*w.z+17*s));
            albedo*=1.-trackMask*(.42+.2*groove);
            mud=max(mud,trackMask*saturate((.56-a)*6.));
         }
         // Water drains off the sides of the ditch. Keep the peaty banks
         // damp but stop the sky reflection from climbing over their crowns.
         half bank=step(23.71,w.x)*step(abs(w.z),26.)*saturate((w.y+.047)*5.82);
         mud*=1.-.944*bank;
         rough=lerp(rough,.14,mud);
         n=normalize(lerp(n,i.nor,mud*.72));
         // Farm drainage cut. Low points of the clay hold shallow water.
         // Keep the edge irregular and move the reflection, not the floor.
         [branch] if(w.x>23.77 && w.x<27.37 && w.y<-.047 && abs(w.z)<26. && i.nor.y>.73){
            half pool=saturate((-.093-w.y)*52.+(age.y-.48)*1.611+(a-.51)*1.271);
            float2 uv=w.xz*float2(1.714,.84)+float2(-.089,.163)*_Time.y;
            half2 wave=tex2D(_Tissue,uv).gb-.5;
            // Decorrelate neighbouring drops and leave a pause between rings.
            // Deriving phase from a fixed patch preserves the same surface
            // point in both eyes without keeping any screen-space history.
            float2 cell=w.xz*2.42;
            float2 key=frac(floor(cell)*float2(.3192,.1813));
            float id=frac((key.x+4.13)*(key.y+2.48)*6.87);
            float phase=frac(id+_Time.y*(.843+.81*key.y))*1.36;
            half2 local=frac(cell)-.5+(half2(frac(id*12.95),frac(id*18.37))-.5)*.347;
            half radius=length(local);
            half edge=radius-phase*.302;
            half ring=(saturate(1.-abs(edge)*27.)-.722*saturate(1.-abs(edge+.061)*24.))*saturate(1.-phase);
            half3 swell=normalize(half3(wave.x*.274+local.x*ring*1.48,1.,wave.y*.221+local.y*ring*1.48));
            n=normalize(lerp(n,swell,pool));
            albedo=lerp(albedo,half3(.019,.021,.017)*(.733+wave.x*.529),pool*.932);
            rough=lerp(rough,.108,pool);
            runoff=half2(pool,saturate(ring)*saturate(1.64-radius*3.));
         }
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
    #if !defined(ACRE_WEAVE)
       // Moisture nucleates on the lower shell first. Break the snow line
       // up with the shell's pores so the freeze reads in peripheral vision.
       [branch] if(_Rime>.0001){
          half pocket=dot(detail,half3(.25,.5,.25))-.5;
          half2 cell=tex2D(_Tissue,i.tex.xy*float2(4.48,3.54)+pocket*.163).gb;
          half elevation=i.tex.y*.822+(w.y-.57)*.25;
          half edge=_Rime*1.395-.214-elevation+.484*pocket+.15*(cell.x-.5)+.12*(weave-.5);
          half cover=smoothstep(-.063,.066,edge);
          half fleck=smoothstep(.43,.83,cell.y*.686+micro.g*.314);
          half cold=cover*(.847+.133*fleck);
          half mottling=saturate(.434+.92*pocket+.41*cell.x);
          half3 ice=lerp(half3(.097,.156,.176),half3(.424,.59,.61),mottling);
          ice+=half3(.084,.117,.132)*(fleck+max(0.,1.-abs(edge)*12.));
          albedo=lerp(albedo,ice,cold);
          rough=lerp(rough,.172+.469*fleck,cold);
          n=normalize(n+half3(cell.x-.5,micro.b-.5,cell.y-.5)*cold*.394);
       }
    #endif
    #if defined(ACRE_WEAVE)
       // Woven highlights and scuffs stay on the cloth while the arms move.
       half4 yarn=tex2D(_Ripstop,i.tex.xy*8.4);
       half cloth=saturate((rough-.43)*4.6)*(1-luminous);
       half tooth=(yarn.a-.576)*.72+(yarn.b-.5)*.68;
       half wear=saturate(4*(yarn.b-.58)+micro.g-.65);
       n=normalize(n+half3(yarn.x-.5,yarn.y-.5,(yarn.x-yarn.y)*.54)*(.294*cloth));
       albedo*=1+cloth*tooth;
       albedo+=cloth*wear*half3(.012,.010,.007);
       rough=saturate(rough+cloth*(.118*tooth-.043*wear));
    #endif
   #endif
   float3 dl=w-_EyeLamp.xyz;
   float ls=.001+dot(dl,dl);
   half3 L=dl*rsqrt(ls);
   half aim=dot(L,_LampAxis.xyz);
   half f=saturate((aim-.815)*5.6);
   half spill=smoothstep(.847,.982,aim);
   half core=smoothstep(.954,.9987,aim);
   float invAxis=rcp(max(.03,dot(dl,_LampAxis.xyz)));
   float2 shadowRay=float2(dot(dl,_LampRight.xyz),dot(dl,cross(_LampAxis.xyz,_LampRight.xyz)))*invAxis;
   half blocker=tex2D(_Occluders,.5+shadowRay*float2(.56,.61)).r;
   half occlusion=lerp(.035,1,smoothstep(-.42,.16,blocker*40.-sqrt(ls)));
   half cone=(spill*.328+core*.971+.048*f)*_EyeLamp.w*occlusion;
   half lamp=cone*4.25/(1+ls*.047);
   half ldiff=saturate(dot(-L,n)*.82+.18);
   half front=lerp(ldiff,saturate(ldiff*.817+.183),skin);
   half hemi=saturate(.55+.45*n.y);
   half3 amb=i.light.rgb*(.57+.62*hemi);
   half moon=saturate(dot(n,_SunDir.xyz));
   amb+=half3(.105,.131,.156)*moon*i.light.w;
   amb*=lerp(.77,1.0,step(w.z,-60.0));
   amb+=(_Emergency.x*half3(.29,.42,.54))*i.light.w*hemi;
   amb*=1-.843*_Emergency.y;
   #ifdef ACRE_TERRAIN
     amb*=lightMask;
     ground*=.36+.64*lightMask;
   #endif
   half3 illum=amb*ground+half3(.98,.955,.865)*lamp*front*(.71+.29*ground);
   float3 fire=w-_ShotPosition.xyz;
   half flash=_ShotPosition.w/(.1+dot(fire,fire));
   illum+=half3(1,.42,.118)*min(2.8,flash);
   illum+=SignalIrradiance(w,n)*(.63+.37*ground);
   half3 col=albedo*illum;
   col*=1.-skin*.47*smoothstep(.54,.91,1.-abs(n.y))*saturate(1.-dot(n,V));
   half rim=1-saturate(dot(n,V));rim*=rim;
   half refl=saturate(dot(reflect(-V,n),_SunDir.xyz));
   half gloss=1-rough;
   half wet=pow(saturate(dot(reflect(L,n),V)),lerp(11.0,104.0,gloss));
   col+=half3(.80,.9,1)*(gloss*(rim*rim*(.051+moon*.12)+pow(refl,26.)*.31*i.light.w)+moon*.015)*(.38+.62*i.light.w)*ground*(1.-.62*_Emergency.y);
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
     half3 sheen=lerp(skyLight*.353,skyLight*.71+softbox*half3(.433,.445,.413)+side*half3(.144,.064,.019),station);
     col+=sheen*(.226+.66*rim)*metal;
     col+=kit*half3(.003,.005,.007)*saturate(n.y+.22)*station;
     col+=half3(.009,.015,.022)*rim*kit*(.28+.72*station);
     col+=half3(.042,.021,.012)*kit*station*saturate(n.x*.89+.03)*saturate(rim*1.7+.12);
     col+=half3(.075,.052,.037)*wet*skin*front*lamp*gloss;
     #if defined(ACRE_WEAVE)
       // Lens film is the only garment material tagged 15/255. The same
       // four baked captures serve both eyes. No live reflection camera.
       [branch] if(abs(i.col.a-.058824)<.0019){
         half3 rn=normalize(i.nor);
         half3 ray=reflect(-V,rn);
         half angle=1.-saturate(dot(V,rn));
         half lobe=angle*angle;
         half blur=clamp(.34+.42*dist+1.78*abs(micro.r-.49),.6,3.2);
         half3 env=texCUBElod(_GlassSurvey,half4(ray,blur)).rgb;
         half frost=1.-smoothstep(.03,.42,rn.y);
         half3 film=lerp(half3(1.0,.799,.57),half3(.6,.86,1.02),saturate(2.38*lobe+.146+.12*rn.y));
         half silver=.63+.238*lobe+.14*(1.-frost);
         col=col*.55+env*film*silver*(1.-.76*_Emergency.y)+half3(.014,.019,.02)*lobe;
         col+=half3(.88,.833,.679)*wet*lamp*.063;
       }
     #endif
   #endif
   #ifdef ACRE_TERRAIN
    // Broken sky and isolated lamps reflected in shallow water.
    if(i.tex.z>4.5 && i.tex.z<7.5 && w.y<.09 && rough<.47){
        half3 reflected=reflect(-V,n);
        half fresnel=(.004+.042*rim*rim)*saturate((.45-rough)*3.5)*ground;
        half glare=pow(saturate(dot(reflected,normalize(float3(-.4,4.,13.)-w))),70.);
        col+=(half3(.647,.777,.867)*(.34+.6*saturate(reflected.y*3))+half3(5.1,3.14,1.57)*glare)*fresnel*(1.-.92*_Emergency.y);
        [branch] if(runoff.x>.001){
           // The open strip between the poultry house and windbreak catches
           // more sky than the banks. Only a broken crest catches the lamp.
           half skyGap=saturate(.091+1.839*reflected.y-.836*abs(reflected.x));
           half skim=(.012+.079*rim*rim)*(.19+.81*skyGap);
           half drip=runoff.y*(.017+.021*min(lamp,2.7))*saturate(2.-dist*.329);
           col+=half3(.567,.718,.81)*(skim+drip)*runoff.x*(.537+.463*ground)*(1.-.912*_Emergency.y);
        }
    }
   #endif
   col=lerp(col,albedo*_Glow*(1.15+_Emergency.x*.1),luminous);
   float fog=(1-exp2(-max(0.,dist-2.)*_Haze.w*(1.39-.52*saturate(w.y*.31))));
   fog*=w.z<-60?.078:1;
   fog=saturate(fog*(.67+.48*smoothstep(12.,44.,dist)));
   // Shallow ground mist sinks into the hollows outside. The small height
   // integral fades at doors instead of filling lit rooms with grey air.
   [branch] if(w.z>-55. && i.light.w>.4 && dist>5.){
      half mist=tex2D(_Tissue,(w.xz+_WorldSpaceCameraPos.xz)*.027+float2(.003,-.0015)*_Time.y).g;
      half shallow=saturate((1.75-w.y)*.61+mist-.53);
      fog+=shallow*saturate((dist-5.)*.051)*(.103+.524*mist*mist);
   }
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
