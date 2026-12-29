using UnityEngine;
using static UnityEngine.Mathf;
using static HollowAcre.Art;

namespace HollowAcre {
public sealed partial class LowWater {
    readonly struct Drip {
        public readonly Vector3 point;
        public readonly float period,phase,force;
        public Drip(Vector3 source,float delay,float fraction,float strength){
            point=source;period=delay;phase=fraction;force=strength;
        }
    }
    static readonly Drip[] leaks={
        new Drip(P(-1.225f,2.812f,-14.623f),1.874f,.3f,.432f),
        new Drip(P(.617f,3.816f,-5.535f),1.231f,.571f,.342f),
        new Drip(P(1.89f,3.678f,18.304f),1.694f,.12f,.531f),
        new Drip(P(-18.56f,1.306f,2.626f),1.042f,.231f,.388f),
        new Drip(P(-15.852f,2.07f,23.912f),3.063f,.639f,.357f),
        new Drip(P(15.891f,1.209f,18.969f),1.417f,.213f,.481f)
    };
    static readonly int weatherId=Shader.PropertyToID("_StationTime");
    Transform motes;
    readonly float[] previousFalls=new float[leaks.Length];
    partial void Atmospheric(Vector3 eye,float clock,float dt,int pumpMask,bool blackout,bool restart){
        Shader.SetGlobalVector(weatherId,new Vector4(flowTime,level,(pumpMask&1)==0?0:1,(pumpMask&2)==0?0:1));
        for(int k=0;k<leaks.Length;k++){
            var line=leaks[k];
            float fall=Sqrt(Max(.002f,.203874f*(line.point.y-level)));
            float q=Repeat(flowTime/line.period+line.phase,1)*line.period;
            if(!restart&&previousFalls[k]<fall&&q>=fall&&GroundDistance(eye,line.point)<7.6f)
                Wake(line.point,line.force);
            previousFalls[k]=q;
        }
    }
    partial void Airborne(){
        // One batch for airborne lint, bead trajectories and pressure mist.
        // Every drop falls under 9.81 m/s². The water ring is timed from the
        // moving surface, so the splash still lands after the pumps engage.
        int capacity=2048;
        var pos=new System.Collections.Generic.List<Vector3>(capacity);
        var uv=new System.Collections.Generic.List<Vector4>(capacity);
        var data=new System.Collections.Generic.List<Vector4>(capacity);
        var tint=new System.Collections.Generic.List<Color32>(capacity);
        var tri=new System.Collections.Generic.List<int>(capacity);
        void Particle(Vector3 location,float period,float width,float height,float spread,float phase,float type,string colour,float opacity){
            int start=pos.Count;
            Color32 pigment=Hex(colour);
            pigment.a=(byte)RoundToInt(Clamp01(opacity)*255f);
            for(int k=0;k<4;k++){
                pos.Add(location);tint.Add(pigment);
                uv.Add(new Vector4(k%2==0?-1:1,k<2?-1:1,phase,type));
                data.Add(new Vector4(period,width,height,spread));
            }
            tri.Add(start);tri.Add(start+2);tri.Add(start+1);
            tri.Add(start+1);tri.Add(start+2);tri.Add(start+3);
        }
        foreach(var jet in leaks){
            Particle(jet.point,jet.period,.0091f,.049f,0,jet.phase,1,"bdd9d0",.719f);
            for(int j=0;j<5;j++)
                Particle(jet.point,jet.period,.009f,.013f,j*1.256637f,jet.phase,2,"a3c4be",.723f);
        }
        foreach(var luminaire in fixtures){
            if(luminaire.dust<.023f)continue;
            for(int j=0;j<8;j++){
                Vector3 loc=luminaire.point+P(Grain(-.82f,.82f),.087f,Grain(-.78f,.78f));
                float r=Grain(.005f,.013f);
                Particle(loc,Grain(6.26f,13.7f),r,.8f*r,Min(4.4f,loc.y-.251f),Grain(),0,luminaire.colour,Grain(.129f,.351f));
            }
        }
        for(int j=0;j<40;j++){
            var p=P(-1.148f+Grain(-1.66f,1.61f),5.719f+Grain(-.387f,.662f),Grain(6.572f,10.437f));
            float r=Grain(.0072f,.0145f);
            Particle(p,Grain(7.474f,14.141f),r,r,Grain(2.021f,4.452f),Grain(),0,"85c2c3",Grain(.11f,.324f));
        }
        for(int i=0;i<2;i++){
            Vector3 hub=i==0?P(-5.281f,2.498f,.843f):P(5.097f,2.462f,3.561f);
            for(int j=0;j<16;j++){
                Particle(hub,Grain(1.452f,2.113f),Grain(.2f,.492f),Grain(.178f,.692f),Grain(1.222f,2.315f),
                    Grain(),3+i,"aeb9b1",Grain(.034f,.09f));
            }
        }
        // A pressure tapping high on each plinth vents trapped air and rusty
        // priming water. Two short pulses land over the iron floor strainers.
        var bleed=new System.Random(5642);
        float Drop(float a,float b)=>a+(b-a)*(float)bleed.NextDouble();
        for(int i=0;i<2;i++){
            var mouth=TestCock(i);
            int kind=5+i*3;
            for(int j=0;j<94;j++){
                float phase=j<72?Lerp(.18f,1.078f,j/71f):Lerp(1.34f,1.65f,(j-72)/21f);
                phase+=Drop(-.0026f,.0026f);
                float angle=Drop(0,2*PI);
                string ink=j<18?"b99f78":j%3==0?"b5c0b6":"93aba9";
                float fade=(j<72?1:.71f)*Drop(.61f,.837f);
                Particle(mouth,Drop(.011f,j%7==0?.227f:.047f),Drop(.007f,.013f),Drop(.031f,.044f),angle,phase,kind,ink,fade);
                if(j%3!=0)Particle(mouth,Drop(.137f,.361f),Drop(.006f,.014f),Drop(.009f,.023f),angle,phase,kind+1,ink,fade*.879f);
                if(j%4==0)Particle(mouth,Drop(.424f,.731f),Drop(.061f,.174f),Drop(.052f,.162f),
                    angle,phase,kind+2,"acc4bc",Drop(.086f,.224f));
            }
        }
        var mesh=new Mesh{name="Water / moving beads"};
        mesh.SetVertices(pos);mesh.SetColors(tint);mesh.SetUVs(0,uv);mesh.SetUVs(1,data);mesh.SetTriangles(tri,0);
        var b=mesh.bounds;b.Expand(P(3.2f,10.8f,3.2f));mesh.bounds=b;mesh.UploadMeshData(true);
        motes=Node("Spillway / airborne water",root);
        Draw(motes,mesh,Art.Material("LowWaterTrace"));
        yard.triangles+=tri.Count/3;yard.batches++;
    }
}
}
