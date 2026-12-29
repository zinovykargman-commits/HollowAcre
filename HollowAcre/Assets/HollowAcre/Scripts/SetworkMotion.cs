using System.Collections.Generic;
using UnityEngine;
using static HollowAcre.Art;

namespace HollowAcre {
public sealed partial class Yard {
    struct Spindle { public Transform pivot;public Vector3 axis;public float rate,range,turn,speed;public int circuit; }
    readonly List<Spindle> spindles=new List<Spindle>(2);
    public void Rotor(Vector3 hub,Vector3 axis,float speed,float range,System.Action<Yard> build) {
        var moving=new Yard("Vent rotor"){singleBatch=true,farmPlot=farmPlot,sublevel=sublevel};
        moving.lamps.AddRange(lamps);
        build(moving);
        var pivot=moving.root;pivot.SetParent(root,false);pivot.localPosition=hub;
        foreach(var piece in moving.map.Values){
            for(int i=0;i<piece.p.Count;i++)piece.p[i]-=hub;
            piece.Bake(pivot,"Vanes",world);
            triangles+=piece.tri.Count/3;batches++;
        }
        int circuit=farmPlot?CircuitFor(hub):0;
        spindles.Add(new Spindle{pivot=pivot,axis=axis.normalized,rate=speed,range=range*range,circuit=circuit,speed=1});
    }
    void Ventilate(Vector3 eye) {
        float t=Time.time;
        for(int k=0;k<spindles.Count;k++){
            var v=spindles[k];
            if((v.pivot.position-eye).sqrMagnitude>v.range)continue;
            float turn=t*v.rate+Mathf.Sin(t*.53f+v.rate)*13f;
            if(v.circuit>0){
                float current=(DeadCircuits&v.circuit)!=0?0:1;
                v.speed=Mathf.MoveTowards(v.speed,current,Time.deltaTime*(current==0?.43f:.84f));
                v.turn=(v.turn+Time.deltaTime*v.rate*v.speed)%360;
                spindles[k]=v;turn=v.turn;
            }
            v.pivot.localRotation=Quaternion.AngleAxis(turn,v.axis);
        }
    }
}
public static partial class Site {
    // A bolted wall fan with cambered blades, a real recess, concentric wire
    // guards and a motor boss. Its rotor is one rigid draw beneath the cage.
    static void Exhaust(Yard y,Vector3 hub,Vector3 u,Vector3 v,float r,float speed){
        var f=Vector3.Cross(v,u).normalized;
        var q=Quaternion.LookRotation(-f,v);
        Vector3 D(float s)=>u*Mathf.Cos(s)+v*Mathf.Sin(s);
        Vector3 Local(float x,float h,float d)=>hub+(u*x+v*h+f*d)*r;
        y.BoxQ(hub-f*(r*.181f),P(r*2.27f,r*2.27f,r*.258f),q,"646a5d",3);
        y.Tube(hub-f*r*.067f,hub-f*r*.048f,r,r,"1b201e",-1,22);
        y.Hoop(hub-f*r*.016f,u*r,v*r,r*.041f,"8b8672",23,5);
        y.Rotor(hub,f,speed,28,(part)=>{
            for(int j=0;j<5;j++){
                float a=j*1.256637f;
                var stem=hub+f*r*.043f;
                Vector3 a0=stem+r*.11f*D(a),a1=stem+r*.144f*D(a+.87f);
                Vector3 b0=stem+r*.63f*D(a+.09f)-f*r*.047f,b1=stem+r*.671f*D(a+.688f)+f*r*.011f;
                Vector3 c0=stem+r*.865f*D(a+.291f)-f*r*.027f,c1=stem+r*.87f*D(a+.664f);
                part.Facet(a0,a1,b1,b0,"9a9889",0,.8f,.62f,true,f);
                part.Facet(b0,b1,c1,c0,"85897b",0,.8f,.55f,true,(f+u*.17f).normalized);
            }
        });
        for(int k=0;k<4;k++){
            float a=.786f+k*Mathf.PI*.5f;
            y.Rod(hub+f*r*.139f,hub+f*r*.103f+D(a)*r*1.45f,r*.042f,"49493f");
            var n=hub+f*r*.092f+D(a)*r*1.417f;
            y.Tube(n-f*r*.054f,n+f*r*.056f,r*.063f,r*.052f,"a59f8a",-1,6);
        }
        for(int j=1;j<4;j++){
            float width=r*(.215f+j*.236f);
            y.Hoop(hub+f*r*.144f,u*width,v*width,r*.014f,"56584c",18,4);
        }
        y.Tube(hub+f*r*.042f,hub+f*r*.19f,r*.211f,r*.198f,"5b6157",0,14);
        y.Tube(hub+f*r*.187f,hub+f*r*.216f,r*.128f,r*.108f,"92866a",3,10);
        var box=Local(.836f,-.873f,.044f);
        y.BoxQ(box,P(r*.264f,r*.418f,r*.119f),q,"656c5c",0);
    }
}
}
