using System.Collections.Generic;
using UnityEngine;
using static HollowAcre.Art;

namespace HollowAcre {
public sealed partial class Yard {
    // The playable yard stays within a few centimetres of its physics plane.
    // Beyond the fence it falls away to a drainage cut and climbs to the trees.
    // Both the planting pass and the surface use this exact height function.
    static float Ramp(float a,float b,float f) {
        float t=Mathf.Clamp01((f-a)/(b-a));
        return t*t*(3-2*t);
    }
    internal static float Lane(float z)=>-.38f*Mathf.Sin(z*.29f)-.13f*Mathf.Sin(z*1.06f)-.36f;
    static float CrossLane(float x)=>-1.87f+.236f*Mathf.Sin(x*.59f)+.29f*Mathf.Sin(x*.202f);
    static float Margin(float x,float z)=>Mathf.Max(Mathf.Abs(x)-27.95f,Mathf.Abs(z-1.5f)-28.5f);
    internal static float Ditch(float z)=>25.495f+.162f*Mathf.Sin(z*.371f)+.106f*Mathf.Cos(z*.664f);
    static float Channel(float x,float z){
        float dx=Mathf.Abs(x-Ditch(z));
        return Ramp(1.694f,.58f,dx)*Ramp(-23.82f,-19.98f,z)*Ramp(25.53f,21.91f,z);
    }
    static float Towpath(float x,float z) {
        float s=x-Lane(z),u=z-CrossLane(x);
        float shoulder=.36f*Mathf.Sin(z*.702f+x*.469f)+.236f*Mathf.Cos(.37f*z-.72f*x);
        float lane=Ramp(3.843f,1.56f,Mathf.Abs(s)+shoulder)*Ramp(-25.8f,-22.338f,z)*Ramp(15.2f,13.2f,z);
        float cross=Ramp(2.28f,.72f,Mathf.Abs(u)-shoulder*.57f)*Ramp(13.83f,12.31f,Mathf.Abs(x));
        float back=Ramp(3.418f,1.26f,Mathf.Abs(z+20.42f)-.49f*Mathf.Sin(.84f*x))*Ramp(-10.7f,-8.04f,x)*Ramp(3.4f,.4f,x);
        float skid=Ramp(1.31f,.185f,Mathf.Abs(z+9.63f-(x+7.34f)*.313f)-shoulder*.41f)*Ramp(-8.92f,-7.11f,x)*Ramp(-1.18f,-2.361f,x);
        float apron=Ramp(-23.9f,-21.36f,x)*Ramp(-8.82f,-11.38f,x)*Ramp(3.255f,.997f,Mathf.Abs(z+17.764f)+shoulder*.421f);
        return Mathf.Max(Mathf.Max(lane,cross),Mathf.Max(Mathf.Max(back,skid*.843f),Mathf.Max(apron,Channel(x,z))));
    }
    static float RawGrade(float x,float z) {
        float edge=Margin(x,z);
        if(edge>.01f) {
            float bank=Ramp(.1f,2.08f,edge)*Ramp(5.51f,2.11f,edge);
            float rise=Ramp(1.69f,8.42f,edge);
            float rumple=Mathf.Sin(x*.386f+z*.242f)*.37f+Mathf.Cos(x*.16f-z*.43f)*.29f;
            float hill=Ramp(4.87f,20.5f,edge)*(.918f+Mathf.Sin(.14f*x+.17f*z)*1.29f+Mathf.Cos(x*.071f-z*.096f)*.49f);
            return -.026f-.386f*bank+rise*(.923f+rumple)+hill;
        }
        if(x< -13.36f&&x> -21.64f&&z> -21.91f&&z< -13.68f)return -.034f;
        if(Mathf.Abs(x)<8.53f&&z>13.92f&&z<26.62f||Mathf.Abs(x)>12.53f&&Mathf.Abs(x)<23.68f&&z>-9.46f&&z<5.39f)
            return -.034f;
        float wave=.0069f*Mathf.Sin(1.44f*x-.884f*z)+.0041f*Mathf.Sin(3.326f*z+4.03f*x)+.0039f*Mathf.Cos(x*.89f+z*1.78f);
        float w=Mathf.Abs(x-Lane(z));
        float road=Ramp(3.259f,1.226f,w)*Ramp(14.56f,12.22f,z);
        float rut=Ramp(.368f,.018f,Mathf.Abs(w-.93f));
        float crown=.0198f-.0255f*rut-.0074f*w;
        float verge=Ramp(-2.1f,-.45f,edge);
        float level=-.029f+wave+road*crown;
        float baseLevel=Mathf.Clamp(Mathf.Lerp(level,-.028f,verge),-.049f,-.005f);
        if(x<23.53f||x>27.63f)return baseLevel;
        float wash=-.112f+wave*.403f+.011f*Mathf.Sin(x*2.916f+z*1.384f)+.006f*Mathf.Sin(z*.708f);
        return Mathf.Lerp(baseLevel,Mathf.Max(wash,-.126f),Channel(x,z));
    }

    static float[] knotX,knotZ,soilY;
    static int Interval(float[] grid,float coord){
        int lo=0,hi=grid.Length-1;
        while(hi-lo>1) {
            int m=(lo+hi)>>1;
            if(coord<grid[m])hi=m;else lo=m;
        }
        return lo;
    }
    // Match the actual triangle under a prop instead of sampling between
    // generation knots. This keeps flat foot/contact shadows off the rut wall.
    static float BareGround(float x,float z){
        if(soilY==null)return RawGrade(x,z);
        int i=Interval(knotX,x),j=Interval(knotZ,z),width=knotX.Length;
        float u=Mathf.InverseLerp(knotX[i],knotX[i+1],x);
        float v=Mathf.InverseLerp(knotZ[j],knotZ[j+1],z);
        int k=i+j*width;
        float a=soilY[k],b=soilY[k+1],c=soilY[k+width],d=soilY[k+1+width];
        if(((i+j)&1)==0)
            return u<v?a+(c-a)*v+(d-c)*u:a+(b-a)*u+(d-b)*v;
        return u+v<=1?a+(b-a)*u+(c-a)*v:d+(c-d)*(1-u)+(b-d)*(1-v);
    }
    // This is the visible field floor, excluding movable objects and platforms.
    // The room at -81.7 has a separate collider and its own shadow surface.
    public static float Grade(float x,float z){
        if(Underground)return LowWater.Grade(x,z);
        float ax=Mathf.Abs(x);
        if(x< -13.456f&&x> -21.544f&&z> -21.846f&&z< -13.754f)return .004f;
        if(x>=16.003f&&x<=17.612f&&z>5.351f&&z<6.774f)return z<6.598f?.013f:.022f;
        if(ax<2.057f&&Mathf.Abs(z-13.664f)<.177f)return .048f;
        if(ax<=8.44f&&z>=14.005f&&z<=26.495f)return .003f;
        if(Mathf.Abs(z+1.91f)<1.384f) {
            float d=12.8f-ax;
            if(Mathf.Abs(d-.042f)<=.104f)return .024f;
            float length=x<0?.862f:.668f;
            if(d>=-.183f&&d<=length+.032f)
                return Mathf.Lerp(.012f,-.009f,Mathf.InverseLerp(-.183f,length,d));
            if(x>0&&Mathf.Abs(d+.478f)<.171f)return .012f;
        }
        if(ax>=12.795f&&ax<=23.405f&&z>=-8.94f&&z<=5.12f)return .006f;
        return BareGround(x,z);
    }

    struct EarthKnot {
        public Vector3 p,n;
        public Color32 c;
        public float fraction;
        public Vector4 light;
    }
    static List<float> Stations(bool along) {
        int lo=along?-27:-28,hi=along?30:28;
        var line=new List<float>(90){lo-29f,lo-21f,lo-14f,lo-9f,lo-6f,lo-4f,lo-3f,lo-2f,lo-1f};
        for(int i=lo;i<hi;i++){
            // Extra knots along both wheel lines, including their lateral wander.
            int steps=along?(i>=-6&&i<2?2:1):(i>=-3&&i<2?4:i>=24&&i<27?3:i>=-5&&i<4?2:1);
            for(int j=0;j<steps;j++)line.Add(i+j/(float)steps);
        }
        line.Add(hi);
        for(int j=1;j<5;j++)line.Add(hi+j);
        line.Add(hi+6);line.Add(hi+9);line.Add(hi+14);line.Add(hi+21);line.Add(hi+29);
        return line;
    }
    EarthKnot Knot(float x,float z) {
        float h=RawGrade(x,z),fraction=Towpath(x,z);
        Vector3 p=new Vector3(x,h,z);
        var n=new Vector3(RawGrade(x-.135f,z)-RawGrade(x+.135f,z),.27f,RawGrade(x,z-.135f)-RawGrade(x,z+.135f)).normalized;
        float spot=.493f*Mathf.PerlinNoise(13.627f+x*.19f,31.114f+z*.211f)+.507f*Mathf.PerlinNoise(7.163f+x*.615f,33.673f+z*.594f);
        float l=.68f+.55f*spot;
        float margin=Ramp(-5.16f,.94f,Margin(x,z));
        float shade=(1-.321f*margin)*(1-.34f*Channel(x,z));
        Color32 dirt=new Color32(166,166,148,177);
        Color32 clay=new Color32(166,175,172,147);
        Color32 c=Color32.Lerp(dirt,clay,fraction);
        c.r=(byte)Mathf.Clamp(c.r*l*shade,0,255);
        c.g=(byte)Mathf.Clamp(c.g*l*shade*(1+margin*.043f),0,255);
        c.b=(byte)Mathf.Clamp(c.b*l*shade*(1-margin*.17f),0,255);
        return new EarthKnot{p=p,n=n,c=c,fraction=fraction,light=Bake(p,n)};
    }
    // A connected height field with indexed knots. Adjacent cells have the same
    // normal and global UV at a seam, including where a lighting batch ends.
    internal void GroundWorks(){
        var xs=Stations(false);var zs=Stations(true);
        int width=xs.Count,height=zs.Count;
        var knots=new EarthKnot[width*height];
        for(int j=0;j<height;j++)for(int i=0;i<width;i++)knots[i+j*width]=Knot(xs[i],zs[j]);
        if(soilY==null){
            knotX=xs.ToArray();knotZ=zs.ToArray();soilY=new float[knots.Length];
            for(int k=0;k<knots.Length;k++)soilY[k]=knots[k].p.y;
        }
        var indices=new Dictionary<Batch,Dictionary<int,int>>();
        int Join(Batch chunk,int at,int layer){
            int key=at*3+layer;
            if(!indices.TryGetValue(chunk,out var cache))indices.Add(chunk,cache=new Dictionary<int,int>());
            if(cache.TryGetValue(key,out int old))return old;
            int id=chunk.p.Count;
            cache.Add(key,id);
            var v=knots[at];
            var c=v.c;
            c.a=layer==2?(byte)Mathf.RoundToInt(v.fraction*240):layer==0?(byte)178:(byte)147;
            float family=layer==0?5:layer==1?7:7.25f;
            chunk.p.Add(v.p);chunk.n.Add(v.n);chunk.c.Add(c);chunk.b.Add(v.light);
            chunk.uv.Add(new Vector3((v.p.x+.008f*v.p.z)*.319f,(-v.p.z+.008f*v.p.x)*.319f,family));
            return id;
        }
        for(int i=0;i<width-1;i++)for(int j=0;j<height-1;j++) {
            int a=i+j*width,b=a+1,c=a+width,d=c+1;
            // Slabs fully hide these earth triangles. Keep all height samples
            // for the physical floor and retain a seam strip around all sills.
            float left=xs[i],right=xs[i+1],near=zs[j],far=zs[j+1];
            if(left> -8.28f&&right<8.28f&&near>14.07f&&far<26.46f)continue;
            if(left> -21.42f&&right< -13.58f&&near> -21.73f&&far< -13.89f)continue;
            if(near> -8.88f&&far<5.06f&&((left>12.88f&&right<23.34f)||(left> -23.34f&&right< -12.88f)))continue;
            var batch=Choose((knots[a].p+knots[d].p)*.5f);
            float total=knots[a].fraction+knots[b].fraction+knots[c].fraction+knots[d].fraction;
            int layer=total<=.0005f?0:total>=3.9995f?1:2;
            int p=Join(batch,a,layer),q=Join(batch,b,layer),r=Join(batch,c,layer),s=Join(batch,d,layer);
            if((i+j)%2==0){
                batch.tri.Add(p);batch.tri.Add(r);batch.tri.Add(s);
                batch.tri.Add(s);batch.tri.Add(q);batch.tri.Add(p);
            }else{
                batch.tri.Add(p);batch.tri.Add(r);batch.tri.Add(q);
                batch.tri.Add(q);batch.tri.Add(r);batch.tri.Add(s);
            }
        }
    }
}
}
