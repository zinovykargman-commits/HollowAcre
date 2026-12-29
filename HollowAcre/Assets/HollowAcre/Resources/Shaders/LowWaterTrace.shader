Shader "Acre/LowWaterTrace" {
 SubShader {
  Tags {"Queue"="Transparent-10" "RenderType"="Transparent" "IgnoreProjector"="True"}
  Pass {
   Cull Off ZWrite Off
   Blend One OneMinusSrcAlpha
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.5
   #pragma multi_compile_instancing
   #include "UnityCG.cginc"
   float4 _StationTime,_Emergency,_SpillTime,_EyeLamp,_LampAxis;
   struct App {
      float4 p:POSITION;
      float4 uv:TEXCOORD0;
      float4 tuning:TEXCOORD1;
      half4 tint:COLOR;
      UNITY_VERTEX_INPUT_INSTANCE_ID
   };
   struct Pixel {
      float4 pos:SV_POSITION;
      half2 uv:TEXCOORD0;
      half4 colour:COLOR;
      UNITY_VERTEX_OUTPUT_STEREO
   };
   Pixel vert(App v){
      Pixel o;
      UNITY_SETUP_INSTANCE_ID(v);
      UNITY_INITIALIZE_OUTPUT(Pixel,o);
      UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
      float t=_StationTime.x;
      float level=_StationTime.y;
      float4 tune=v.tuning;
      float period=tune.x;
      float phase=v.uv.z;
      float mode=v.uv.w;
      UNITY_BRANCH if(mode>4.5) {
         float since=(mode>7.5?_SpillTime.y:_SpillTime.x)-phase;
         if(since<0. || since>1.13) {
            o.pos=float4(0,0,0,1);
            o.uv=0.;
            o.colour=0.;
            return o;
         }
      }
      float second=frac(t/period+phase)*period;
      float3 p=mul(unity_ObjectToWorld,v.p).xyz;
      float2 size=tune.yz;
      half k=1.;
      if(mode<.5){
         // Dry lint falls very slowly in the air off the high exhaust fan.
         float settle=second/period;
         p.y-=settle*tune.w;
         p.xz+=float2(.257,.184)*sin(float2(phase*104.+t*.542,phase*329.+t*.361));
         k=smoothstep(.0,.17,settle)*(1.-smoothstep(.83,1.,settle));
      }else if(mode<2.5){
         float drop=sqrt(max(.002,.203874*(p.y-level)));
         if(mode<1.5){
            p.y-=min(4.905*second*second,p.y-level);
            k=step(second,drop);
            size.y*=saturate(second*2.8)+.169;
         }else{
            float alpha=(second-drop)*3.74;
            float amt=saturate(alpha);
            p.y=level+.004+amt*(1.-amt)*.461;
            p.xz+=float2(sin(tune.w),cos(tune.w))*(.044+.185*amt);
            k=step(0.,alpha)*(1.-amt)*smoothstep(.001,.037,level);
         }
      }else if(mode<4.5){
         // A little vapour clears the spindle only when that pump is running.
         float life=second/period;
         p.y+=life*tune.w;
         p.x+=(.52*life+.14)*sin(t*.57+10*phase);
         p.z+=sin(phase*247.+t*.314)*.246;
         size*=.31+life;
         half hot=mode<3.5?_SpillTime.z:_SpillTime.w;
         k=smoothstep(.0,.23,life)*(1.-smoothstep(.47,1.,life))*(mode<3.5?_StationTime.z:_StationTime.w);
         k*=.85+1.53*hot;
      }else{
         // The test cock opens in two short pulses. Droplets in the core
         // and at the impact share the same nozzle velocity and gravity.
         bool east=mode>7.5;
         float age=(east?_SpillTime.y:_SpillTime.x)-phase;
         float job=mode-(east?8.:5.);
         float head=max(.001,p.y-level);
         float flight=(sqrt(.615*.615+19.62*head)-.615)/9.81;
         float u=clamp(age,0.,flight);
         float2 launch=float2(east?.41:-.41,-1.062);
         float2 offset=float2(sin(tune.w),cos(tune.w));
         p.xz+=(launch+offset*(job<.5?tune.x:.046))*u;
         p.y-=(.615+4.905*u)*u;
         if(job<.5){
            k=step(0.,age)*step(age,flight);
            size.y*=.638+3.34*u;
         }else{
            float elapsed=max(0.,age-flight);
            float life=saturate(elapsed/max(.001,tune.x));
            float spread=life*(job<1.5?.211:.472);
            p.xz+=spread*offset+launch*elapsed*.132;
            if(job<1.5){
               p.y=level+.008+4.905*tune.x*tune.x*life*(1.-life);
               size.y*=.67+.46*abs(1.-2.*life);
            }else{
               p.y=level+.049+life*(.197+.145*abs(offset.x));
               size*=.34+life;
            }
            k=step(flight,age)*(1.-life)*smoothstep(0.,.086,life);
         }
         if(k<.001)size=0.;
      }
      float3 delta=_WorldSpaceCameraPos-p;
      float sq=dot(delta,delta);
      float3 side=normalize(float3(delta.z+.00014,0,-delta.x));
      float3 up=float3(0,1,0);
      if(mode<.5||mode>2.5)up=normalize(cross(delta+float3(.0001,.0001,0),side));
      if(abs(mode-5.)<.25||abs(mode-8.)<.25){
         // Align the short tracer with the falling sheet. It must never
         // present as a row of vertical posts when seen from the side.
         float vy=.615+9.81*clamp((mode>7.5?_SpillTime.y:_SpillTime.x)-phase,0.,.37);
         up=normalize(float3(mode>7.5?-.41:.41,vy,1.062));
         side=normalize(cross(up,delta)+float3(.00001,0,0));
      }
      p+=side*(size.x*v.uv.x)+up*(size.y*v.uv.y);
      o.pos=mul(UNITY_MATRIX_VP,float4(p,1.));
      o.uv=v.uv.xy;
      half lit=1.-.88*_Emergency.y;
      if(mode>4.5) {
         float3 ray=p-_EyeLamp.xyz;
         half cone=smoothstep(.774,.96,dot(ray,_LampAxis.xyz)*rsqrt(.014+dot(ray,ray)));
         lit=min(1.14,lit+_EyeLamp.w*cone*.83);
      }
      half opacity=v.tint.a*k*smoothstep(.19,.82,sq)*(1.-smoothstep(79.,261.,sq))*lit;
      o.colour=half4(GammaToLinearSpace(v.tint.rgb)*opacity,opacity);
      return o;
   }
   half4 frag(Pixel i):SV_Target{
      UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
      half f=saturate(1.-dot(i.uv,i.uv));
      return i.colour*f*f;
   }
   ENDCG
  }
 }
}
