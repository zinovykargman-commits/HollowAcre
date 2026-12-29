// The wall distances shared by a squad lamp's center, right, left, top and bottom rays.
// Sample once per vertex. No shadow atlas, second view or texture sampling on the GPU.
#ifndef ACRE_BEAM_CUT
#define ACRE_BEAM_CUT
float4 _RemoteReach0,_RemoteReach1,_RemoteReach2;
half BeamTransmission(float3 d,float4 axis,float4 reach){
   float depth=dot(d,axis.xyz);
   float3 side=float3(axis.z,0,-axis.x);
   float span=dot(side,side);
   side=span<.00001?float3(1.,0.,0.):side*rsqrt(max(.00001,span));
   float2 q=float2(dot(d,side),dot(d,cross(axis.xyz,side)));
   float4 sector=max(float4(q.x,-q.x,q.y,-q.y),0.);
   float width=abs(q.x)+abs(q.y);
   float bound=depth*axis.w+dot(sector,reach-axis.wwww)*depth/max(.0001,max(width,depth*.307));
   return saturate((1.124-bound)*7.9);
}
#endif
