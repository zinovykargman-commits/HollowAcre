Shader "Acre/Runoff"
{
    SubShader
    {
        Tags { "Queue"="Transparent-12" "RenderType"="Transparent" "DisableBatching"="True" }
        Pass
        {
            ZWrite Off
            Cull Back
            Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"
            sampler2D _Tissue;
            float4 _EyeLamp, _LampAxis, _Haze, _SunDir, _Emergency, _ShotPosition;
            struct appdata_spill {
                float4 p:POSITION;
                half3 n:NORMAL;
                float3 uv:TEXCOORD0;
                half4 pigment:COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct v2f {
                float4 p:SV_POSITION;
                float3 worldPt:TEXCOORD0;
                float3 detail:TEXCOORD1;
                half3 n:TEXCOORD2;
                half3 pigment:COLOR;
                UNITY_VERTEX_OUTPUT_STEREO
            };
            v2f vert(appdata_spill v){
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_OUTPUT(v2f,o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.p=UnityObjectToClipPos(v.p);
                o.worldPt=mul(unity_ObjectToWorld,v.p).xyz;
                o.n=UnityObjectToWorldNormal(v.n);o.detail=v.uv;
                o.pigment=GammaToLinearSpace(v.pigment.rgb);
                return o;
            }
            half4 frag(v2f i):SV_Target{
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float3 w=i.worldPt;
                float3 view=_WorldSpaceCameraPos.xyz-w;
                float ds=dot(view,view)+.0001;
                half3 V=view*rsqrt(ds);
                float time=_Time.y;
                half mode=i.detail.z;
                float2 uv=w.xz*float2(1.678,2.131);
                half3 rip=tex2D(_Tissue,uv+float2(.087,-.103)*time).rgb;
                half2 fleck=tex2D(_Tissue,uv*3.096+float2(.578,.103)*time).gb;
                float3 delta=w-_EyeLamp.xyz;
                float ll=dot(delta,delta)+.0001;
                half3 dl=delta*rsqrt(ll);
                half lamp=smoothstep(.858,.988,dot(dl,_LampAxis.xyz))*_EyeLamp.w/(1.+ll*.082);
                float3 flash=w-_ShotPosition.xyz;
                half kick=saturate(_ShotPosition.w/(.25+dot(flash,flash)))+_Emergency.x;
                half3 N=normalize(i.n);
                half foam=0;
                half alpha=.63;
                half intensity=.35;
                [branch]if(mode<.5){
                    // Drum. A shallow capillary wave travels out from the off-centre
                    // strike. The lip darkens the water closest to the staves.
                    float2 d=w.xz-float2(-22.179,-20.611);
                    float r=length(d);
                    half wave=sin(r*87.4-15.52*time+.34*rip.g)*saturate(1.12-3.59*r);
                    half2 n=d*rsqrt(r*r+.00001)*wave*.209+(fleck-.5)*.136;
                    N=normalize(half3(n.x,1.,n.y));
                    half rim=saturate((.279-length(w.xz-float2(-22.16,-20.637)))*17.5);
                    intensity=.21+.48*rim;
                    foam=saturate((.038-r)*31.)*(.124+fleck.r);
                    alpha=.76;
                }else if(mode<1.5){
                    // Curved falling thread. A small highlight travels down the
                    // changing section of the jet, with a dark transparent core.
                    half streak=.5+.5*sin(109.*w.y+time*55.+3.5*rip.g);
                    intensity=.42+streak*.67;
                    alpha=.58+streak*.16;
                    foam=.18+streak*.17;
                }else if(mode<2.5){
                    // A thin sheet breaks over a sill and into the rippled cut.
                    // Use the real ground beneath it, with a feathered contact
                    // at the sides and warm silt at the edges of the stream.
                    half s=i.detail.x,u=i.detail.y;
                    half lip=1.-smoothstep(.473,1.023,abs(u)+(rip.y-.51)*.42+(fleck.r-.5)*.22);
                    half trail=1.-smoothstep(.6,1.,s+(fleck.y-.54)*.154);
                    half2 n=(rip.gb-.5)*.519+(fleck-.5)*.178;
                    N=normalize(N+half3(n.x,.151,n.y));
                    foam=saturate(1.-abs(s-.661)*5.16)*saturate((fleck.x-.431)*3.16)*.572;
                    alpha=lip*trail*(.562+.211*rip.x);
                    intensity=.55+fleck.y*.152;
                }else if(mode>4.5){
                    half2 st=i.detail.xy;
                    half2 noise=tex2D(_Tissue,w.xz*2.937+w.y*float2(1.86,2.13)+float2(.14,-.75)*time).gb;
                    half edge=smoothstep(.28,.94,st.y);
                    if(mode<5.5){
                        // Darker hollow at the base with a bright broken rim.
                        half strands=saturate(2.62*noise.x+1.04*noise.y-.97-.36*edge);
                        alpha=(.25+.59*edge)*strands*(1.-smoothstep(.81,1.,st.y));
                        intensity=.45+1.16*strands;
                        foam=(.29+edge*.67)*strands;
                        N=normalize(N+half3(noise.x-.5,.32,noise.y-.5));
                    }else{
                        half2 cell=half2(st.x,st.y*2.-1.);
                        half roundness=saturate(1.-dot(cell,cell));
                        alpha=.89*smoothstep(0.,.44,roundness);
                        intensity=1.+roundness*.73;
                        foam=.62+.71*roundness;
                    }
                }else{
                    // Short pieces of foam, wave crests and individual drops.
                    alpha=mode>3.5 ? .632:.144+.31*fleck.r;
                    intensity=mode>3.5 ? 1.:.521;
                    foam=mode>3.5 ? .513:.049+.281*rip.z;
                }
                half3 R=reflect(-V,N);
                half fres=1.-saturate(abs(dot(N,V)));
                half sky=saturate(.13+.882*R.y-.272*abs(R.z)+.743*(rip.r-.52));
                half sun=pow(saturate(dot(R,_SunDir.xyz)),32.);
                half sheen=pow(saturate(dot(R,-dl)),21.)*lamp;
                half3 reflection=half3(.022,.032,.043)*sky*(.83+3.77*fres*fres);
                reflection+=(sun*.31+sheen*.67)*half3(.886,.888,.79);
                half3 soil=half3(.0046,.0072,.0079)+i.pigment*(.102+lamp*.327)*intensity;
                half3 colour=soil+reflection*intensity+foam*half3(.67,.71,.68)*(.039+.338*lamp);
                colour+=kick*(.04+.437*sky)*half3(.72,.794,.859);
                half fog=saturate((sqrt(ds)-4.)*.036);
                colour=lerp(colour,_Haze.rgb,fog)*(1.-.92*_Emergency.y);
                return half4(colour,alpha*saturate((149.-ds)*.026));
            }
            ENDCG
        }
    }
}
