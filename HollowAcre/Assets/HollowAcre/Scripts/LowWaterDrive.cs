using UnityEngine;
using static UnityEngine.Mathf;
using static HollowAcre.Art;

namespace HollowAcre {
public sealed partial class Yard {
    // Keep the original needle silhouette and material in the light bake.
    // Each live meter has its own spindle after the static lighting pass.
    internal string MovingPointer(int id,Vector3 a,Vector3 b,Vector3 c,Vector3 n){
        int oldRoom=roomPass,oldUnit=fixture;
        // Bank 15 is reserved for four moving gauge needles. The station
        // shell and the thirteen doorway groups occupy banks 0 to 9.
        Subgroup(106+id);
        int key=RoomCell();
        Blade(a,b,c,"42251b",true,n);
        roomPass=oldRoom;fixture=oldUnit;
        return "Block "+key;
    }
    internal Transform Fitting(string label,Vector3 origin,System.Action<Yard> build){
        var item=new Yard("03 / "+label){singleBatch=true};
        item.lamps.AddRange(lamps);
        build(item);
        var joint=item.root;
        joint.SetParent(root,false);joint.localPosition=origin;
        foreach(var part in item.map.Values){
            for(int k=0;k<part.p.Count;k++)part.p[k]-=origin;
            part.Bake(joint,label,Art.world);
            triangles+=part.tri.Count/3;batches++;
        }
        return joint;
    }
}

public sealed partial class LowWater {
    sealed class Reading {
        public string key;
        public Vector3 hinge;
        public float dial,atRest;
        public Transform spindle;
    }
    readonly Reading[] needles=new Reading[4];
    readonly Transform[] checkArms=new Transform[2],fittings=new Transform[2],coolers=new Transform[2];
    readonly float[] rotation=new float[2];

    void RegisterNeedle(int id,Vector3 a,Vector3 b,Vector3 c,Vector3 front,Vector3 center,float rest){
        var key=yard.MovingPointer(id,a,b,c,front);
        needles[id]=new Reading{key=key,hinge=center,atRest=rest,dial=rest};
    }
    void InstallGauges(){
        for(int i=0;i<needles.Length;i++){
            var meter=needles[i];
            var plate=root.Find(meter.key);
            if(!plate||plate.GetComponent<MeshFilter>().sharedMesh.vertexCount!=3){
                Debug.LogError("Station instrument must have its own pointer mesh");
                continue;
            }
            meter.spindle=Node("Instrument / "+i,root,meter.hinge);
            plate.SetParent(meter.spindle,true);
        }
        for(int i=0;i<2;i++){
            Plumbing(i);
            CoolingFan(i);
        }
    }
    static float MainPressure(float t,int i){
        float u=Max(0,t-.465f);
        float rise=SmoothStep(.103f,i==0?.802f:.731f,InverseLerp(.096f,1.083f,t));
        return rise+.135f*Sin(u*13.7f)*Exp(-u*2.27f);
    }
    static float MainCurrent(float t,int i){
        // Locked-rotor current rises first. The reading then falls as the
        // impeller spins up, with a smaller kick at the end of the purge.
        float v=Max(0,t-.162f);
        return (i==0?.534f:.612f)+.353f*Exp(-v*3.61f)+.065f*Sin(v*15.71f)*Exp(-v*1.392f);
    }
    void MeterMotion(int index,float clock,float dt,bool restart){
        var machine=machines[index];
        float t=machine.age;
        bool on=t>=0;
        if(!on&&!restart)return;
        if(restart)rotation[index]=0;
        float speed=SmoothStep(0,1,InverseLerp(.023f,.758f,t));
        rotation[index]=Repeat(rotation[index]+dt*speed*(index==0?531f:568f),360);
        coolers[index].localRotation=Quaternion.AngleAxis(rotation[index],Z);
        float pressure=MainPressure(t,index)*Lerp(.26f,1,recharge[index])*(1-.391f*crossFeed[index]);
        for(int j=0;j<2;j++){
            var part=needles[2*j+index];
            if(!part.spindle)continue;
            float demand=j==0||index==1?.103f:.024f;
            if(on)demand=j==0||index==1?pressure:MainCurrent(t,index)*(1+.173f*crossFeed[index]);
            part.dial=restart?demand:MoveTowards(part.dial,demand,dt*(j==1?4.163f:1.426f));
            float vibrate=on?1.21f*Sin(12.636f*clock+index*2+j)+.511f*Sin(21.07f*clock+index+j):0;
            part.spindle.localRotation=Quaternion.AngleAxis((part.atRest-part.dial)*270+vibrate,Z);
        }
        var p=TestCock(index);
        float side=index==0?-1:1;
        float push=SmoothStep(0,1,InverseLerp(.098f,.194f,t))*(1-SmoothStep(0,1,InverseLerp(1.058f,1.186f,t)));
        push+=.741f*SmoothStep(0,1,InverseLerp(1.247f,1.367f,t))*(1-SmoothStep(0,1,InverseLerp(1.612f,1.731f,t)));
        float knock=on?Exp(-Max(t-.081f,0)*5.01f)+.452f*push:0;
        float tremor=knock*Sin(52.4f*t);
        fittings[index].localPosition=p+P(.0026f*tremor,-.0033f*tremor,0);
        checkArms[index].localRotation=Quaternion.AngleAxis(side*(32.73f*push+3.41f*tremor),Z);
    }

    void CoolingFan(int index){
        // Seven narrow vanes turn just inside the motor's stationary louvres.
        // Matching the rotor depth to the shroud keeps the guard above it,
        // even when viewed sideways through the end bell.
        Vector3 origin=P(index==0?-4.38f:4.21f,1.543f,(index==0?.837f:3.546f)+3.112f);
        var grille=origin+Z*.019f;
        yard.Fitting("End bell / retainer "+index,grille,part=>{
            part.Hoop(grille,X*.593f,Y*.593f,.039f,index==0?"405953":"485453",Quest2?16:21,5,Wall);
            for(int j=0;j<4;j++){
                float a=PI*(.25f+j*.5f);
                var pin=grille+(X*Cos(a)+Y*Sin(a))*.594f;
                part.Tube(pin+Z*.031f,pin+Z*.052f,.028f,.026f,Bare,Wall,6);
            }
        });
        coolers[index]=yard.Fitting("Motor / ventilation "+index,origin,part=>{
            for(int j=0;j<7;j++){
                float phase=2*PI*j/7;
                Vector3 Edge(float a,float r)=>origin+X*(r*Cos(phase+a))+Y*(r*Sin(phase+a));
                var a=Edge(-.18f,.122f);
                var b=Edge(.36f,.122f);
                var c=Edge(.483f,.436f);
                var d=Edge(.181f,.537f);
                var e=Edge(.457f,.546f);
                part.Facet(a,b,c,d,"6f735d",Wall,.8f,.52f,true,Z);
                part.Blade(c,d,e,"626b58",true,Z);
            }
            part.Tube(origin-Z*.005f,origin+Z*.018f,.151f,.148f,"59594b",Wall,13);
            part.Tube(origin+Z*.018f,origin+Z*.025f,.068f,.059f,Crown,Wall,7);
        });
    }

    // A check lever on a branch pipe relieves air above the impeller.
    // Its spill lands on a shallow slotted plate cast into the concrete.
    void Plumbing(int i){
        float side=i==0?-1:1;
        Vector3 p=TestCock(i),u=X*side,hinge=p+Y*.183f+Z*.046f;
        fittings[i]=yard.Fitting("Pressure tapping / "+i,p,part=>{
            const int sides=9;
            var seat=p+Z*.139f+Y*.117f;
            part.Box(seat,P(.16f,.255f,.048f),"555849",Wall);
            for(int s=-1;s<2;s+=2){
                var peg=seat+Y*(s*.094f);
                part.Tube(peg-Z*.023f,peg-Z*.044f,.016f,.016f,"a89774",Wall,6);
            }
            var joint=p+Y*.137f+Z*.046f;
            part.Tube(seat-Y*.004f,joint,.053f,.044f,Bare,Wall,sides);
            part.Tube(joint-Y*.043f,joint+Y*.025f,.058f,.058f,"a67d48",Wall,7);
            part.Tube(joint+Y*.02f,hinge+Y*.021f,.038f,.03f,"756d56",Wall,sides);
            part.Tube(joint-Y*.022f,p+Y*.047f+Z*.013f,.039f,.03f,"976f40",Wall,sides);
            part.Tube(p+Y*.052f+Z*.013f,p,.029f,.023f,"b19567",Wall,sides);
            part.Tube(p+Y*.008f,p-Y*.004f-Z*.002f,.019f,.017f,Midnight,Wall,sides);
            var pipe=joint+u*.043f;
            var outboard=p+u*.151f+Z*.048f;
            part.Hose(new[]{pipe,pipe+u*.069f,outboard+Y*.198f,
                outboard+Y*.297f+Z*.009f,outboard+Y*.336f+Z*.063f,
                outboard+Y*.338f+Z*.126f},.017f,"906443",7,Wall,.522f);
            var union=outboard+Y*.337f+Z*.075f;
            part.Tube(union-Z*.038f,union+Z*.031f,.034f,.034f,Bare,Wall,6);
            part.Tube(hinge-Z*.047f,hinge+Z*.054f,.022f,.021f,Midnight,Wall,7);
        });
        checkArms[i]=yard.Fitting("Check arm / "+i,hinge,part=>{
            part.Tube(hinge-Z*.036f,hinge+Z*.035f,.037f,.037f,"a78148",Wall,9);
            var a=hinge-Z*.018f;
            var b=a+u*.117f;
            part.Rod(a,b,.023f,"b68345",Wall,false,.016f);
            part.Tube(b-u*.055f,b+u*.033f,.02f,.019f,i==0?"872f26":"b58229",Wall,7);
            part.Tube(hinge-Z*.049f,hinge-Z*.038f,.015f,.018f,"b3a577",Wall,6);
        });
        checkArms[i].SetParent(fittings[i],true);
        var g=Strainer(i);
        yard.Fitting("Floor strainer / "+i,g,part=>{
            int sides=Quest2?16:24;
            part.Tube(g-Y*.007f,g+Y*.007f,.237f,.232f,"74664e",Wall,sides);
            part.Tube(g+Y*.006f,g+Y*.008f,.202f,.198f,"151b19",Wall,sides);
            var q=Quaternion.Euler(0,i==0?-17:21,0);
            for(int j=-5;j<=5;j++){
                float d=j*.0331f;
                float w=Sqrt(.198f*.198f-d*d);
                var b=g+q*P(0,.009f,d);
                part.BoxQ(b,P(2*w,.006f,.016f),q,j%3==1?"655e4a":"4e5043",Wall);
            }
            part.BoxQ(g+Y*.0091f,P(.023f,.006f,.399f),q,"685944",Wall);
            for(int j=0;j<4;j++){
                var fastener=g+Tooth(.217f,.007f,PI*(j*.5f+.181f));
                part.Tube(fastener,fastener+Y*.007f,.013f,.013f,"282c26",Wall,6);
            }
        });
    }
}
}
