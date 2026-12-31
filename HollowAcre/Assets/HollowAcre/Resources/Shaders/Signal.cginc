#ifndef HA_SIGNAL_LIGHT
#define HA_SIGNAL_LIGHT
float4 _FuseA, _FuseB;
sampler2D _FuseShadow;
// Diamond projection unwraps the receiver around the stick. Two rows
// share one tiny linear range map, independent of head and eye direction.
float2 FuseFalloff(float3 p, float3 n, float4 src, float row) {
    float3 d=src.xyz-p;
    float sq=dot(d,d);
    float a=abs(d.x)/max(.0001,abs(d.x)+abs(d.z));
    a=d.z>=0?a:2.-a; a=d.x<0?4.-a:a;
    float bound=tex2Dlod(_FuseShadow,float4(a*.25,row,0,0)).r*8.;
    float visible=smoothstep(-.32,.05,bound-length(d.xz));
    float incidence=saturate(dot(n,d)*rsqrt(.01+sq));
    float edge=saturate(1.-sq*(1./48.));
    float fall=src.w*edge*edge*(.038+.962*visible)/(.85+sq*.59);
    return float2(fall*(.35+.65*incidence),fall);
}
half3 SignalIrradiance(float3 p, float3 n){
    half f=0.0;
    UNITY_BRANCH if (_FuseA.w>0.){
        f=FuseFalloff(p,n,_FuseA,.25).x;
        UNITY_BRANCH if (_FuseB.w>0.)f+=FuseFalloff(p,n,_FuseB,.75).x;
    }
    return min(f,1.91)*half3(3.62,.36,.109);
}
half3 FuseGlint(float3 p,float3 n,float3 v,float4 src,float row){
    float3 d=src.xyz-p;
    float3 h=normalize(normalize(d+float3(0,.001,0))+v);
    float spec=saturate(dot(n,h));
    spec*=spec;spec*=spec;spec*=spec;spec*=spec;spec*=spec;
    float s=FuseFalloff(p,n,src,row).y;
    return (half3(.23,.016,.008)+half3(1.,.077,.019)*spec*(1.+spec*2.61))*s;
}
#endif
