using UnityEngine;
using static UnityEngine.Mathf;
using static HollowAcre.Art;
using System.Collections.Generic;

namespace HollowAcre {
public sealed partial class Yard {
    internal Vector4 ReflectedFloor(Vector3 p)=>Bake(p,Vector3.up);
}
public sealed partial class LowWater {
    // Torn piece of oilskin snagged under a slot in the western strainer.
    // Its free end pivots around the trapped edge before pressure pins it.
    const int materialRows=16,materialColumns=8;
    const int pointCount=materialRows*materialColumns;
    readonly Vector3[] seam=new Vector3[materialRows],rags=new Vector3[pointCount],ridges=new Vector3[pointCount];
    readonly float[] warp=new float[pointCount],width=new float[pointCount],fray=new float[pointCount];
    Vector3 hem;
    Mesh oilskin;
    bool flat;
    void FitScrap(){
        hem=Strainer(0)+P(-.164f,.015f,.036f);
        oilskin=new Mesh{name="Sheared oilskin"};
        oilskin.MarkDynamic();
        var tri=new List<int>(pointCount*7);
        var tone=new List<Color32>(pointCount);
        var texture=new List<Vector3>(pointCount);
        var contact=new List<Vector4>(pointCount);
        var lighting=yard.ReflectedFloor(hem);
        var rng=new System.Random(4208);
        float V(float a,float b)=>Lerp(a,b,(float)rng.NextDouble());
        var crimp=new[]{-.011f,.004f,-.027f,.015f,-.041f,-.022f,.012f,-.015f};
        for(int i=0;i<materialRows;i++){
            float s=i/(float)(materialRows-1);
            float amplitude=.028f+.015f*(1-s)+V(0,.009f);
            for(int j=0;j<materialColumns;j++){
                int k=i*materialColumns+j;
                float f=j/(float)(materialColumns-1);
                float w=2*f-1;
                bool edge=j==0||j==materialColumns-1;
                width[k]=w*(amplitude+V(-.003f,.003f))*(edge&&i%4==2?.796f:1);
                warp[k]=V(.001f,.005f)+.0073f*Sin(5*s+w*4.32f);
                fray[k]=i==materialRows-1?crimp[j]:i==materialRows-2?.34f*crimp[j]:V(-.002f,.002f);
                if(i==0)fray[k]=.026f*w;
                Color ink=Hex(i==0||i==materialRows-1?"4d2314":i==8||i==9?"b4af8c":i==7||i==10?"b49350":edge?"662a1e":"a84727");
                float dirt=V(.755f,1.015f)*(i>10?.784f:1);
                if(i>2&&i<7&&j*.716f+1<i)ink=Color.Lerp(ink,Hex("571406"),V(.23f,.876f));
                ink*=dirt;ink.a=.64f;tone.Add(ink);
                texture.Add(new Vector3(f*.341f,s*1.522f,0));contact.Add(lighting);
                if(j+1>=materialColumns||i+1>=materialRows||i>12&&j==(i==13?0:4))continue;
                int next=k+materialColumns;
                tri.Add(k);tri.Add(k+1);tri.Add(next+1);
                tri.Add(k);tri.Add(next+1);tri.Add(next);
                tri.Add(next+1);tri.Add(k+1);tri.Add(k);
                tri.Add(next);tri.Add(next+1);tri.Add(k);
            }
        }
        oilskin.vertices=rags;oilskin.normals=ridges;oilskin.SetColors(tone);
        oilskin.SetUVs(0,texture);oilskin.SetUVs(1,contact);oilskin.SetTriangles(tri,0);
        // Construct the full sweep before Catalog derives its room membership.
        DrapeScrap(hem,true);
        Draw(Node("Intake / torn cuff",root),oilskin,Art.world);
        yard.triangles+=tri.Count/3;yard.batches++;
    }
    void DrapeScrap(Vector3 eye,bool reset){
        var edge=machines[0];
        float t=edge.age;
        bool still=t>2.25f||level<.0032f;
        if(!reset&&((still&&flat)||GroundDistance(eye,hem)>8.4f))return;
        flat=still;
        float high=Max(0,SurfaceAt(hem)-hem.y);
        float now=flowTime;
        seam[0]=hem;
        for(int i=1;i<materialRows;i++){
            float s=i/(float)(materialRows-1);
            float drag=SmoothStep(0,1,InverseLerp(.277f+.313f*s,1.261f+.719f*s,t));
            float pin=SmoothStep(0,1,InverseLerp(.707f+.354f*s,1.611f+.491f*s,t));
            float free=(1-pin)*Clamp01(high*17);
            float twitch=.181f*Sin(1.854f*now-3*s)+.231f*Sin(.763f*now+5*s);
            float heading=Lerp(-2.711f+.492f*Sin(5.05f*s),-.389f+.642f*Sin(5.51f*s),drag)+free*twitch;
            float height=high*(1-pin)+.008f*free*Sin(3.91f*now+8*s)+.0066f*Abs(Sin(8.782f*s));
            float step=Clamp(hem.y+height-seam[i-1].y,-.0248f,.0248f);
            float along=Sqrt(.029f*.029f-step*step);
            seam[i]=seam[i-1]+P(Cos(heading)*along,step,Sin(heading)*along);
        }
        for(int i=0;i<materialRows;i++){
            float s=i/(float)(materialRows-1);
            var forward=(seam[Min(i+1,materialRows-1)]-seam[Max(0,i-1)]).normalized;
            var side=Vector3.Cross(forward,Y).normalized;
            var rise=Vector3.Cross(side,forward).normalized;
            float turn=.292f*Sin(7.37f*s)+.302f*Cos(14.4f*s);
            var across=side*Cos(turn)+rise*Sin(turn);
            Vector3 top=Vector3.Cross(across,forward).normalized;
            for(int j=0;j<materialColumns;j++){
                int k=i*materialColumns+j;
                Vector3 p=seam[i]+across*width[k]+top*warp[k]+forward*fray[k];
                p.y=Max(.0143f,p.y);
                rags[k]=p;
                ridges[k]=(top-across*((warp[i*materialColumns+Min(j+1,materialColumns-1)]-warp[i*materialColumns+Max(0,j-1)])*34)).normalized;
            }
        }
        var flags=UnityEngine.Rendering.MeshUpdateFlags.DontRecalculateBounds;
        oilskin.SetVertices(rags,0,rags.Length,flags);
        oilskin.SetNormals(ridges,0,ridges.Length,flags);
        if(reset)oilskin.bounds=new Bounds(hem,P(1.12f,.34f,1.12f));
    }
}
}
