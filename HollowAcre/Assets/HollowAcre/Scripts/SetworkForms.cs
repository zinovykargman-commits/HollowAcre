using UnityEngine;
using System.Collections.Generic;

namespace HollowAcre {
public sealed partial class Yard {
    // Thin folded metal and taut fabric only need a front and four returns. Hidden
    // backs are supplied by the case, drawer or locker shell behind the insert.
    public void Press(Vector3 at, Vector3 right, Vector3 top,float radius,float depth,
                      string face,string edge,int tex=0,float scale=.61f,float rough=.56f){
        Vector3 x=right.normalized*radius,y=top.normalized*radius;
        Vector3 n=Vector3.Cross(top,right).normalized;
        Vector3 u=right*.5f,v=top*.5f;
        var f=at+n*depth;
        Plane(f,top-y*2,right-x*2,face,tex,scale,rough,.73f);
        // Keep the bevel orientation stable under reflected cabinet layouts.
        Facet(at-u-v,at-u+v,f-u+v+x-y,f-u-v+x+y,edge,-1,1,rough*.79f);
        Facet(at+u+v,at+u-v,f+u-v-x+y,f+u+v-x-y,edge,-1,1,rough*.79f);
        Facet(at-u+v,at+u+v,f+u+v-x-y,f-u+v+x-y,edge,-1,1,rough*.59f);
        Facet(at+u-v,at-u-v,f-u-v+x+y,f+u-v-x+y,edge,-1,1,rough);
    }
    public void Facet(Vector3 p0,Vector3 p1,Vector3 p2,Vector3 p3,string c,int tex=-1,float scale=.57f,float rough=.75f,bool two=false,Vector3 normal=default){
        var m=Choose((p0+p1+p2+p3)*.25f);
        var n=normal==default?Vector3.Cross(p1-p0,p3-p0).normalized:normal;
        var ink=Pigment(c,rough);int s=m.p.Count;
        float a=(p1-p0).magnitude*scale,b=(p3-p0).magnitude*scale;
        Point(m,p0,n,ink,new Vector3(0,0,tex));Point(m,p1,n,ink,new Vector3(a,0,tex));
        Point(m,p2,n,ink,new Vector3(a,b,tex));Point(m,p3,n,ink,new Vector3(0,b,tex));
        m.tri.Add(s);m.tri.Add(s+1);m.tri.Add(s+2);m.tri.Add(s);m.tri.Add(s+2);m.tri.Add(s+3);
        if(two){m.tri.Add(s+2);m.tri.Add(s+1);m.tri.Add(s);m.tri.Add(s+3);m.tri.Add(s+2);m.tri.Add(s);}
    }
    // Sweep a continuous normal around the bends of cables, guard hoops and pipes.
    public void Hose(Vector3[] path,float radius,string color,int sides=6,int tex=-1,float rough=.558f,float end=1){
        if(path.Length<2)return;
        if(farmPlot&&Art.Quest2&&!singleBatch&&radius<.032f)sides=Mathf.Min(sides,radius<.012f?4:5);
        var batch=Choose(path[path.Length/2]);
        var ink=Pigment(color,rough);
        var old=(path[1]-path[0]).normalized;
        var x=Vector3.Cross(old,Mathf.Abs(old.y)>.96f?fw:up).normalized;
        int step=tex<0?sides:sides+1;
        float distance=0;
        for(int j=0;j<path.Length;j++){
            if(j>0)distance+=Vector3.Distance(path[j],path[j-1]);
            Vector3 tangent=(path[Mathf.Min(path.Length-1,j+1)]-path[Mathf.Max(0,j-1)]).normalized;
            if(tangent.sqrMagnitude<.1f)tangent=old;
            x=(Quaternion.FromToRotation(old,tangent)*x).normalized;
            var y=Vector3.Cross(tangent,x);
            float r=radius*Mathf.Lerp(1,end,j/(float)(path.Length-1));
            int index=batch.p.Count;
            for(int i=0;i<step;i++){
                float ang=i*6.2831853f/sides;
                Vector3 normal=(Mathf.Cos(ang)*x+Mathf.Sin(ang)*y).normalized;
                Point(batch,path[j]+normal*r,normal,ink,new Vector3(ang*r*1.29f,distance*1.29f,tex));
                if(j==0||i>=sides)continue;
                int a=index+i,b=index+(i+1)%step;
                batch.tri.Add(a-step);batch.tri.Add(b-step);batch.tri.Add(b);
                batch.tri.Add(a-step);batch.tri.Add(b);batch.tri.Add(a);
            }
            old=tangent;
        }
    }
    public void Bend(Vector3 a,Vector3 b,Vector3 c,float r,string color,int steps=8,int sides=5,int tex=-1){
        var p=new Vector3[steps+1];
        for(int i=0;i<=steps;i++){
            float f=i/(float)steps;
            p[i]=Vector3.Lerp(Vector3.Lerp(a,b,f),Vector3.Lerp(b,c,f),f);
        }
        Hose(p,r,color,sides,tex);
    }
    public void Hoop(Vector3 center,Vector3 u,Vector3 v,float thickness,string col,int count=16,int sides=5,int tex=-1,float start=0,float arc=360){
        if(farmPlot&&Art.Quest2&&!singleBatch&&thickness<.024f){
            float span=Mathf.Max(u.sqrMagnitude,v.sqrMagnitude);
            if(span<.184f)count=Mathf.Min(count,span<.0081f?8:span<.0324f?10:14);
        }
        var p=new Vector3[count+1];
        for(int j=0;j<=count;j++){
            float a=Mathf.Deg2Rad*(start+arc*j/count);p[j]=center+Mathf.Cos(a)*u+Mathf.Sin(a)*v;
        }
        Hose(p,thickness,col,sides,tex);
    }
    // Cross sections describe height, two radii and a fore/aft offset. A soft
    // superellipse preserves the bulging corners of canvas without a dense grid.
    public void Loft(Vector3 origin,Quaternion q,Vector4[] profile,string color,int tex=-1,int edges=12,float exponent=.65f,float wrinkle=0,float rough=.74f,float scale=1.25f) {
        var b=Choose(origin);
        var ink=Pigment(color,rough);
        int stages=profile.Length;
        var rings=new Vector3[edges*stages];
        float curve(float k)=>Mathf.Sign(k)*Mathf.Pow(Mathf.Abs(k),exponent);
        for(int j=0;j<stages;j++){
            Vector4 d=profile[j];
            for(int i=0;i<edges;i++){
                float a=i*6.2831853f/edges;
                float rise=Mathf.Sin(3*a+j*1.447f)*wrinkle;
                float wave=1+Mathf.Sin(2*a+1.744f*j)*wrinkle*4.2f;
                Vector3 p=new Vector3(d.y*curve(Mathf.Cos(a))*wave,d.x+rise,d.w-d.z*curve(Mathf.Sin(a))*wave);
                rings[j*edges+i]=origin+q*p;
            }
        }
        for(int j=0;j<stages;j++){
            int index=b.p.Count;
            float circum=.5f*(profile[j].y+profile[j].z)*6.2831853f;
            for(int i=0;i<=edges;i++){
                int n=i%edges;
                var across=rings[j*edges+(n+1)%edges]-rings[j*edges+(n+edges-1)%edges];
                var length=rings[Mathf.Min(stages-1,j+1)*edges+n]-rings[Mathf.Max(0,j-1)*edges+n];
                var normal=Vector3.Cross(across,length).normalized;
                if(normal.sqrMagnitude<.15f)normal=q*(j==0?-up:up);
                Point(b,rings[j*edges+n],normal,ink,new Vector3(i*circum*scale/edges,profile[j].x*scale,tex));
                if(i==edges||j==0)continue;
                int a=index+i;
                b.tri.Add(a-edges-1);b.tri.Add(a-edges);b.tri.Add(a+1);
                b.tri.Add(a-edges-1);b.tri.Add(a+1);b.tri.Add(a);
            }
        }
    }
}
}
