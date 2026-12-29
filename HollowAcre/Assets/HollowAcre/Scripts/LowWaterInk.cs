using UnityEngine;
using static UnityEngine.Mathf;

namespace HollowAcre {
// A single page of hand-set die plates, meter scales and personal effects.
// The originals and their wear masks are rebuilt by Authoring/GaugePlate.cs.
internal enum Gauge {Seal,Intake,Relay,Start,Run,Pressure,Amps,One,Two,Hold,Air,
    Motor,Roster,Automatic,Tare,Change,Clarifier,Lift,Medical,Works,Voss,Hale,Return,Shut,Volts,Wet}
public sealed partial class Yard {
    // Isolated plant batches keep the mesh bounds inside their surveyed rooms.
    // The station's culling is independent of the farm's three interior cells.
    internal void Subgroup(int id){if(sublevel){roomPass=id>0?1+(id-1)%7:0;fixture=id>0?(id-1)/7:0;}}
    static readonly RectInt[] towns={
        new RectInt(8,8,988,225),new RectInt(1008,8,508,130),new RectInt(1528,8,508,130),
        new RectInt(1008,148,508,84),new RectInt(1528,148,508,84),new RectInt(8,244,232,232),new RectInt(250,244,232,232),
        new RectInt(490,244,130,138),new RectInt(632,244,130,138),new RectInt(490,393,118,178),new RectInt(620,393,118,178),
        new RectInt(782,244,208,133),new RectInt(1008,244,420,514),new RectInt(1438,244,300,204),new RectInt(1748,244,288,204),
        new RectInt(8,486,466,121),new RectInt(8,620,466,121),new RectInt(8,751,466,121),new RectInt(8,883,466,128),
        new RectInt(750,393,238,178),new RectInt(490,582,246,150),new RectInt(747,582,246,150),new RectInt(490,744,504,266),
        new RectInt(1438,460,598,116),new RectInt(1438,588,598,170),new RectInt(1008,770,1028,241)
    };
    Batch stationPlates;
    internal void GaugeStamp(Gauge id,Vector3 center,Vector3 right,Vector3 top,float fill=.046f){
        var uv=towns[(int)id];
        var b=stationPlates??(stationPlates=new Batch());
        var n=Vector3.Cross(top,right).normalized;
        var color=Pigment("fffef5",.621f);
        int begin=b.p.Count;
        int across=Max(1,CeilToInt(right.magnitude/.326f)),high=Max(1,CeilToInt(top.magnitude/.304f));
        void Pixel(float x,float y){
            Vector3 pos=center+right*(x-.5f)+top*(y-.5f);
            var q=new Vector3((uv.x+1.5f+(uv.width-3)*x)/2048,1-(uv.y+1.5f+(uv.height-3)*(1-y))/1024,-2);
            Point(b,pos,n,color,q);
            b.b[b.b.Count-1]+=new Vector4(fill,fill*.986f,fill*.921f,0);
        }
        if(id==Gauge.Pressure||id==Gauge.Amps){
            const int sides=24;
            Pixel(.5f,.5f);
            for(int j=0;j<sides;j++){
                float a=j*2*PI/sides;
                Pixel(.5f+Cos(a)*.502f,.5f+Sin(a)*.502f);
                b.tri.Add(begin);b.tri.Add(begin+1+(j+1)%sides);b.tri.Add(begin+1+j);
            }
            return;
        }
        for(int k=0;k<=high;k++)for(int j=0;j<=across;j++){
            Pixel(j/(float)across,k/(float)high);
            if(k>=high||j>=across)continue;
            int first=begin+k*(across+1)+j,next=first+across+1;
            b.tri.Add(first);b.tri.Add(next);b.tri.Add(first+1);
            b.tri.Add(first+1);b.tri.Add(next);b.tri.Add(next+1);
        }
    }
    // The starter has a hinged legend behind its enamel lip. Retain the
    // workshop atlas and the stationary bake's real lighting at the hinge.
    internal Transform VentLegend(Vector3 hinge){
        var previous=stationPlates;stationPlates=new Batch();
        GaugeStamp(Gauge.Run,hinge-Vector3.up*.047f,Vector3.right*.566f,Vector3.up*.095f,.084f);
        for(int i=0;i<stationPlates.p.Count;i++)stationPlates.p[i]-=hinge;
        var mat=new Material(Art.world){name="Station / relief shutter"};mat.SetTexture("_Print",Page("GaugePlate"));
        var panel=stationPlates.Bake(root,"Vent legend",mat).transform;
        panel.localPosition=hinge;
        triangles+=stationPlates.tri.Count/3;batches++;stationPlates=previous;
        panel.gameObject.SetActive(false);
        return panel;
    }
    internal void GaugePrintsFinish(){
        if(stationPlates==null)return;
        var sheet=Page("GaugePlate");
        if(!sheet){Debug.LogError("Missing station print atlas");return;}
        var enamel=new Material(Art.world){name="Cinder Vale / enamel"};
        enamel.SetTexture("_Print",sheet);
        stationPlates.Bake(root,"Station / die plates",enamel);
        triangles+=stationPlates.tri.Count/3;batches++;
        stationPlates=null;
    }
}

public sealed partial class LowWater {
    void Plaque(Gauge id,Vector3 p,Vector3 u,float w,float h,float ink=.048f,string metal="4e5143"){
        var n=Normal(u);
        yard.BoxQ(p-n*.014f,P(w+.031f,h+.031f,.026f),Frame(u),metal,Wall,false,.71f,.45f);
        yard.GaugeStamp(id,p,u*w,Y*h,ink);
    }
}
}
