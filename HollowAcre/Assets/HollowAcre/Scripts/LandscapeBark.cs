using UnityEngine;

namespace HollowAcre {
public sealed partial class Yard {
    // Transport the bark frame along a Catmull-Rom centreline. One continuous
    // UV unwrap and variably fluted rings replace a pile of overlapping cylinders.
    internal void Bole(Vector3 basePt,Vector3[] joints,float startRadius,float endRadius,int seed,string color) {
        int steps=startRadius>.32f?3:2;
        int sides=startRadius>.5f?16:startRadius>.282f?10:startRadius>.127f?8:6;
        int rings=(joints.Length-1)*steps+1;
        Vector3 At(int j)=>basePt+joints[Mathf.Clamp(j,0,joints.Length-1)];
        Vector3 PointAt(int k) {
            if(k<=0)return At(0);
            if(k>=rings-1)return At(joints.Length-1);
            int j=k/steps;
            float t=(k-j*steps)/(float)steps;
            Vector3 a=At(j-1),b=At(j),c=At(j+1),d=At(j+2);
            return .5f*((2*b)+(-a+c)*t+(2*a-5*b+4*c-d)*(t*t)+(-a+3*b-3*c+d)*(t*t*t));
        }
        var batch=Choose(At(0));
        var old=(At(1)-At(0)).normalized;
        var tangent=Vector3.Cross(old,Mathf.Abs(old.z)>.86f?rt:fw).normalized;
        var tone=Pigment(color,.901f);
        var prev=At(0);
        float distance=0;
        int offset=batch.p.Count;
        for(int j=0;j<rings;j++){
            var centre=PointAt(j);
            var axis=(PointAt(j+1)-PointAt(j-1)).normalized;
            float along=j/(float)(rings-1);
            tangent=Quaternion.FromToRotation(old,axis)*tangent;
            tangent-=axis*Vector3.Dot(axis,tangent);
            tangent.Normalize();
            var u=Vector3.Cross(axis,tangent);
            distance+=(centre-prev).magnitude;
            float r=Mathf.Lerp(startRadius,endRadius,along);
            if(startRadius>.5f)r*=1+.191f*Mathf.Exp(-24*along);
            var col=tone;
            float stain=Mathf.Lerp(.647f,1f,Mathf.Clamp01(centre.y*1.2f+.16f));
            col.r=(byte)(col.r*stain);col.g=(byte)(col.g*stain);col.b=(byte)(col.b*stain);
            for(int i=0;i<=sides;i++){
                float a=i*(6.2831853f/sides);
                float drift=.31f*Mathf.Sin(distance*.881f+seed*.61f);
                float flute=.087f*Mathf.Sin(a*4+seed+drift)+.038f*Mathf.Sin(7*a-distance*1.06f+seed);
                Vector3 radial=tangent*Mathf.Cos(a)+u*Mathf.Sin(a);
                var normal=(radial+.067f*axis+(u*Mathf.Cos(a)-tangent*Mathf.Sin(a))*(.124f*Mathf.Cos(a*4+seed+drift))).normalized;
                var p=centre+radial*(r*(1+flute));
                int index=batch.p.Count;
                Point(batch,p,normal,col,new Vector3(i*(startRadius>.4f?2f:1f)/sides,.611f*distance+seed*.239f,9));
                if(j==rings-1||i==sides)continue;
                int next=index+sides+1;
                batch.tri.Add(index);batch.tri.Add(index+1);batch.tri.Add(next+1);
                batch.tri.Add(index);batch.tri.Add(next+1);batch.tri.Add(next);
            }
            old=axis;prev=centre;
        }
        int final=offset+(rings-1)*(sides+1);
        for(int i=2;i<sides;i++){
            batch.tri.Add(final);batch.tri.Add(final+i-1);batch.tri.Add(final+i);
            batch.tri.Add(offset);batch.tri.Add(offset+i);batch.tri.Add(offset+i-1);
        }
    }
}
}
