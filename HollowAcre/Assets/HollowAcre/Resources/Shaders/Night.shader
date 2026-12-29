Shader "Acre/Night" {
 SubShader { Tags {"Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox"}
 Pass { Cull Off ZWrite Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma target 3.5
 #pragma multi_compile_instancing
 #include "UnityCG.cginc"
 sampler2D _Tissue;
 float4 _SunDir,_Haze,_Emergency;
 struct vin{float4 v:POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct vout{float4 p:SV_POSITION;float3 d:TEXCOORD0;UNITY_VERTEX_OUTPUT_STEREO};
 vout vert(vin v){vout o;UNITY_SETUP_INSTANCE_ID(v);UNITY_INITIALIZE_OUTPUT(vout,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);o.p=UnityObjectToClipPos(v.v);o.d=v.v.xyz;return o;}
 half4 frag(vout i):SV_Target{
  UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
  float3 d=normalize(i.d);
  float g=max(.015,d.y);
  float2 st=d.xz/(g+.13)*.088+float2(.00051,.00016)*_Time.y;
  float c=tex2D(_Tissue,st).g*.65+tex2D(_Tissue,st*2.25).g*.35;
  float cloud=tex2D(_Tissue,st*5.36+.013).g;
  float cl=smoothstep(.367,.691,c+.22*(cloud-.5));
  float haze=saturate(1-2.3*g);haze*=haze;
  float l=dot(d,_SunDir.xyz);
  float dim=max(0,l);
  float rim=exp(-32*(1-dim));
  float3 col=lerp(float3(.002,.004,.008),float3(.015,.025,.039),cl);
  col+=float3(.116,.138,.148)*rim*(.15+.85*cl);
  col+=float3(.158,.212,.23)*exp(-450*(1-dim))*(1.3-cl);
  float moon=smoothstep(.999721,.999760,l);
  col+=moon*float3(.8,.84,.78)*saturate(1.4-cl*1.18)*(.61+.51*tex2D(_Tissue,d.xy*17.3).b);
  col+=_Emergency.x*float3(.35,.46,.53)*(.24+.76*cl);
  col=lerp(col,_Haze.xyz,haze);
  col*=1-.82*_Emergency.y;
  return half4(col,1);
 }
 ENDCG
 }
 }
}
