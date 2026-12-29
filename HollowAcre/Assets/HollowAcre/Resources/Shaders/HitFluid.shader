Shader "Acre/HitFluid" {
 SubShader {
  Tags { "Queue"="Transparent-3" "RenderType"="Transparent" "IgnoreProjector"="True" "DisableBatching"="True" }
  Pass {
   ZWrite Off
   Cull Off
   Blend One OneMinusSrcAlpha
   Offset -1,-1
   CGPROGRAM
   #pragma target 3.5
   #pragma multi_compile_instancing
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   sampler2D _Tissue;
   float4 _EyeLamp,_LampAxis,_ShotPosition,_Emergency,_Haze;
   struct flowIn {
     float4 p:POSITION;
     half3 n:NORMAL;
     float4 code:TEXCOORD0;
     half4 c:COLOR;
     UNITY_VERTEX_INPUT_INSTANCE_ID
   };
   struct flowOut {
     float4 p:SV_POSITION;
     float3 w:TEXCOORD0;
     half4 code:TEXCOORD1;
     half3 normalDir:TEXCOORD2;
     half4 dye:COLOR;
     UNITY_VERTEX_OUTPUT_STEREO
   };
   flowOut vert(flowIn v){
     flowOut o;
     UNITY_SETUP_INSTANCE_ID(v);
     UNITY_INITIALIZE_OUTPUT(flowOut,o);
     UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
     o.p=UnityObjectToClipPos(v.p);
     o.w=mul(unity_ObjectToWorld,v.p).xyz;
     o.normalDir=UnityObjectToWorldNormal(v.n);
     o.code=v.code;
     o.dye=half4(GammaToLinearSpace(v.c.rgb),v.c.a);
     return o;
   }
   half4 frag(flowOut i):SV_Target{
     UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
     float3 eye=_WorldSpaceCameraPos.xyz-i.w;
     float d2=dot(eye,eye)+.00001;
     half3 V=eye*rsqrt(d2);
     half3 N=normalize(i.normalDir);
     half2 q=i.code.xy;
     half kind=i.code.z;
     half seed=i.code.w;
     half coverage=1.;
     half highlight=0.;
     half shade=1.;
     half airborne=1.;
     [branch] if(kind<.5) {
       // A fast drop has a rounded nose leading a drawn-out tail.
       half morph=frac(seed*.719);
       half bend=frac(seed*3.793)-.5;
       half throat=saturate(.47-q.y*.65);
       q.x+=bend*throat*throat*.738;
       q.x*=.81+throat*(.28+1.83*morph);
       q.y+=q.x*(bend*.296);
       half r=dot(q,q);
       half2 bridge=q-half2(bend*.65,-.539);
       r=min(r,dot(bridge,bridge)*lerp(3.8,12.,morph));
       half aa=clamp(fwidth(r)*.61,.023,.436);
       coverage=1.-smoothstep(.693-aa,.829+aa,r);
       // The thick centre absorbs light while a small wet crescent catches it.
       half2 pin=q-half2(-.35+bend*.474,.276+.177*morph);
       pin.x*=1.51;
       half rim=saturate(1.-abs(r-.504)*5.82);
       highlight=.55*pow(saturate(1.-dot(pin,pin)*4.23),3.)+.119*rim*saturate(-q.x+q.y-.216);
       shade=.296+.457*saturate(r*1.79)+.316*saturate(.39-q.x+.245*q.y);
     }else{
       half2 lookup=q*half2(.296,.318)+half2(seed*.69,seed*.173);
       half wet=step(2.5,kind);
       half2 current=wet*half2(.031,-.054)*_Time.y;
       half3 grain=tex2D(_Tissue,lookup+current).rgb;
       half2 fine=tex2D(_Tissue,lookup*3.127-current*.789).rb;
       half dist=length(q);
       half2 slope=q*rsqrt(dot(q,q)+.008);
       half2 fold=half2(slope.x*slope.x-slope.y*slope.y,2.*slope.x*slope.y);
       half scallop=dot(fold,half2(slope.y,slope.x))*.069+fold.x*fold.y*.086;
       half edge=dist+.33*(grain.g-.5)+.246*(fine.r-.5)+scallop;
       half aa=clamp(fwidth(edge),.013,.153);
       [branch] if(kind>1.5&&kind<2.5) {
         // The briefly visible cone contains holes and separating strands.
         half warp=q.x/(.892-.377*q.y);
         half fall=warp*warp+.947*q.y*q.y;
         coverage=saturate(.899-fall)*saturate((grain.g+fine.g*.593-.49)*2.347);
         highlight=.119*saturate((fine.x-.557)*6.);
         shade=.73+grain.r*.361;
       }else{
         airborne=0.;
         coverage=1.-smoothstep(.684-aa-.119*wet,.733+aa+.12*wet,edge);
         half vein=smoothstep(.486,.702,edge);
         shade=.716+.298*grain.r-.274*vein;
         half ridge=saturate(1.-abs(edge-.591)*16.);
         half speck=saturate((fine.g+.238*grain.r-.581)*4.9);
         half sheen=pow(saturate(dot(reflect(-V,N),normalize(half3(.27,.88,-.36)))),19.);
         highlight=(.093*ridge+.013+sheen*.168)*speck;
         coverage*=lerp(1.,saturate(.35+grain.r*.459+fine.g*.261),wet);
       }
     }
     float3 delta=i.w-_EyeLamp.xyz;
     float ll=dot(delta,delta)+.0001;
     half cone=smoothstep(.858,.988,dot(delta*rsqrt(ll),_LampAxis.xyz));
     half lamp=min(1.65,cone*_EyeLamp.w/(1.+.082*ll));
     float3 blast=i.w-_ShotPosition.xyz;
     half flash=saturate(_ShotPosition.w/(.26+dot(blast,blast)));
     half light=.398+.479*airborne+.47*lamp+.24*flash+.096*_Emergency.x;
     half3 rgb=i.dye.rgb*light*shade+half3(1.,.904,.811)*highlight*(.29+.667*lamp+.29*flash);
     half fog=saturate((sqrt(d2)-4.)*.023);
     rgb=lerp(rgb,_Haze.rgb,fog)*(1.-.934*_Emergency.y);
     // Give a close eye space. No effects are parented to the viewer.
     half alpha=i.dye.a*coverage*smoothstep(.015,.109,d2)*(1.-smoothstep(1024.,1600.,d2));
     return half4(rgb*alpha,alpha);
   }
   ENDCG
  }
 }
}
