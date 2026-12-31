Shader "Acre/LowWater" {
 Properties {
  _Basin ("Room reflection", Cube) = "black" {}
  _FlowMap ("Cross current", 2D) = "gray" {}
  _StationBed ("Fixed silt and contact", 2D) = "white" {}
  _StationMix ("Contact interpolation", Float) = 0
  _Scupper ("West and east drain positions", Vector) = (100,100,100,100)
  _BoxMin ("Southwest extent", Vector) = (-10,0,-10,0)
  _BoxMax ("Northeast extent", Vector) = (10,5,10,0)
  _Source ("Capture position and gain", Vector) = (0,1,0,1)
  _Response ("Slope, reflection, turbidity, sheen", Vector) = (.082,.93,.56,1)
  _FanPlane ("Wheel offset, projection ratio, pane depth", Vector) = (0,0,0,100)
  _Under ("Silt colour", Color) = (.079,.137,.148,1)
 }
 SubShader {
  Tags {"Queue"="Transparent-66" "RenderType"="Transparent" "IgnoreProjector"="True"}
  Pass {
   Blend One OneMinusSrcAlpha
   ZWrite Off
   Cull Back
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_instancing
   #pragma target 3.5
   #include "UnityCG.cginc"
 #include "Signal.cginc"
   samplerCUBE _Basin;
   sampler2D _FlowMap;
   sampler2D _Occluders;
   sampler2D _StationBed;
   half _StationMix;
   float4 _BoxMin, _BoxMax, _Source, _FanPlane;
   float4 _Scupper, _SpillTime;
   half4 _SpindlePhase;
   float4 _WaterClock, _WaterRingA, _WaterRingB, _WaterRingC;
   float4 _EyeLamp, _LampAxis, _LampRight, _ShotPosition, _Emergency, _Haze;
   half4 _Under, _Response;
   struct Input {
      float4 vertex:POSITION;
      UNITY_VERTEX_INPUT_INSTANCE_ID
   };
   struct Pixel {
      float4 pos:SV_POSITION;
      float3 p:TEXCOORD0;
      UNITY_VERTEX_OUTPUT_STEREO
   };
   Pixel vert(Input a) {
      Pixel o;
      UNITY_SETUP_INSTANCE_ID(a);
      UNITY_INITIALIZE_OUTPUT(Pixel,o);
      UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
      o.p=mul(unity_ObjectToWorld,a.vertex).xyz;
      // Continuous phase across the spillway slabs keeps neighbouring
      // thresholds coincident as the water rises against the pump feet.
      float2 heave=sin(float2(o.p.x*.72+o.p.z*.532+_WaterClock.y*19.,
                               o.p.x*.25-o.p.z*1.13+_WaterClock.x*31.));
      o.p.y+=dot(heave,float2(.00245,.00192))*_WaterClock.z;
      o.pos=mul(UNITY_MATRIX_VP,float4(o.p,1));
      return o;
   }
   half2 ring(float2 wet, float4 q) {
      // Outer compression and two narrow backwash troughs from a boot or drip.
      float2 d=wet-q.xy;
      float r=sqrt(dot(d,d)+.0006);
      half t=(r-q.z)*6.9;
      half outer=saturate(1-abs(t));
      half inner=saturate(1-abs(t+1.36));
      return (d/r)*((outer*outer-.73*inner*inner)*q.w);
   }
   half2 turnPair(half2 a,half2 b) {
      return half2(a.x*b.x-a.y*b.y,a.x*b.y+a.y*b.x);
   }
   // Only rays meeting the glazed wall have a moving component. Seven
   // repetitions of the blade profile follow the physical rotor without
   // a second texture read, additional mesh, or planar reflection camera.
   half wheel(float3 ray) {
      half visibility=1.;
      UNITY_BRANCH if(ray.z>_FanPlane.w) {
         float2 d=ray.xy*_FanPlane.z+_FanPlane.xy;
         float rr=dot(d,d);
         UNITY_BRANCH if(rr<5.19 && rr>.112) {
            half2 arc=d*rsqrt(rr);
            half2 twice=turnPair(arc,arc);
            half2 fourth=turnPair(twice,twice);
            half2 sector=turnPair(turnPair(fourth,twice),arc);
            half blade=dot(sector,_SpindlePhase.xy);
            half limit=lerp(-.09,.807,saturate((rr-1.681)*.319));
            half shade=smoothstep(limit-.341,limit+.26,blade);
            half mask=smoothstep(.124,.242,rr)*(1-smoothstep(4.683,5.144,rr));
            visibility=1.-.749*shade*mask;
         }
      }
      return visibility;
   }
   // Each pump draws through a floor strainer. Only the three affected
   // rooms can enter this branch. The falling head damps the turbulence.
   half drawdown(float2 m,half standing,inout half2 slope) {
      half foamWeight=0.;
      UNITY_BRANCH if(_Scupper.x<50. && standing>.01) {
         bool east=m.x>0.;
         float2 d=m-(east?_Scupper.zw:_Scupper.xy);
         float rr=dot(d,d);
         half pull=(east?_SpillTime.w:_SpillTime.z)*standing;
         UNITY_BRANCH if(rr<3.12 && pull>.015) {
            float t=east?_SpillTime.y:_SpillTime.x;
            float radius=sqrt(rr+.0011);
            float2 radial=d/radius;
            float2 tangent=float2(-radial.y,radial.x)*(east?-1.:1.);
            half falloff=saturate(1.-rr*.323);
            half strength=pull*falloff*falloff;
            half core=saturate((.698-radius)*1.723);
            // A moving field, skewed into the collector. The wrapped flow
            // texture has a continuous derivative over its tile boundary.
            float2 q=d*3.711+slope*.126+float2(.414,-.216)*t;
            q+=(d*.761+tangent*(.622*radius))*core;
            half4 curl=tex2Dlod(_FlowMap,float4(q,0,.38));
            half sweep=frac(radius*1.636+t*1.316+curl.b*.424+slope.x*.49);
            half crest=1.-2.*abs(sweep*2.-1.);
            half2 later=curl.rg-.5;
            slope+=strength*(radial*(.31*crest+.71*core)+tangent*later.y*1.21+later*.81);
            half scum=smoothstep(.556,.833,.487*curl.a+.293*curl.g+.22*curl.b+.104*crest);
            half veil=1.-smoothstep(.091,.419,radius);
            foamWeight=strength*veil*(.062+.647*scum);
         }
      }
      return foamWeight;
   }
   half4 frag(Pixel a):SV_Target {
      UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(a);
      float3 p=a.p;
      float3 e=_WorldSpaceCameraPos-p;
      float l2=max(.001,dot(e,e));
      float dist=sqrt(l2);
      float3 v=e/dist;
      // Both eyes use the same height field in world coordinates.
      float2 m=p.xz;
      float2 drift=_WaterClock.xy;
      half level=saturate(_WaterClock.z);
      half wet=saturate(_WaterClock.w);
      half4 flow=tex2D(_FlowMap, m*float2(.178,.244)+drift);
      half4 curl=tex2D(_FlowMap, float2(m.y*.576,-m.x*.427)-drift.yx*.85);
      half2 bed=tex2D(_StationBed,m*(1./64.)+.5).rg;
      half silt=saturate(bed.g*1.31)*_StationMix;
      half footing=smoothstep(.131,.88,bed.r);
      float2 sides=min(_BoxMax.xz-m,m-_BoxMin.xz);
      half seam=smoothstep(.003,.667,min(sides.x,sides.y));
      half shore=seam*lerp(.24,1,footing);
      half2 slope=(flow.rg-.5)+.55*(curl.gb-.5);
      half froth=drawdown(m,wet,slope);
      half2 ripple=ring(m,_WaterRingA)+ring(m,_WaterRingB)+ring(m,_WaterRingC);
      half contact=dot(ripple,ripple);
      slope=(slope+ripple)*_Response.x*lerp(.41,1,level)*lerp(1,.42,smoothstep(3,24,dist));
      float3 n=normalize(float3(slope.x,1,slope.y));
      float3 r=reflect(-v,n);
      r.y=max(.019,r.y);
      // Project the actual pump-room captures onto their architecture. Using
      // the per-eye reflected ray avoids a monoscopic sliding surface.
      float3 extent=lerp(_BoxMin.xyz,_BoxMax.xyz,step(0.,r))-p;
      float3 limits=abs(extent)/max(abs(r),.001);
      float travel=min(limits.x,min(limits.y,limits.z));
      float3 dir=p+r*travel-_Source.xyz;
      half3 sampled=texCUBElod(_Basin,float4(dir,lerp(.47,1.88,saturate(dist*.046))+.32*curl.b+.31*(1.-shore))).rgb;
      sampled*=wheel(dir);
      sampled=lerp(half3(.017,.026,.028)*(.67+.48*flow.b),sampled,shore);
      half rim=1-saturate(dot(v,n));
      half face=lerp(.077,.863,rim*rim*rim);
      half reflected=face*_Response.y*lerp(.68,1,level)*lerp(.69,1,shore);
      half3 tint=_Under.rgb*(.51+.29*curl.g+.29*flow.b);
      tint=lerp(tint,half3(.031,.0028,.0018),silt*.724);
      tint*=lerp(.34,1.,footing);
      half night=1.-.91*_Emergency.y;
      float3 lightDelta=p-_EyeLamp.xyz;
      float lampSq=.003+dot(lightDelta,lightDelta);
      half angle=dot(lightDelta,_LampAxis.xyz);
      float2 proj=float2(dot(lightDelta,_LampRight.xyz),dot(lightDelta,cross(_LampAxis.xyz,_LampRight.xyz)))/max(.03,angle);
      half range=tex2D(_Occluders,.5+proj*float2(.56,.61)).r*40.;
      half occluded=smoothstep(-.33,.19,range-sqrt(lampSq));
      half lamp=smoothstep(.805,.995,angle*rsqrt(lampSq))*_EyeLamp.w*occluded/(1+lampSq*.155);
      float3 hit=_ShotPosition.xyz-p;
      half spark=_ShotPosition.w/(.43+.824*dot(hit,hit));
      half depth=lerp(.094,_Response.z,level)*(.78+.22*flow.w);
      half coverage=saturate(reflected+(1-reflected)*depth);
      half3 colour=sampled*(reflected*_Source.w*night);
      colour+=tint*depth*(night+lamp*1.43);
      colour+=half3(.027,.045,.057)*lamp*(.34+.62*level+.35*curl.r+contact*.41)*lerp(.36,1.,footing);
      colour+=half3(.192,.112,.032)*spark*(.5+.35*flow.x);
      colour+=half3(.047,.064,.072)*contact*lerp(.115,1,level)*(night+lamp);
      half skim=saturate((.41-footing)*4.71)*smoothstep(.53,.82,flow.b*.66+curl.g*.34);
      colour+=half3(.032,.026,.013)*skim*wet*(night+lamp);
      colour+=half3(.147,.186,.178)*froth*(night+.91*lamp);
      coverage=lerp(coverage,1.,froth*.61);
      UNITY_BRANCH if(_FuseA.w>0.)colour+=FuseGlint(p,n,v,_FuseA,.25)*(.51+.62*flow.x);
      UNITY_BRANCH if(_FuseB.w>0.)colour+=FuseGlint(p,n,v,_FuseB,.75)*(.51+.62*flow.x);
   half fog=saturate((dist-3.)*_Haze.w*.64);
      colour=lerp(colour,_Haze.rgb*night*coverage,fog);
      // The pump leaves low puddles in the slab joins, retaining reflected
      // emergency lamps after the column of water has dropped.
      half film=smoothstep(.27,.59,flow.a+.113*(curl.g-.5));
      half pool=lerp(.18+.69*film,1,wet)*_Response.w;
      return half4(max(0.,colour*pool),saturate(coverage*pool));
   }
   ENDCG
  }
 }
}
