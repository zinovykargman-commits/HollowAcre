Shader "Acre/LowWaterLens" {
 Properties {
  _Glass ("Condensate",2D)="gray"{}
 }
 SubShader {
  Tags {"Queue"="Geometry" "RenderType"="Opaque"}
  Pass {
   Cull Back ZWrite On
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_instancing
   #pragma target 3.5
   #include "UnityCG.cginc"
   sampler2D _Glass;
   float4 _Emergency,_Haze;
   struct App {
      float4 pos:POSITION;
      float2 uv:TEXCOORD0;
      UNITY_VERTEX_INPUT_INSTANCE_ID
   };
   struct Pixel {
      float4 pos:SV_POSITION;
      float2 uv:TEXCOORD0;
      float3 surfacePosition:TEXCOORD1;
      UNITY_VERTEX_OUTPUT_STEREO
   };
   Pixel vert(App v){
      Pixel o;
      UNITY_SETUP_INSTANCE_ID(v);
      UNITY_INITIALIZE_OUTPUT(Pixel,o);
      UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
      o.surfacePosition=mul(unity_ObjectToWorld,v.pos).xyz;
      o.pos=UnityObjectToClipPos(v.pos);
      o.uv=v.uv;
      return o;
   }
   half4 frag(Pixel i):SV_Target{
      UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
      float2 uv=i.uv;
      float3 dir=i.surfacePosition-_WorldSpaceCameraPos;
      float range=length(dir);
      float2 outer=uv+.371*dir.xy/max(.21,dir.z);
      half3 frost=tex2D(_Glass,uv*2.238).rgb;
      half rain=tex2D(_Glass,uv*float2(3.614,.711)).g;
      // Condensate stays on the pane. Two gantry webs and a failed lattice
      // sit in a second plane beyond the grille with correct binocular parallax.
      outer+=(frost.gb-.47)*.056;
      half span=.94*outer.y-.11*outer.x;
      half girder=1.-smoothstep(.061,.134,abs(span-.238));
      half support=1.-smoothstep(.076,.156,abs(outer.x+.298*outer.y-.375));
      half3 steel=half3(.029,.046,.047);
      half3 blue=lerp(half3(.089,.184,.203),half3(.392,.657,.704),smoothstep(-1.153,.788,span));
      blue=lerp(blue,steel,saturate(girder+support)*.684);
      half soft=exp2(-dot(outer-float2(-.64,-.13),outer-float2(-.64,-.13))*2.41);
      blue+=half3(.178,.227,.204)*soft;
      half rim=saturate(dot(uv,uv));
      half2 grid=abs(frac(float2(uv.x+uv.y,uv.x-uv.y)*24.337)-.5);
      half aa=min(.514,.791*fwidth(uv.x)*24.337);
      half wire=smoothstep(.019-aa,.039+aa,min(grid.x,grid.y));
      blue*=.223+.314*frost.g+.41*frost.b+.274*rain;
      blue*=lerp(.647,1.,wire)*(1.-.44*rim*rim)*(.81+.19*smoothstep(-1.,-.413,uv.y));
      blue*=1.-.49*_Emergency.y;
      return half4(lerp(blue,_Haze.rgb,saturate(1.-exp2(-max(0.,range-3.)*_Haze.w*.65))),1.);
   }
   ENDCG
  }
 }
}
