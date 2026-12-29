using System;
using UnityEngine;
using static HollowAcre.Art;

namespace HollowAcre {
// Pumping Station 6. All measurements are metric and shared with the simulation.
// The objects under this root never participate in the farm's collision grid.
public sealed partial class LowWater {
    static readonly Vector3 X=Vector3.right,Y=Vector3.up,Z=Vector3.forward;
    static Vector3 P(float x,float y,float z)=>new Vector3(x,y,z);
    public static readonly Vector3[] Pumps={P(-14f,1.11f,-2f),P(14f,1.11f,4f)};
    public static readonly Vector3[] Workers={P(-14f,0,17f),P(14f,0,18f)};
    public static readonly Vector3[] Ammo={P(-3f,.98f,-17f),P(-19f,.98f,-7f),P(19f,.98f,1f),P(0,.98f,21f)};
    public static readonly Vector3 Exit=Plan.Truck;
    public readonly Yard yard;
    public Transform root=>yard.root;
    public static string Zone(Vector3 p){
        if(p.z< -16f)return "LIFT BAY";
        if(p.z< -10f)return "SOUTH HEADER";
        if(p.z>12f){
            if(p.x< -8f)return "CHANGE ROOM";
            if(p.x> 8f)return "CLARIFIER";
            return "NORTH RETURN";
        }
        if(p.x< -9f)return "INTAKE";
        if(p.x> 9f)return "RELAY ROOM";
        return "PUMP HALL";
    }

    readonly float[] pumpProgress=new float[2];
    public void Progress(int id,float fraction){
        if((uint)id<2)pumpProgress[id]=Mathf.Clamp01(fraction);
    }
    public void Wake(Vector3 pos,float force=1){WakeAt(pos,force);}
    partial void WakeAt(Vector3 pos,float force);
    partial void Lamps();
    partial void Structure();
    partial void Plant();
    partial void Terminals();
    partial void History();
    partial void FinishSurface();
    partial void Tide(Vector3 eye,float clock,float dt,int pumpMask,bool blackout,bool restart);
    partial void LiveParts(Vector3 eye,float clock,float dt,int pumpMask,bool blackout,bool restart);
    public LowWater(){
        yard=new Yard("03 / Low Water");
        yard.rng=new System.Random(9816);
        Lamps();
        var floor=yard.Barrier(P(0,-.085f,1),P(48,.17f,51),0,"Concrete floor");
        floor.gameObject.layer=10;
        floor.contactOffset=.0012f;
        Structure();
        Plant();
        Terminals();
        History();
        yard.GaugePrintsFinish();
        yard.Dump();
        FinishSurface();
        #if ACRE_QA
        BakeProbePass();
        #endif
        InstallGauges();
        AssembleLift();
        FitScrap();
        Catalog();
    }
    float previousClock=float.PositiveInfinity;
    int previousMask=0;
    public void Reset(){
        previousClock=float.PositiveInfinity;previousMask=0;
        pumpProgress[0]=pumpProgress[1]=0;
        LiftClosure(0);
    }
    public void Tick(Vector3 eye,float clock,float dt,int pumpMask,bool blackout){
        if(!root.gameObject.activeInHierarchy)return;
        bool restart=previousClock>clock+.022f || ((previousMask&pumpMask)!=previousMask);
        previousClock=clock;previousMask=pumpMask;
        Prime(dt,pumpMask,restart);
        Tide(eye,clock,dt,pumpMask,blackout,restart);
        LiveParts(eye,clock,dt,pumpMask,blackout,restart);
        yard.UpdateHalos(eye);
        ReflectVanes();
        Visibility(eye,restart);
    }
}
}
