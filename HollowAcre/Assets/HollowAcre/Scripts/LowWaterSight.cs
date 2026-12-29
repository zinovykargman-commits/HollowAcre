using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace HollowAcre {
public sealed partial class LowWater {
    // The same gate list determines the projected sight interval from either
    // side. Sectors are intentionally two-dimensional: a head over the lintel
    // sees the whole world, and an entire visible room is retained at all heights.
    const int Lift=1,Header=2,Hall=4,Sump=8,Relay=16,Changing=32,Return=64,Clarifier=128,All=255;
    static readonly int[] chamberIds={Lift,Header,Header,Header,Hall,Sump,Relay,Changing,Return,Clarifier};
    readonly struct Gate {
        public readonly int rooms;
        public readonly Vector3 a,b,mid;
        public Gate(int doors,float x,float z,float w,bool side=false){
            rooms=doors;mid=P(x,0,z);
            var half=(side?Z:X)*(w*.5f+.064f);
            a=mid-half;b=mid+half;
        }
    }
    static readonly Gate[] gates={
        new Gate(Lift|Header,0,-16,5.06f),
        new Gate(Header|Hall,0,-10,4.84f),
        new Gate(Header|Sump,-14,-10,3.64f),new Gate(Header|Relay,14,-10,3.64f),
        new Gate(Hall|Sump,-9,-6,3.52f,true),new Gate(Hall|Sump,-9,7,3.62f,true),
        new Gate(Hall|Relay,9,-6,3.52f,true),new Gate(Hall|Relay,9,7,3.62f,true),
        new Gate(Sump|Changing,-14,12,3.76f),new Gate(Hall|Return,0,12,4.22f),
        new Gate(Relay|Clarifier,14,12,3.76f),
        new Gate(Changing|Return,-8,19.6f,3.9f,true),new Gate(Clarifier|Return,8,19.6f,3.9f,true)
    };
    struct Interval {
        public float aim,left,right;
    }
    sealed class Candidate {
        public MeshRenderer draw;
        public int rooms;
        public Vector3 a,b;
        public bool hidden;
    }
    readonly struct Occluder {
        readonly bool vertical;
        readonly float cut,low,high,height;
        public Occluder(Vector3 p,Vector3 u,float a,float b,float h){
            vertical=u==Z;
            cut=vertical?p.x:p.z;
            low=a+.12f;high=b-.12f;height=h-.088f;
        }
        public bool Hides(Vector3 eye,Vector3 a,Vector3 b){
            float d=(vertical?eye.x:eye.z)-cut;
            if(Abs(d)<.552f)return false;
            float a0=vertical?a.x:a.z,b0=vertical?b.x:b.z;
            float close=d>0?cut-b0:a0-cut;
            if(close<.036f)return false;
            float far=d>0?cut-a0:b0-cut;
            float z=Abs(d),t0=(z-.252f)/(z-.252f+far),t1=(z+.252f)/(z+.252f+close);
            if(eye.y+.32f+Max(0,b.y-eye.y)*t1>height)return false;
            float e=vertical?eye.z:eye.x;
            float lane=(vertical?a.z:a.x)-e;
            float limit=(vertical?b.z:b.x)-e;
            return e+lane*(lane<0?t1:t0)-.32f>low&&e+limit*(limit<0?t0:t1)+.32f<high;
        }
    }
    readonly struct Cone {
        readonly int lane;
        readonly float lx,lz,rx,rz;
        public Cone(int room,float center,float half){
            lane=room;
            float a=(center-half)*Deg2Rad,b=(center+half)*Deg2Rad;
            lx=Cos(a);lz=-Sin(a);rx=-Cos(b);rz=Sin(b);
        }
        public bool Touches(int mask,Vector3 eye,Vector3 a,Vector3 b){
            if((lane&mask)==0)return false;
            float left=lx*((lx<0?a.x:b.x)-eye.x)+lz*((lz<0?a.z:b.z)-eye.z);
            float right=rx*((rx<0?a.x:b.x)-eye.x)+rz*((rz<0?a.z:b.z)-eye.z);
            return left>-.275f&&right>-.275f;
        }
    }
    readonly List<Cone> beams=new List<Cone>(32);
    int unrestricted;
    readonly Interval[] views=new Interval[gates.Length];
    readonly List<Occluder> walls=new List<Occluder>(22);
    readonly List<Candidate> candidates=new List<Candidate>(81);
    Vector3 lastView;
    bool hasView;
    int retained;
    #if ACRE_QA
    [System.NonSerialized] public bool IgnoreOcclusion;
    #endif
    void TrackWall(Vector3 p,Vector3 u,float a,float b,float h){
        if(b-a<1.7f)return;
        walls.Add(new Occluder(p,u,a,b,h));
    }
    static int Overlap(Vector3 a,Vector3 b,float margin){
        int live=0;
        for(int k=0;k<drains.Length;k++){
            var area=drains[k];
            if(b.x<=area.a.x-margin||b.z<=area.a.z-margin||a.x>=area.b.x+margin||a.z>=area.b.z+margin)continue;
            live|=chamberIds[k];
        }
        return live;
    }
    void Catalog(){
        foreach(var item in root.GetComponentsInChildren<MeshRenderer>(true)){
            var bounds=item.bounds;
            Vector3 min=bounds.min,max=bounds.max;
            // Rotors, pivoted pointers and billboards can leave the initial AABB.
            // Keep an enclosing sphere for any surfaces under a live parent.
            if(item.transform.parent!=root&&item.transform.parent!=water||item.sharedMaterial.shader.name=="Acre/Glow"){
                var ball=Vector3.one*bounds.extents.magnitude;
                min=bounds.center-ball;max=bounds.center+ball;
            }
            // 360 mm dividers have solid faces 180 mm either side of their
            // centreline. The buried end of a pipe belongs to its visible side.
            int mask=Overlap(min,max,-.139f);
            if(mask==0||mask==All)continue;
            candidates.Add(new Candidate{draw=item,rooms=mask,a=min-Vector3.one*.068f,b=max+Vector3.one*.068f});
        }
    }
    void Flood(int where,int visited,float sector,float width){
        retained|=where;visited|=where;
        if(width>=89.9f)unrestricted|=where;
        else beams.Add(new Cone(where,sector,width));
        for(int k=0;k<gates.Length;k++){
            int pair=gates[k].rooms;
            if((pair&where)==0)continue;
            int next=pair^where;
            if((next&visited)!=0)continue;
            var v=views[k];
            if(v.left+v.right>=179.8f){Flood(next,visited,sector,width);continue;}
            float center=DeltaAngle(sector,v.aim);
            if(width>179.99f){
                Flood(next,visited,v.aim+(v.right-v.left)*.5f,(v.right+v.left)*.5f);
                continue;
            }
            for(int shift=-1;shift<=1;shift++){
                float along=center+shift*360f;
                float low=Max(-width,along-v.left),high=Min(width,along+v.right);
                if(low<=high)Flood(next,visited,sector+(low+high)*.5f,(high-low)*.5f);
            }
        }
    }
    int Chambers(Vector3 eye){
        int start=Overlap(eye,eye,.527f);
        beams.Clear();
        unrestricted=All;
        if(start==0||eye.y<.09f||eye.y>2.82f)return All;
        retained=0;unrestricted=0;
        for(int j=0;j<gates.Length;j++){
            var g=gates[j];
            var a=g.a-eye;var b=g.b-eye;var mid=g.mid-eye;
            float aim=Atan2(mid.x,mid.z)*Rad2Deg;
            float va=DeltaAngle(aim,Atan2(a.x,a.z)*Rad2Deg),vb=DeltaAngle(aim,Atan2(b.x,b.z)*Rad2Deg);
            float range=Min(Sqrt(a.x*a.x+a.z*a.z),Sqrt(b.x*b.x+b.z*b.z));
            // The stored head centre lags by at most 110 mm. The positional
            // guard also covers a stereo eye offset and late pose updates.
            var margin=Asin(Clamp01(.257f/Max(.001f,range)))*Rad2Deg+.172f;
            views[j]=new Interval{aim=aim,left=Max(-va,-vb)+margin,right=Max(va,vb)+margin};
        }
        for(int room=1;room<=Clarifier;room*=2)if((start&room)!=0)Flood(room,0,0,180);
        return retained;
    }
    void Visibility(Vector3 eye,bool force){
        if(!force&&hasView&&(lastView-eye).sqrMagnitude<.0121f)return;
        lastView=eye;hasView=true;
        bool trim=eye.y>.089f&&eye.y<2.82f;
        #if ACRE_QA
        if(IgnoreOcclusion)trim=false;
        #endif
        int mask=trim?Chambers(eye):All;
        for(int k=0;k<candidates.Count;k++){
            var cell=candidates[k];
            bool hidden=(cell.rooms&mask)==0;
            if(!hidden&&trim&&(cell.rooms&unrestricted)==0){
                hidden=true;
                for(int j=0;j<beams.Count;j++){
                    if(!beams[j].Touches(cell.rooms,eye,cell.a,cell.b))continue;
                    hidden=false;break;
                }
            }
            if(!hidden&&trim){
                for(int j=0;j<walls.Count;j++){
                    if(!walls[j].Hides(eye,cell.a,cell.b))continue;
                    hidden=true;break;
                }
            }
            if(cell.hidden==hidden)continue;
            cell.hidden=hidden;cell.draw.forceRenderingOff=hidden;
        }
    }
}
}
