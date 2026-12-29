using System.Collections.Generic;
using UnityEngine;

namespace HollowAcre {
public sealed partial class Yard {
    // Only our static batches are eligible. Collision, live interactions,
    // enemies and other players stay untouched. A batch intersecting a building
    // shell can never be rejected by that shell from inside.
    // Door coordinates are (distance inward from facade, distance along wall).
    // Each building has one actual opening. Its safety-glass windows are opaque.
    const int RoomKey=3000;
    int roomPass,fixture;
    bool hasInteriors;
    public void Interior(int room,int group=0){roomPass=room;fixture=group;hasInteriors|=room>0;}
    struct Aperture {
        public readonly float half,depth,side;
        public readonly int normal;
        public Aperture(int sign){
            normal=sign;
            // Extra half-metre both ways for the other eye, head prediction,
            // the thickness of each jamb and a step across the doorway.
            half=sign==0?2.636f:1.936f;
            depth=sign==0?12.5f:10.61f;
            side=sign==0?8.4f:7.03f;
        }
        public float Inward(Vector3 p)=>normal==0?p.z-14:p.x*normal-12.8f;
        public float Along(Vector3 p)=>normal==0?p.x:p.z+1.91f;
    }
    static readonly Aperture[] doors={
        default,new Aperture(-1),new Aperture(1),new Aperture(0)
    };
    sealed class Cell {
        public MeshRenderer surface;
        public int room;
        public float near,far,low,high;
        public Vector3 center,extent;
        public bool hidden;
    }
    readonly List<Cell> interiors=new List<Cell>();
    readonly List<Cell> outside=new List<Cell>();
    int lastRoom;
    // Group by the real fixtures. A long water main, for example, must not
    // extend the bounds of a detailed pressure vessel to the opposite wall.
    int RoomCell()=>RoomKey+roomPass*16+fixture;
    void RegisterStatic(int room,MeshRenderer mesh){
        if(mesh==null||!hasInteriors)return;
        var box=mesh.bounds;
        var center=box.center;
        var e=box.extents;
        var cell=new Cell{surface=mesh,room=room,center=center,extent=e};
        if(room<1||room>3){outside.Add(cell);return;}
        var d=doors[room];
        float q=d.Inward(center),l=d.Along(center);
        float z=(room==3?e.z:e.x)+.049f;
        float x=(room==3?e.x:e.z)+.049f;
        // When dressing straddles the outer wall it must remain outdoor geometry.
        if(q-z<.019f||q+z>d.depth+.089f||Mathf.Abs(l)+x>d.side+.089f)return;
        cell.near=q-z;cell.far=q+z;cell.low=l-x;cell.high=l+x;
        interiors.Add(cell);
    }
    static bool Misses(float half,float distance,float lateral,float near,float far,float low,float high){
        // A ray to a corner (z,x) meets the opening at
        // (lateral*z + distance*x)/(z+distance). The denominator is always
        // positive. Extremize both inequalities over the box and a 34 cm deep
        // range of possible head poses. All rays must miss the SAME side.
        float plus=lateral-half,minus=lateral+half;
        float a=low-half,b=high+half;
        return plus*(plus>0?near:far)+(distance+(a>0?-.17f:.17f))*a>.06f
            || minus*(minus>0?far:near)+(distance+(b>0?.17f:-.17f))*b<-.06f;
    }
    static bool Occluded(Cell item,Vector3 eye){
        var d=doors[item.room];
        float q=d.Inward(eye),l=d.Along(eye);
        if(q>=-.584f){
            // Inside, crossing either jamb or standing with a shoulder against
            // a wall. Never trim this room, even if the tracked view turns late.
            return q>.584f&&(q>d.depth+.619f||Mathf.Abs(l)>d.side+.619f);
        }
        return Misses(d.half,-q,l,item.near,item.far,item.low,item.high);
    }
    static int Occupied(Vector3 eye){
        for(int i=1;i<=3;i++){
            var d=doors[i];
            float q=d.Inward(eye);
            if(q>.717f&&q<d.depth-.608f&&Mathf.Abs(d.Along(eye))<d.side-.608f)return i;
        }
        return 0;
    }
    static bool HiddenOutside(Cell item,Vector3 eye,int room){
        var d=doors[room];
        float q=d.Inward(item.center),l=d.Along(item.center);
        float z=(room==3?item.extent.z:item.extent.x)+.223f;
        float x=(room==3?item.extent.x:item.extent.z)+.223f;
        if(q-z<d.depth&&q+z>0&&Mathf.Abs(l)-x<d.side)return false;
        if(q-z>=0)return true;
        return Misses(d.half,d.Inward(eye),d.Along(eye),Mathf.Max(0,-q-z),-q+z,l-x,l+x);
    }
    static void Hide(Cell item,bool hide){
        if(item.hidden==hide)return;
        item.surface.enabled=!hide;
        item.hidden=hide;
    }
    void CheckInteriors(Vector3 eye){
        int count=interiors.Count;
        if(count==0)return;
        bool onFloor=eye.y>.088f&&eye.y<2.795f;
        int room=onFloor?Occupied(eye):0;
        for(int i=0;i<count;i++){
            var cell=interiors[i];
            Hide(cell,onFloor&&(Occluded(cell,eye)||(room>0&&cell.room!=room&&HiddenOutside(cell,eye,room))));
        }
        if(room==0&&lastRoom==0)return;
        lastRoom=room;
        for(int k=0;k<outside.Count;k++)Hide(outside[k],room>0&&HiddenOutside(outside[k],eye,room));
    }
}
}
