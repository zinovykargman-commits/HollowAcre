using System;
using System.Collections.Generic;
using UnityEngine;

namespace HollowAcre {
public sealed partial class Yard {
    // The host stores one bit per object. All replicas ease the physical parts
    // toward those same end stops. A late join starts at the right stop silently.
    sealed class Equipment {
        public Transform pivot;
        public string cue,label;
        public Vector3 anchor,localHandle,travel,otherHandle;
        public Quaternion turn;
        public float seconds,value;
        public Bounds hull;
        public bool solid;
    }
    List<Equipment> equipment;
    public Action<string,Vector3,float> FixtureCue;
    int priorMask,priorSeed;
    float priorClock=-1;
    public int FixtureCount=>equipment==null?0:equipment.Count;
    public Vector3 FixturePoint(int id){
        if((uint)id>=(uint)FixtureCount)return Vector3.zero;
        var f=equipment[id];
        return f.pivot.TransformPoint(f.localHandle);
    }
    public Vector3 FixturePoint(int id,Vector3 from){
        if((uint)id>=(uint)FixtureCount)return Vector3.zero;
        var f=equipment[id];
        Vector3 p=f.pivot.TransformPoint(f.localHandle);
        if(f.otherHandle==default)return p;
        var q=f.pivot.TransformPoint(f.otherHandle);
        return (q-from).sqrMagnitude<(p-from).sqrMagnitude?q:p;
    }
    public string FixtureHint(int id){
        if((uint)id>=(uint)FixtureCount)return "";
        bool open=(priorMask&(1<<id))!=0;
        if(id<4)return open?"Restore power":"Cut power";
        var f=equipment[id];
        if(f.cue=="slideDoor")return open?"Close door":"Slide door";
        if(f.cue=="wireGate")return open?"Close gate":"Open gate";
        if(f.cue=="casters")return "Roll cart";
        return open?"Close drawer":f.label;
    }
    public int FindFixture(Vector3 point,float radius){
        int chosen=-1;
        float best=radius*radius;
        for(int id=0;id<FixtureCount;id++){
            var p=FixturePoint(id,point);
            float d=(point-p).sqrMagnitude;
            if(d>best)continue;
            // Stop the reach check just short of the handle. No interaction
            // through a wall, including across a closed maintenance door.
            float check=Mathf.Sqrt(d)-.116f;
            if(check>.07f&&Physics.Raycast(point,p-point,check,Art.Walls,QueryTriggerInteraction.Ignore))continue;
            best=d;chosen=id;
        }
        return chosen;
    }
    // The authority tests the moving hardware only on an input edge. Each
    // stop is no more than a hand's breadth from the next. Actor height is
    // tracked, so a crouch below an opening drawer is allowed.
    public bool CanMoveFixture(int index,bool open,Net.PlayerPose[] squad,int present){
        if(Underground||(uint)index>=(uint)FixtureCount)return false;
        var f=equipment[index];
        if(!f.solid||present==0)return true;
        if(squad==null)return false;
        Vector3 ext=f.hull.extents,c=f.hull.center;
        float start=f.value*f.value*(3-2*f.value);
        float end=open?1:0;
        var inv=Quaternion.Inverse(f.turn);
        int steps=Mathf.Max(1,Mathf.CeilToInt(20*Mathf.Abs(end-start)));
        for(int j=0;j<4&&j<squad.Length;j++){
            if((present&(1<<j))==0)continue;
            var player=squad[j];
            var d=player.root-f.anchor;
            if(d.sqrMagnitude>25||d.y+.059f>c.y+ext.y||player.head.y-f.anchor.y+.094f<c.y-ext.y)continue;
            for(int i=1;i<=steps;i++){
                float t=Mathf.Lerp(start,end,i/(float)steps);
                Vector3 q=Quaternion.SlerpUnclamped(Quaternion.identity,inv,t)*(d-t*f.travel)-c;
                float x=Mathf.Max(0,Mathf.Abs(q.x)-ext.x),z=Mathf.Max(0,Mathf.Abs(q.z)-ext.z);
                if(x*x+z*z<.211f*.211f)return false;
            }
        }
        return true;
    }
    public static float WalkHeight(float x,float z){
        if(Underground)return 0;
        if(x<23.6f||x>27.88f||z< -24f||z>26f)return 0;
        float blend=Mathf.Min(Mathf.Min(x-23.6f,27.88f-x),Mathf.Min(z+24f,26f-z));
        float slope=Mathf.SmoothStep(0,1,Mathf.Clamp01(blend*1.14f));
        return Mathf.Clamp(Grade(x,z)+.028f,-.098f,0)*slope;
    }

    internal Transform MovingPiece(string label,Vector3 anchor,Action<Yard> build){
        var assembly=new Yard(label){farmPlot=farmPlot,sublevel=sublevel,singleBatch=true};
        assembly.lamps.AddRange(lamps);
        build(assembly);
        var pivot=assembly.root;
        pivot.SetParent(root,false);
        foreach(var shape in pivot.GetComponentsInChildren<BoxCollider>())shape.transform.localPosition-=anchor;
        pivot.localPosition=anchor;
        foreach(var batch in assembly.map.Values){
            for(int k=0;k<batch.p.Count;k++)batch.p[k]-=anchor;
            batch.Bake(pivot,label,Art.world);
            triangles+=batch.tri.Count/3;batches++;
        }
        return pivot;
    }
    // Renderer-only visibility. A single conservative envelope for the entire
    // motion is tested, even when a player turns or teleports in mid-swing.
    void MovingBounds(Transform part,Vector3 travel,float degrees){
        int room=Plan.Building(part.position);
        if(!farmPlot||room<1||room>6)return;
        foreach(var mesh in part.GetComponentsInChildren<MeshRenderer>()){
            var box=mesh.bounds;
            if(degrees>0){
                var offset=box.center-part.position;
                float radius=(new Vector3(Mathf.Abs(offset.x),Mathf.Abs(offset.y),Mathf.Abs(offset.z))+box.extents).magnitude;
                if(degrees>=57)box=new Bounds(part.position,Vector3.one*(2*radius));
                else box.Expand(2*degrees*Mathf.Deg2Rad*radius);
            }
            var end=box;end.center+=travel;box.Encapsulate(end);
            RegisterStatic(room,mesh,box);
        }
    }
    internal void Mechanism(string label,string cue,Vector3 anchor,Vector3 handle,Vector3 travel,
                            Quaternion turn,float duration,Action<Yard> build,Vector3 otherHandle=default){
        if(equipment==null)equipment=new List<Equipment>(12);
        var part=MovingPiece(label,anchor,build);
        MovingBounds(part,travel,Quaternion.Angle(Quaternion.identity,turn));
        if(cue=="casters"){
            var stain=Art.SoftShadow(part,1.199f,.889f);
            stain.localPosition=Vector3.up*.006f;
        }
        var entry=new Equipment{pivot=part,label=label,cue=cue,seconds=duration,
            anchor=anchor,travel=travel,turn=turn,localHandle=handle-anchor,otherHandle=otherHandle==default?default:otherHandle-anchor};
        foreach(var box in part.GetComponentsInChildren<BoxCollider>()){
            // These collider shells are axis-aligned in mechanism coordinates.
            var b=new Bounds(box.transform.localPosition+box.center,box.size);
            if(entry.solid)entry.hull.Encapsulate(b);else entry.hull=b;
            entry.solid=true;
        }
        equipment.Add(entry);
    }
    partial void StepEnvironment(Vector3 eye,int bits,float dt,int seed,float elapsed,bool reset);
    public void StepFixtures(Vector3 eye,int bits,float dt,int seed,float elapsed){
        bool reset=priorClock<0||seed!=priorSeed||elapsed+.435f<priorClock;
        int edges=reset?0:bits^priorMask;
        for(int i=0;i<FixtureCount;i++){
            var f=equipment[i];
            float to=(bits&(1<<i))==0?0:1;
            if((edges&(1<<i))!=0)FixtureCue?.Invoke(f.cue,FixturePoint(i),f.cue=="slideDoor"?.46f:.58f);
            if(!reset&&f.value==to)continue;
            float t=reset?to:Mathf.MoveTowards(f.value,to,dt/f.seconds);
            f.value=t;
            float ease=t*t*(3-2*t);
            f.pivot.SetPositionAndRotation(f.anchor+f.travel*ease,Quaternion.SlerpUnclamped(Quaternion.identity,f.turn,ease));
        }
        StepEnvironment(eye,bits,dt,seed,elapsed,reset);
        priorMask=bits;priorSeed=seed;priorClock=elapsed;
    }
}
}
