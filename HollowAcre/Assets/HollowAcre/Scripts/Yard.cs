using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Random=System.Random;
using static HollowAcre.Art;

namespace HollowAcre {
public static class Plan {
    public static readonly Vector3[] Nests={new Vector3(-19.7f,0,1.05f),new Vector3(19.2f,0,-4.8f),new Vector3(-3.4f,0,22.75f)};
    public static readonly string[] Names={"PUMP HOUSE","HATCHERY","BARN"};
    public static readonly Vector3[] Stations={Nests[0]+new Vector3(1,1.07f,-.32f),Nests[1]+new Vector3(-.9f,1.07f,.25f),Nests[2]+new Vector3(.68f,1.07f,-.8f)};
    public static readonly Vector3 Arrival=new Vector3(0,0,-20.4f), Base=new Vector3(0,0,-81.7f), Truck=new Vector3(-2.22f,1.25f,-20.4f),
        Trap=new Vector3(0,0,6.8f), Switch=new Vector3(4.22f,1.08f,2.4f), Exit=new Vector3(4,1.18f,-73.71f);
    public static readonly Vector3[] Ammo={new Vector3(-11.726f,.98f,-6.65f),new Vector3(11.675f,.98f,2.54f),new Vector3(5.98f,.98f,15.35f),new Vector3(-2.6f,.98f,-18.0f)};
    public static readonly Vector3[] Guns={new Vector3(-1.05f,1.01f,-76.55f),new Vector3(1.05f,1.01f,-76.5f)};
    public static readonly Vector3[] Running={new Vector3(-10,0,12),new Vector3(-12,0,-2),new Vector3(-9.5f,0,-11),new Vector3(9,0,-11),new Vector3(11.5f,0,-1),new Vector3(9,0,11),new Vector3(1,0,14),new Vector3(-1,0,1)};
    public const float MaxX=28, MinZ=-27,MaxZ=30;
    public static int Building(Vector3 p){
        if(p.z<-60)return 4;
        if(p.z>14 && p.z<26.5f && Mathf.Abs(p.x)<8.4f)return 3;
        if(p.x<-12.8f&&p.x>-23.4f&&p.z>-8.9f&&p.z<5.15f)return 1;
        if(p.x>12.8f&&p.x<23.4f&&p.z>-9.3f&&p.z<5.15f)return 2;
        if(p.x< -13.5f&&p.x> -21.5f&&p.z> -21.8f&&p.z< -13.8f)return 6;
        return 0;
    }
}
public sealed partial class Yard {
    struct Pool {public Vector3 pos;public float r2;public Vector3 rgb;public int building;}
    public class Batch {
        public readonly List<Vector3> p=new List<Vector3>(),n=new List<Vector3>(),uv=new List<Vector3>();
        public readonly List<Color32> c=new List<Color32>();
        public readonly List<Vector4> b=new List<Vector4>();
        public readonly List<int> tri=new List<int>();
        public List<Vector2> chart;
        public MeshRenderer Bake(Transform group,string id,Material m){
            if(p.Count==0)return null;
            var mesh=new Mesh{name=id};
            if(p.Count>65534)mesh.indexFormat=IndexFormat.UInt32;
            mesh.SetVertices(p);mesh.SetNormals(n);mesh.SetColors(c);mesh.SetUVs(0,uv);mesh.SetUVs(1,b);mesh.SetTriangles(tri,0);
            if(chart!=null)mesh.SetUVs(2,chart);
            mesh.RecalculateBounds();mesh.UploadMeshData(true);
            return Art.Draw(Node(id,group),mesh,m);
        }
    }
    public Transform root;
    public int triangles=0,batches=0;
    public List<Transform> halos=new List<Transform>();
    readonly List<Pool> lamps=new List<Pool>();
    readonly Dictionary<int,Batch> map=new Dictionary<int,Batch>();
    readonly Dictionary<string,Color32> inks=new Dictionary<string,Color32>();
    readonly Vector3 up=Vector3.up,rt=Vector3.right,fw=Vector3.forward;
    public Random rng=new Random(3199);
    public float R(float low=0,float high=1)=> (float)rng.NextDouble()*(high-low)+low;
    internal bool sublevel;
    bool farmPlot;
    public Yard(string name){
        root=Node(name);
        sublevel=name.StartsWith("03 /",StringComparison.Ordinal);
        farmPlot=name.StartsWith("02 /",StringComparison.Ordinal);
    }
    [System.Diagnostics.Conditional("ACRE_QA")]
    public void ShadePatch(Vector3 p,float rx,float rz,float strength=.57f,float yaw=0){
        #if ACRE_QA
        if(Mathf.Abs(p.x)>31.9f||Mathf.Abs(p.z)>31.9f)return;
        imprints.Add(FormattableString.Invariant($"S {p.x:0.###} {p.z:0.###} {rx:0.###} {rz:0.###} {strength:0.###} {yaw:0.###}"));
        #endif
    }
    #if ACRE_QA
    readonly List<string> imprints=new List<string>();
    // Export the low-level occluders and fixtures to the offline ground-lighting bake.
    void ShadowPlan() {
        if(!root.name.StartsWith("02 /"))return;
        var path=System.IO.Path.Combine(Review.Dir,"lamps.txt");
        System.IO.Directory.CreateDirectory(Review.Dir);
        using(var w=new System.IO.StreamWriter(path)){
            foreach(var a in root.GetComponentsInChildren<BoxCollider>()){
                var q=a.transform;
                if(q.parent!=root)continue; // Tripod and rolling parts do not cast fixed shadows.
                var m=q.position+q.rotation*a.center;
                var d=a.size;
                if(m.y-d.y*.5f>.43f||m.y+d.y*.5f<.08f||Mathf.Abs(m.x)>34||Mathf.Abs(m.z)>34)continue;
                w.WriteLine(FormattableString.Invariant($"B {m.x} {m.z} {d.x} {d.z} {m.y+d.y*.5f} {q.eulerAngles.y}"));
            }
            foreach(var l in lamps){
                var p=l.pos;float power=Vector3.Dot(l.rgb,new Vector3(.38f,.51f,.11f));
                w.WriteLine(FormattableString.Invariant($"L {p.x} {p.z} {p.y} {Mathf.Sqrt(l.r2)} {power} {l.building}"));
            }
            foreach(var item in imprints)w.WriteLine(item);
        }
    }
    #endif
    partial void FinishStamps();
    public void Dump(){
        #if ACRE_QA
        ShadowPlan();
        #endif
        var surface=BindLighting();
        Haze.Build(root);
        foreach(var kv in map){
            var batch=kv.Value;
            // An uncharted batch has no UV2 stream. Give those distant faces a
            // white contact sampler instead of sampling an undefined coordinate.
            var mesh=batch.Bake(root,"Block "+kv.Key,batch.chart==null?Art.world:surface);
            RegisterStatic(kv.Key>=RoomKey?(kv.Key-RoomKey)/16:0,mesh);
            triangles+=batch.tri.Count/3;batches++;
        }
        FinishStamps();
        FinishBrushwork();
        map.Clear();Debug.Log($"HA_SCENE {root.name} {batches} chunks / {triangles} triangles");
    }
    public void Light(Vector3 p,string rgb,float intensity,float radius){
        Color color=Hex(rgb).linear;
        lamps.Add(new Pool{pos=p,r2=radius*radius,rgb=new Vector3(color.r,color.g,color.b)*intensity,building=sublevel?5:Plan.Building(p)});
    }
    public void Halo(Vector3 p,float diameter,string rgb,float power){
        halos.Add(Glow(root,p,Vector2.one*diameter,rgb,power));
    }
    Vector4 Bake(Vector3 p,Vector3 n){
        int room=sublevel?5:Plan.Building(p+n*.04f);
        bool open=room==0;
        bool bunker=room==4;
        float y=p.y;
        float low=Mathf.Clamp01(y*1.9f);
        float wall=1-Mathf.Abs(n.y);
        float floor=1-.42f*(1-low)*wall;
        Vector3 col;
        if(bunker)col=new Vector3(.112f,.128f,.125f);
        else if(!open)col=new Vector3(.018f,.022f,.032f);
        else col=new Vector3(.046f,.060f,.068f);
        if(!open&&!sublevel){
            float edge=bunker?Mathf.Min(6-Mathf.Abs(p.x),6.3f-Mathf.Abs(p.z+78)):
                room==3?Mathf.Min(8.4f-Mathf.Abs(p.x),6.25f-Mathf.Abs(p.z-20.25f)):
                room==6?Mathf.Min(4-Mathf.Abs(p.x+17.5f),4-Mathf.Abs(p.z+17.8f)):
                Mathf.Min(5.3f-Mathf.Abs(Mathf.Abs(p.x)-18.1f),7.1f-Mathf.Abs(p.z+1.95f));
            if(n.y>.58f&&y<.5f)floor*=Mathf.Lerp(.47f,1,Mathf.Clamp01(edge*.65f));
        }
        for(int k=0;k<lamps.Count;k++){
            var l=lamps[k];Vector3 d=l.pos-p;float sq=d.sqrMagnitude;
            if(sq>=l.r2)continue;
            float v=1-sq/l.r2;
            float facing=.112f+.888f*Mathf.Clamp01((Vector3.Dot(n,d)+.14f)/Mathf.Sqrt(.035f+sq));
            v=v*v*facing/(.71f+sq*(bunker?.26f:.344f));
            if(room!=l.building)v*=.18f;
            col+=l.rgb*v;
        }
        // Only farm vertices carry circuit identifiers. Unlit moving objects,
        // forward station and the underground mission keep normal sky values.
        float sky=open?1:.035f;
        if(farmPlot){
            floor*=open?.763f:.701f;
            sky=open?.771f:room==6?-4:room>=1&&room<=3?-room:.035f;
        }
        return new Vector4(col.x*floor,col.y*floor,col.z*floor,sky);
    }
    bool singleBatch;
    Batch Choose(Vector3 p){
        int cell=singleBatch?0:Mathf.FloorToInt((p.x+5)/10f)+128*Mathf.FloorToInt((p.z+5)/10f);
        if(roomPass>0)cell=RoomCell();
        // The vehicle's open rear doors extend into the arrival view long
        // after the six wheels and engine compartment are out of sight.
        else if(detail!=0)cell=detail==1&&p.x< -3.316f?2707:2700+detail;
        else if(!singleBatch&&p.z> -59&&(Mathf.Abs(p.x)>28f||Mathf.Abs(p.z-1.5f)>28.5f)){
            // Distant trunk, bank and horizon meshes share eight coherent sectors.
            // Keeping the fence-side cells small preserves close-range culling.
            int sector=Mathf.FloorToInt(Mathf.Atan2(p.x,p.z)*(4f/Mathf.PI));
            cell=2400+(sector&7);
        }
        if(!map.TryGetValue(cell,out var t))map.Add(cell,t=new Batch());
        return t;
    }
    Color32 Pigment(string hex,float gloss){
        if(!inks.TryGetValue(hex,out var c)){c=Hex(hex);inks.Add(hex,c);}
        c.a=gloss>1?(byte)255:(byte)(gloss*250);
        return c;
    }
    void Point(Batch b,Vector3 pos,Vector3 n,Color32 c,Vector3 tex) {
        b.p.Add(pos);b.n.Add(n);b.c.Add(c);b.uv.Add(tex);b.b.Add(Bake(pos,n));
    }
    void Side(Batch b,Vector3 mid,Vector3 u,Vector3 v,Color32 c,int tex,float scale,int rotate,float step){
        float lx=u.magnitude,ly=v.magnitude;
        if(lx<.00001f||ly<.00001f)return;
        Vector3 n=Vector3.Cross(u,v)/(lx*ly);
        float w=lx*scale,h=ly*scale;
        // Narrow edges are not light-map charts. They can share the endpoint
        // irradiation without subdividing e.g. a window bead every metre.
        if(farmPlot&&lx*ly<=.061f)step=Mathf.Max(step,3.75f);
        int a=Mathf.Max(1,Mathf.CeilToInt(lx/step)),d=Mathf.Max(1,Mathf.CeilToInt(ly/step));
        int start=b.p.Count;
        if(lx*ly>.061f && c.a<253 && (mid.z < -60 || Mathf.Max(Mathf.Abs(mid.x),Mathf.Abs(mid.z))<29f))
            cards.Add(new Face{b=b,start=start,a=a,d=d,mid=mid,u=u,v=v});
        float uvx=(int)((mid.z+mid.y)*.6f)*.222f,uvy=(int)((mid.x+mid.y)*.6f)*.343f;
        for(int j=0;j<=d;j++)for(int i=0;i<=a;i++){
            float x=i/(float)a,y=j/(float)d;
            Vector3 pos=mid+u*(x-.5f)+v*(y-.5f);
            Vector3 uv=rotate==0?new Vector3(uvx+w*x,uvy+h*y,tex):new Vector3(uvy+h*y,uvx-w*x,tex);
            Point(b,pos,n,c,uv);
            if(i<a&&j<d){
                int q=start+j*(a+1)+i;
                b.tri.Add(q);b.tri.Add(q+1);b.tri.Add(q+a+2);
                b.tri.Add(q);b.tri.Add(q+a+2);b.tri.Add(q+a+1);
            }
        }
    }
    public BoxCollider Barrier(Vector3 mid,Vector3 size,Quaternion rot,string name="Solid") {
        var t=Node(name,root,mid);t.localRotation=rot;t.gameObject.layer=8;
        var c=t.gameObject.AddComponent<BoxCollider>();c.size=size;return c;
    }
    public BoxCollider Barrier(Vector3 mid,Vector3 size,float yaw=0,string name="Solid")=>Barrier(mid,size,Quaternion.Euler(0,yaw,0),name);
    public void Box(Vector3 p,Vector3 size,string color,int tex=-1,bool solid=false,float scale=.4f,float rough=.74f,
        float yaw=0,int turn=0,float step=1.32f) => BoxQ(p,size,Quaternion.Euler(0,yaw,0),color,tex,solid,scale,rough,turn,step);
    public void BoxQ(Vector3 p,Vector3 sz,Quaternion rotation,string color,int tex=-1,bool solid=false,
        float scale=.4f,float rough=.74f,int turn=0,float step=1.32f) {
        var b=Choose(p);
        Vector3 x=rotation*rt*sz.x,y=rotation*up*sz.y,z=rotation*fw*sz.z;
        var ink=Pigment(color,rough);
        Side(b,p+z*.5f,x,y,ink,tex,scale,turn,step);Side(b,p-z*.5f,-x,y,ink,tex,scale,turn,step);
        Side(b,p+x*.5f,-z,y,ink,tex,scale,turn,step);Side(b,p-x*.5f,z,y,ink,tex,scale,turn,step);
        Side(b,p+y*.5f,x,-z,ink,tex,scale,turn,step);Side(b,p-y*.5f,x,z,ink,tex,scale,turn,step);
        if(solid)Barrier(p,sz,rotation);
    }

    public void Plane(Vector3 p,Vector3 u,Vector3 v,string c,int tex=-1,float scale=.4f,float rough=.78f,float step=1.4f){
        Side(Choose(p),p,u,v,Pigment(c,rough),tex,scale,0,step);
    }
    public void Rod(Vector3 a,Vector3 b,float width,string col,int tex=-1,bool solid=false,float depth=0){
        var v=b-a;if (v.sqrMagnitude<1e-6f)return;
        BoxQ((a+b)*.5f,new Vector3(width,depth==0?width:depth,v.magnitude),Quaternion.LookRotation(v,Mathf.Abs(v.normalized.y)>.99f?Vector3.forward:Vector3.up),col,tex,solid,.46f,.75f,0,4);
    }
    public void Wire(Vector3 p0,Vector3 p1,float drop,float thick,string color,int count=9){
        if(p0.z> -59&&p1.z> -59&&thick<.031f){
            // A swept, three-sided cable avoids double end caps at every sag
            // sample. Keep the station's existing fixture profiles unchanged.
            if(farmPlot&&drop<.18f)count=Mathf.Min(count,drop<.073f?3:5);
            var curve=new Vector3[count+1];
            for(int i=0;i<=count;i++){
                float f=i/(float)count;
                curve[i]=Vector3.Lerp(p0,p1,f)-up*(4*f*(1-f)*drop);
            }
            Hose(curve,thick*.657f,color,3,-1,.839f);
            return;
        }
        var p=p0;
        for(int i=1;i<=count;i++){
            float k=(float)i/count;
            Vector3 q=Vector3.Lerp(p0,p1,k)-up*(4*k*(1-k)*drop);
            Rod(p,q,thick,color);p=q;
        }
    }
    public void Tube(Vector3 a,Vector3 b,float r,float r2,string color,int tex=-1,int sides=12,bool solid=false,float rough=.58f,float stretch=.4f,
                     bool capped=true,bool rollUV=false){
        Vector3 axis=b-a;float len=axis.magnitude;
        if(len<.00001f)return;
        if(farmPlot&&Quest2&&!singleBatch){
            float rmax=Mathf.Max(r,r2);
            if(rmax<.071f)sides=Mathf.Min(sides,rmax<.012f?4:rmax<.026f?5:rmax<.043f?6:7);
        }
        var batch=Choose((a+b)*.5f);
        Vector3 dir=axis/len;
        Vector3 x=Vector3.Cross(dir,Mathf.Abs(dir.y)>.96f?fw:up).normalized;
        Vector3 y=Vector3.Cross(dir,x);
        var ink=Pigment(color,rough);int start=batch.p.Count;
        int count=len>3f&&r>.18f?Mathf.CeilToInt(len/1.55f):1;
        for(int j=0;j<=count;j++)for(int i=0;i<=sides;i++){
            float t=j/(float)count;
            float ang=2*Mathf.PI*i/sides;
            Vector3 rad=x*Mathf.Cos(ang)+y*Mathf.Sin(ang);
            Vector3 v=a+axis*t+rad*Mathf.Lerp(r,r2,t);
            var uv=rollUV?new Vector3(t*len*stretch,ang*r*stretch,tex):new Vector3(ang*r*stretch,t*len*stretch,tex);
            Point(batch,v,(rad+dir*((r-r2)/len)).normalized,ink,uv);
            if(i<sides&&j<count){
                int q=start+i+j*(sides+1);
                batch.tri.Add(q);batch.tri.Add(q+1);batch.tri.Add(q+sides+2);batch.tri.Add(q);batch.tri.Add(q+sides+2);batch.tri.Add(q+sides+1);
            }
        }
        if(capped)for(int k=0;k<2;k++){
            var norm=k==0?-dir:dir;float radius=k==0?r:r2;if(radius<.002f)continue;
            int first=batch.p.Count;
            for(int i=0;i<sides;i++){
                float ang=(k==0?-1:1)*2*Mathf.PI*i/sides;
                Vector3 ra=x*Mathf.Cos(ang)+y*Mathf.Sin(ang);
                Point(batch,(k==0?a:b)+ra*radius,norm,ink,new Vector3(Mathf.Cos(ang)*radius,Mathf.Sin(ang)*radius,tex));
                if(i>=2){batch.tri.Add(first);batch.tri.Add(first+i-1);batch.tri.Add(first+i);}
            }
        }
        if(solid)Barrier((a+b)*.5f,new Vector3(r*1.76f,r*1.76f,len),Quaternion.LookRotation(dir));
    }
    public void Blade(Vector3 a,Vector3 b,Vector3 c,string ink,bool reverse=true,Vector3 normal=default){
        var m=Choose(a);var n=normal==default?Vector3.Cross(b-a,c-a).normalized:normal;
        var col=Pigment(ink,.9f);int start=m.p.Count;
        Point(m,a,n,col,new Vector3(0,0,-1));Point(m,b,n,col,new Vector3(1,0,-1));Point(m,c,n,col,new Vector3(.5f,1,-1));
        m.tri.Add(start);m.tri.Add(start+1);m.tri.Add(start+2);
        if(reverse){m.tri.Add(start+2);m.tri.Add(start+1);m.tri.Add(start);}
    }
    public void UpdateHalos(Vector3 eye){
        if(!root.gameObject.activeInHierarchy)return;
        CheckInteriors(eye);
        Ventilate(eye);
        for(int i=0;i<halos.Count;i++){
            var t=halos[i];var delta=t.position-eye;
            if(delta.sqrMagnitude>1444)continue;
            if(delta.sqrMagnitude>.01f)t.rotation=Quaternion.LookRotation(delta);
        }
    }
}
}

