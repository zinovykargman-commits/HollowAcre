Shader "Acre/Recovery"
{
    Properties { _Circuit ("Tail, low beam, direction, spare", Vector) = (0,0,0,0) }
    SubShader
    {
        Tags { "Queue" = "Transparent+3" "RenderType" = "Transparent" "DisableBatching" = "True" }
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
            UNITY_DECLARE_TEX2DARRAY(_GroundAlbedo);
            UNITY_DECLARE_TEX2DARRAY(_GroundNormal);
            sampler2D _Tissue,_Footprint;
            half4 _Circuit,_Emergency;
            struct axleIn {
                float4 p:POSITION;
                float4 uv:TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct axleOut {
                float4 p:SV_POSITION;
                float3 worldPt:TEXCOORD0;
                half4 code:TEXCOORD1;
                half3 lightTint:COLOR;
                UNITY_VERTEX_OUTPUT_STEREO
            };
            axleOut vert(axleIn a) {
                axleOut o;
                UNITY_SETUP_INSTANCE_ID(a);
                UNITY_INITIALIZE_OUTPUT(axleOut,o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.p=UnityObjectToClipPos(a.p);
                o.worldPt=mul(unity_ObjectToWorld,a.p).xyz;
                o.code=a.uv;
                half3 tail=half3(.902,.064,.023)*_Circuit.x;
                half3 dipped=half3(1.,.844,.545)*_Circuit.y;
                half3 amber=half3(1.,.414,.043)*_Circuit.z;
                o.lightTint=(a.uv.y<.5?tail:a.uv.y<1.5?dipped:amber)*(1.-_Emergency.y);
                return o;
            }
            half4 frag(axleOut i):SV_Target {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float3 w=i.worldPt;
                half r=i.code.x*2.-1.;
                half e=saturate(1.-r*r);
                half power=saturate(e*e*e*.55/(.35+7.*r*r));
                half3 lit=i.lightTint*power;
                [branch] if(i.code.z>.5){
                    // These triangles alone conform to the road. Match the
                    // two terrain samples below, down to the normal direction
                    // and water-filled hollows, while the vehicle is powered.
                    float2 uv=float2(w.x+.008*w.z,-w.z+.008*w.x)*.319;
                    float3 texClay=float3(uv,7.),texRock=float3(uv,5.);
                    half3 clay=UNITY_SAMPLE_TEX2DARRAY(_GroundAlbedo,texClay).rgb;
                    half3 stone=UNITY_SAMPLE_TEX2DARRAY(_GroundAlbedo,texRock).rgb;
                    half2 grain=tex2D(_Tissue,float2(w.x*.189+w.z*.121,w.y*.31+w.z*.07)).gb;
                    half wear=(grain.x-.5)*.93+(grain.y-.5)*.57+(clay.g-stone.g)*1.12;
                    half blendSoil=saturate(i.code.w+wear*i.code.w*(1.-i.code.w)*3.52);
                    half3 baseTint=lerp(stone,clay,blendSoil);
                    half2 n0=UNITY_SAMPLE_TEX2DARRAY(_GroundNormal,texRock).xy;
                    half2 n1=UNITY_SAMPLE_TEX2DARRAY(_GroundNormal,texClay).xy;
                    half2 slope=lerp(n0,n1,blendSoil)*2.-1.;
                    half damp=tex2D(_Tissue,w.xz*.057).g*.75+tex2D(_Tissue,w.xz*.214).b*.25;
                    half film=saturate((.471-damp)*7.23);
                    half2 tilt=slope*(.65-.443*film);
                    half3 N=normalize(half3(tilt.x,1.,-tilt.y));
                    half Vside=w.z>-20.4 ? 1.:-1.;
                    float3 bulb=(w.x< -8.)?float3(-9.875,1.062,-20.4+.934*Vside):
                        float3(-2.804,1.146,-20.4+.951*Vside);
                    half3 L=normalize(bulb-w);
                    half3 V=normalize(_WorldSpaceCameraPos.xyz-w);
                    half facing=saturate(dot(N,L));
                    half crown=saturate(dot(reflect(-L,N),V));
                    half spec=pow(crown,28.+film*48.)*(.58+film*4.18);
                    half ground=tex2D(_Footprint,w.xz*(1./64.)+.5).r;
                    half3 diffuse=(.072+baseTint*3.24)*(.173+1.697*facing)*(.589+.742*damp);
                    lit*=((.59+.41*ground)*diffuse+spec);
                }
                return half4(lit,0);
            }
            ENDCG
        }
    }
}
