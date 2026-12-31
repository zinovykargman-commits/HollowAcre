Shader "Acre/Brush"
{
    Properties { _MainTex ("Cut foliage and wear", 2D) = "white" {} }
    SubShader {
        Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" }
        Pass {
            Cull Off
            ZWrite On
            AlphaToMask On
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"
 #include "Signal.cginc"
 #include "BeamCut.cginc"
            sampler2D _MainTex, _Tissue, _Occluders;
            float4 _EyeLamp, _LampAxis, _LampRight, _ShotPosition, _Emergency;
            float4 _RemoteLamp0, _RemoteLamp1, _RemoteLamp2;
            float4 _RemoteDir0, _RemoteDir1, _RemoteDir2;
            float4 _Haze, _SunDir;
            half4 _AcreMains;
            struct vin {
                float4 vertex:POSITION;
                float3 uv:TEXCOORD0;
                half4 light:TEXCOORD1;
                half4 color:COLOR;
                half3 normal:NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct vout {
                float4 pos:SV_POSITION;
                float2 uv:TEXCOORD0;
                float3 w:TEXCOORD1;
                half3 ink:COLOR;
                half4 light:TEXCOORD2;
                half3 normal:TEXCOORD3;
                UNITY_VERTEX_OUTPUT_STEREO
            };
            half3 distantLamp(float4 source,float4 axis,float4 reach,float3 world){
                float3 dal=world-source.xyz;
                float sq=dot(dal,dal)+.001;
                half a=saturate((dot(dal*rsqrt(sq),axis.xyz)-.86)*9.);
                return half3(.83,.89,1.)*(BeamTransmission(dal,axis,reach)*a*a*source.w*1.67/(1.+sq*.115));
            }
            vout vert(vin v) {
                vout o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_OUTPUT(vout,o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                float3 w=mul(unity_ObjectToWorld,v.vertex).xyz;
                // Vertex displacement is zero at the roots, and zero everywhere
                // for footprints, shed feathers, stains and torn paper.
                float phase=dot(w.xz,float2(.724,.363))+_Time.y;
                half sway=sin(phase*1.23)*.67+sin(phase*2.19-w.x*.65)*.33;
                w.xz+=sway*v.uv.z*float2(.037,.018);
                o.pos=UnityWorldToClipPos(w);
                o.w=w;
                o.uv=v.uv.xy;
                o.ink=GammaToLinearSpace(v.color.rgb);
                half3 n=UnityObjectToWorldNormal(v.normal);
                o.normal=n;
                half openAir=v.light.w;
                half3 light=v.light.rgb;
                if(openAir<-.5){
                    half4 circuit=saturate(1.-abs(openAir+half4(1.,2.,3.,4.)));
                    light*=1.-.937*dot(circuit,_AcreMains);
                    openAir=.035;
                }
                [branch] if (_RemoteLamp0.w>0) light+=distantLamp(_RemoteLamp0,_RemoteDir0,_RemoteReach0,w);
                [branch] if (_RemoteLamp1.w>0) light+=distantLamp(_RemoteLamp1,_RemoteDir1,_RemoteReach1,w);
                [branch] if (_RemoteLamp2.w>0) light+=distantLamp(_RemoteLamp2,_RemoteDir2,_RemoteReach2,w);
                half moon=.17+.83*saturate(dot(n,_SunDir.xyz));
                light+=half3(.104,.127,.15)*moon*openAir;
                light+=_Emergency.x*half3(.26,.36,.445)*openAir;
                light*=lerp(.78,.995,step(w.z,-60.));
                o.light=half4(light*(1.-.86*_Emergency.y),openAir);
                return o;
            }
            half4 frag(vout i):SV_Target {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                half4 pigment=tex2D(_MainTex,i.uv);
                half alpha=saturate((pigment.a-.147)*2.76);
                clip(alpha-.051);
                float3 d=i.w-_EyeLamp.xyz;
                float dd=.001+dot(d,d);
                half3 ray=d*rsqrt(dd);
                half aim=dot(ray,_LampAxis.xyz);
                half soft=smoothstep(.845,.979,aim);
                half core=smoothstep(.954,.9987,aim);
                float invAxis=rcp(max(.03,dot(d,_LampAxis.xyz)));
                float2 shadowRay=float2(dot(d,_LampRight.xyz),dot(d,cross(_LampAxis.xyz,_LampRight.xyz)))*invAxis;
                half obstacle=tex2D(_Occluders,.5+shadowRay*float2(.56,.61)).r;
                half vis=lerp(.034,1.,smoothstep(-.42,.16,obstacle*40.-sqrt(dd)));
                half lamp=(.345*soft+.962*core)*_EyeLamp.w*vis;
                lamp*=3.91*(.44+.56*saturate(dot(-ray,i.normal)))/(1.+dd*.047);
                float3 shot=i.w-_ShotPosition.xyz;
                half flash=min(2.8,_ShotPosition.w/(.11+dot(shot,shot)));
                half3 color=pigment.rgb*i.ink*(i.light.rgb+half3(.98,.955,.865)*lamp+half3(1,.42,.118)*flash);
                float dist=distance(_WorldSpaceCameraPos,i.w);
                color+=pigment.rgb*i.ink*SignalIrradiance(i.w,i.normal);
                half fog=(1.-exp2(-max(0.,dist-2.)*_Haze.w*(1.39-.52*saturate(i.w.y*.31))));
                fog*=i.w.z<-60.?.078:1.;
                fog=saturate(fog*(.67+.48*smoothstep(12.,44.,dist)));
                [branch] if(i.light.w>.4 && dist>5. && i.w.y<2.3){
                    half mist=tex2D(_Tissue,(i.w.xz+_WorldSpaceCameraPos.xz)*.027+float2(.003,-.0015)*_Time.y).g;
                    half shallow=saturate((1.75-i.w.y)*.61+mist-.53);
                    fog+=shallow*saturate((dist-5.)*.051)*(.103+.524*mist*mist);
                }
                color=lerp(color,_Haze.rgb*(.87+.23*max(0.,i.normal.y))*(1.-.82*_Emergency.y),saturate(fog));
                return half4(max(0.,color),alpha);
            }
            ENDCG
        }
    }
}
