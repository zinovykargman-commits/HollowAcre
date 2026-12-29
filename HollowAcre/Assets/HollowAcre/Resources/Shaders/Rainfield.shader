Shader "Acre/Rainfield"
{
    SubShader
    {
        Tags { "Queue"="Transparent-6" "RenderType"="Transparent" "DisableBatching"="True" }
        Pass
        {
            Cull Off
            ZWrite Off
            Blend One One
            CGPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"
            float4 _EyeLamp, _LampAxis, _Emergency, _ShotPosition;
            struct inputData {
                float4 pos:POSITION;
                float4 uv:TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct outData {
                float4 pos:SV_POSITION;
                half2 uv:TEXCOORD0;
                half3 glint:COLOR;
                UNITY_VERTEX_OUTPUT_STEREO
            };
            half cover(float2 p){
                bool house=abs(p.x)>12.41 && abs(p.x)<23.84 && abs(p.y+1.91)<7.42;
                bool barn=abs(p.x)<8.92 && abs(p.y-20.25)<7.05;
                bool shed=abs(p.x+17.5)<4.35 && abs(p.y+17.8)<4.32;
                bool wash=p.x>15.64 && p.x<20.29 && p.y>5. && p.y<7.141;
                bool hood=abs(p.x+5.96)<4.42 && abs(p.y+20.4)<1.48;
                return house||barn||shed||hood||wash ? 0. : 1.;
            }
            outData vert(inputData i){
                outData o;
                UNITY_SETUP_INSTANCE_ID(i);
                UNITY_INITIALIZE_OUTPUT(outData,o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                // Each ribbon belongs to a falling world-space drop. Periodic
                // copies wrap outside the faded perimeter, even in stereo.
                float t=_Time.y;
                float phase=frac(t*(.853+i.uv.z*.392)+i.pos.y);
                float gust=.127*sin(.57*t+i.pos.x*.541)+.066*sin(t*.948+i.pos.z*.413);
                float3 run=float3(-.17+gust,-1.,.057+gust*.21);
                float3 p=float3(i.pos.x,9.,i.pos.z)+run*(9.2*phase);
                p.xz-=floor((p.xz-_WorldSpaceCameraPos.xz)/18.+.5)*18.;
                float3 delta=p-_WorldSpaceCameraPos;
                float r2=dot(delta,delta);
                half fade=saturate((r2-.57)*.81)*saturate((75.-r2)*.032);
                half rain=cover(p.xz)*fade*saturate((p.y+.015)*12.)*saturate((8.85-p.y)*1.5);
                // End both vertices together during a teleport or a step
                // under cover, without changing the rain population.
                if(rain<=0.){
                    o.pos=float4(-2.,-2.,0.,1.);
                    o.uv=0.;
                    o.glint=0.;
                    return o;
                }
                float3 along=cross(delta,run);
                float width=.0016+min(8.,sqrt(r2))*.00081;
                p+=along*rsqrt(dot(along,along)+.0001)*(i.uv.x*width);
                p+=run*((i.uv.y-.5)*(.108+.142*i.uv.w));
                o.pos=UnityWorldToClipPos(p);
                o.uv=i.uv.xy;
                float3 d=p-_EyeLamp.xyz;
                float sq=.001+dot(d,d);
                half beam=saturate((dot(d*rsqrt(sq),_LampAxis.xyz)-.876)*9.);
                float3 spark=p-_ShotPosition.xyz;
                half flash=saturate(_ShotPosition.w/(.12+dot(spark,spark)));
                half cool=(.052+.037*i.uv.z)*(1.-.47*_Emergency.y)+.32*_Emergency.x;
                half lamp=beam*beam*_EyeLamp.w*.28/(1.+.061*sq);
                o.glint=(half3(.58,.72,.84)*cool+half3(.94,.9,.783)*(lamp+flash*.21))*rain*(.65+.681*i.uv.w);
                return o;
            }
            half4 frag(outData i):SV_Target{
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                half shape=saturate(1.-abs(i.uv.x))*saturate(i.uv.y*1.66)*saturate((1.-i.uv.y)*3.82);
                return half4(i.glint*shape,0);
            }
            ENDCG
        }
    }
}
