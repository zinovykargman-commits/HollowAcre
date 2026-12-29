using UnityEngine;
using System.Collections.Generic;

namespace HollowAcre {
public sealed partial class Yard {
    // Two small, fixed-topology meshes. The downpipe has its own local bounds.
    // The field mesh holds both the spillway and up to three local footfalls.
    // Both use a single shared translucent shader with no particle system or colliders.
    RainSpill barrelWater,drainWater;
    public void InstallRainwater(){
        var shader=Resources.Load<Shader>("Shaders/Runoff");
        bool use=shader&&shader.isSupported;
        Material water=use?new Material(shader){enableInstancing=true}:Art.world;
        barrelWater=new RainSpill(this,false,water,use);
        drainWater=new RainSpill(this,true,water,use);
    }
    void FlowRain(Vector3 eye,float dt,float time,bool reset){
        barrelWater?.Tick(eye,dt,time,reset);
        drainWater?.Tick(eye,dt,time,reset);
    }
    sealed class RainSpill {
        static readonly Vector3 U=Vector3.up,H=Vector3.right,F=Vector3.forward;
        static readonly Vector3 well=new Vector3(-22.160f,.7738f,-20.637f);
        static readonly Vector3 strike=new Vector3(-22.179f,.7754f,-20.611f);
        static readonly Vector3 mouth=new Vector3(26.709f,.026f,6.876f);
        static readonly Vector3 drain=new Vector3(26.274f,-.092f,6.887f);
        readonly bool ditch,film;
        readonly Yard site;
        readonly Batch streams=new Batch();
        readonly Mesh shape;
        readonly MeshRenderer surface;
        readonly int segments;
        bool first=true;
        float deadline=-1;
        float time;
        readonly Vector3[] centres=new Vector3[3];
        readonly float[] contacts={-10,-10,-10};
        int next;
        bool wading;
        Vector3 last;
        float stride;
        int face;

        public RainSpill(Yard site,bool ditch,Material water,bool film){
            this.site=site;
            this.film=film;
            this.ditch=ditch;
            segments=Art.Quest2?12:17;
            shape=new Mesh{name=ditch?"Water leaving the grate":"Drum and downspout"};
            shape.MarkDynamic();
            Draw(0);
            first=false;
            shape.SetVertices(streams.p);
            shape.SetNormals(streams.n);
            shape.SetColors(streams.c);
            shape.SetUVs(0,streams.uv);shape.SetUVs(1,streams.b);
            shape.SetTriangles(streams.tri,0);
            shape.bounds=ditch?new Bounds(new Vector3(25.51f,.179f,1.1f),new Vector3(4.72f,1.34f,50.61f)):
                new Bounds(well,new Vector3(.769f,1.05f,.766f));
            surface=Art.Draw(Art.Node(shape.name,site.root),shape,water);
            site.batches++;site.triangles+=streams.tri.Count/3;
        }
        static Vector3 Flat(Vector3 p,float height=.0047f){
            p.y=Grade(p.x,p.z)+height;return p;
        }
        public void Strike(Vector3 point){
            centres[next]=point;contacts[next]=time;
            next=(next+1)%3;deadline=-1;
        }
        void Wade(Vector3 eye,float t,bool reset){
            bool wet=InChannel(eye);
            if(reset)for(int i=0;i<3;i++)contacts[i]=-10;
            if(!wet){wading=false;return;}
            var p=new Vector3(eye.x,0,eye.z);
            var step=p-last;
            if(!wading||reset||step.sqrMagnitude>2.56f){
                wading=true;stride=.21f;last=p;return;
            }
            if(step.sqrMagnitude<.000441f)return;
            stride+=step.magnitude;last=p;
            if(stride<.553f)return;
            stride%=.553f;
            face=1-face;
            var r=Vector3.Cross(step.normalized,U);
            var touch=p+r*(face==1?.108f:-.108f);
            centres[next]=touch;contacts[next]=t;
            next=(next+1)%3;
        }
        public void Tick(Vector3 eye,float dt,float elapsed,bool reset){
            if(reset){time=elapsed;deadline=-1;}
            else if(dt>0){
                time+=dt;
                if(Mathf.Abs(elapsed-time)>.39f)time=elapsed;
            }
            if(ditch)Wade(eye,time,reset);
            bool close=ditch?(eye-drain).sqrMagnitude<164f||eye.x>21.75f&&Mathf.Abs(eye.z)<26.3f:
                (eye-well).sqrMagnitude<115f;
            if(close!=surface.enabled){surface.enabled=close;deadline=-1;}
            if(!close||!reset&&time<deadline)return;
            float distance=ditch?(eye-drain).sqrMagnitude:(eye-well).sqrMagnitude;
            bool near=distance<25||ditch&&wading;
            deadline=time+(near?(Art.Quest2?.041f:.027f):.103f);
            Draw(time);
            shape.SetVertices(streams.p,0,streams.p.Count,UnityEngine.Rendering.MeshUpdateFlags.DontRecalculateBounds);
        }
        void Draw(float t){
            streams.p.Clear();
            if(ditch)Outfall(t);else Drip(t);
        }
        void Face(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Vector3 n,string tint,float rough=.186f,bool reverse=false,
                  int kind=3,float x0=0,float x1=0,float z0=0,float z1=0){
            int v=streams.p.Count;
            if(first){
                var rgb=site.Pigment(film?tint:kind==2?"232922":"3f4741",film?rough:.488f);
                var light=film?Vector4.one:site.Bake((a+b+c+d)*.25f,n);
                for(int j=0;j<4;j++){
                    streams.n.Add(n);
                    streams.uv.Add(new Vector3(j==0||j==3?x0:x1,j<2?z0:z1,film?kind:-1));
                    streams.c.Add(rgb);
                    streams.b.Add(light);
                }
                var q=streams.tri;
                if(kind!=0){q.Add(v);q.Add(v+1);q.Add(v+2);}
                q.Add(v);q.Add(v+2);q.Add(v+3);
                if(reverse){
                    if(kind!=0){q.Add(v+2);q.Add(v+1);q.Add(v);}
                    q.Add(v+3);q.Add(v+2);q.Add(v);
                }
            }
            streams.p.Add(a);streams.p.Add(b);streams.p.Add(c);streams.p.Add(d);
        }
        static Vector3 Sun(float a)=>new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
        static float Cycle(float a)=>a-Mathf.Floor(a);
        void Crest(Vector3 p,float age,float radius,float wide,float phase,bool water,bool trail){
            // Let each crest spread and thin. The oldest of the three wakes
            // vanishes before its slot is reused at a normal walking pace.
            if(age>=1&&!first){
                for(int m=0;m<4*segments;m++)streams.p.Add(p);
                return;
            }
            float remain=1-age;
            float r=.0074f+radius*(1-remain*remain);
            float width=wide*remain;
            int count=segments;
            float angle=phase;
            Vector3 Rim(float u){
                var d=Sun(u);
                float scale=water?1+.043f*Mathf.Cos(u*3.41f+phase):1;
                var c=p+new Vector3(d.x*scale*r,0,d.z*r*(trail?.758f:1));
                return water?Flat(c):c;
            }
            var a=Rim(angle);
            for(int j=0;j<count;j++){
                float hi=phase+(j+1)*(6.2831853f/count);
                var b=Rim(hi);
                float w=j%5==2&&water?.21f*width:width;
                var c=b+Sun(hi)*w+U*(w*.254f);
                var d=a+Sun(angle)*w+U*(w*.254f);
                var n=(U+Sun((hi+angle)*.5f)*-.226f).normalized;
                Face(a,b,c,d,n,j%3==0?"747d77":water?"505d5d":"566965",.111f);
                angle=hi;a=b;
            }
        }
        void Drops(Vector3 p,float t,int number,float spread,float height,float length){
            for(int j=0;j<number;j++){
                var u=Cycle(t*(4.84f+.673f*(j%3))+j*.7891f);
                var d=Sun(j*2.39996f+.646f);
                float top=height*(.521f+.079f*(j%7));
                var pt=p+U*(4*top*u*(1-u))+d*(.012f+spread*u);
                var w=(1-u)*.0035f+.0012f;
                var v=(U*(.442f-u)*2.589f+d*.353f)*length;
                var side=Vector3.Cross(U,d)*w;
                Face(pt-side,pt+side,pt+v+side*.58f,pt+v-side*.58f,(U+d*.42f).normalized,j%2==0?"91a092":"6f8582",.108f,true,4);
            }
        }
        void Drip(float t){
            // Dark water just inside the rolled lip. A continuous falling jet
            // enters off centre with two short-lived, expanding ripples.
            Vector3 Edge(float a){
                float h=.0013f*Mathf.Sin(3*a+6.883f*t);
                return well+Sun(a)*.273f+U*h;
            }
            int n=segments+5;
            for(int j=0;j<n;j++){
                float a=j*6.2831853f/n,b=(j+1)*6.2831853f/n;
                Face(well,well,Edge(b),Edge(a),U,"25312e",.115f,false,0);
            }
            Vector3 Run(float u)=>new Vector3(-22.037f-.142f*u,1.062f-.288f*u*u,-20.611f+.0027f*u*Mathf.Sin(33*t-7*u));
            int sides=Art.Quest2?4:6;
            for(int j=0;j<6;j++){
                float s=j/6f,e=(j+1)/6f;
                var a=Run(s);var b=Run(e);
                Vector3 Wall(float u,float r){
                    var normal=(U*.142f-H*(.552f*u)).normalized;
                    return (normal*Mathf.Cos(r)+F*Mathf.Sin(r))*(.0181f-.0099f*u+.0017f*Mathf.Sin(16*u-t*23));
                }
                for(int k=0;k<sides;k++){
                    float r=k*6.2831853f/sides,q=(k+1)*6.2831853f/sides;
                    var p=Wall(s,r);var f=Wall(e,r);
                    Face(a+p,b+f,b+Wall(e,q),a+Wall(s,q),(p+f).normalized,k==2?"9aa8a0":k==1?"708885":"475957",.104f,true,1);
                }
            }
            for(int j=0;j<2;j++)Crest(strike,Cycle(t*2.47f+j*.5f),.208f,.0088f,j*1.57f,false,false);
            Drops(strike,t,Art.Quest2?6:9,.063f,.041f,.0078f);
        }
        void Outfall(float t){
            // The spill sheet folds over a broken sill, flattens onto the
            // exposed clay, then parts in the direction of the channel.
            Vector3 Course(float a,float u){
                float x=mouth.x-.654f*a;
                float z=mouth.z+u*(.137f+.128f*a+.033f*Mathf.Sin(10.16f*a+u*1.74f))+.142f*a*a;
                float ground=Grade(x,z);
                float wave=Mathf.Sin(u*11.76f+a*14.1f-t*8.611f)+.56f*Mathf.Sin(u*7.1f+a*19.6f-t*12.91f);
                float f=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.251f,.704f,a));
                float h=Mathf.Lerp(mouth.y-.021f*a,ground+.0041f,f)+(.0051f*wave+.014f)*(1-a);
                return new Vector3(x,h,z);
            }
            int columns=Art.Quest2?5:7;
            for(int j=0;j<7;j++)for(int k=0;k<columns;k++){
                float s=j/7f,e=(j+1)/7f;
                float u=k*(2f/columns)-1,v=(k+1)*(2f/columns)-1;
                var a=Course(s,u);var b=Course(e,u);var c=Course(e,v);var d=Course(s,v);
                var n=Vector3.Cross(b-a,d-a).normalized;
                Face(a,b,c,d,n,j>4?"414844":k%4==1?"45504b":"3d4642",.131f,false,2,s,e,u,v);
            }
            for(int j=0;j<6;j++){
                float s=Cycle(t*(.877f+j*.036f)+j*.618f)*.738f+.073f;
                float v=(j-2.54f)*.31f;
                var a=Course(s,v)+U*.012f;
                var b=Course(s+.089f,v+.021f)+U*.012f;
                Face(a,b,b+F*.0031f,a+F*.008f,U,"849284",.119f,true,4);
            }
            var impact=Flat(drain,.021f);
            Drops(impact,t,Art.Quest2?7:11,.089f,.053f,.0076f);
            for(int j=0;j<2;j++)Crest(drain,Cycle(t*1.048f+j*.497f),.314f,.011f,j*1.956f,true,true);
            for(int j=0;j<3;j++){
                float age=Mathf.Clamp01((t-contacts[j])/1.15f);
                var center=age<1?centres[j]:drain;
                Crest(center,age,.431f,.018f,1.07f*j,true,false);
            }
        }
    }
}
}
