using System;
using UnityEngine;
using HollowAcre.Net;
using static HollowAcre.Art;

namespace HollowAcre {
public sealed class GunView {
    public static readonly string[] Names={"UNARMED","A9   /   PISTOL","C4   /   CARBINE"};
    public readonly Model m;
    public readonly Transform root,muzzle,mag,well,rest,action,pull,baseplate,sight,lever,ejection;
    public readonly bool longgun;
    public readonly float pullLength,removeLength;
    public readonly Vector3 withdraw;
    readonly Vector3 slideRest,boltRest;
    readonly Transform slide,bolt,dot,round;
    readonly MeshFile parts,distant;
    bool compact;
    public GunView(int id,Transform parent){
        longgun=id==2;
        parts=MeshFile.Read(longgun?"Arms/Carbine":"Arms/Pistol");
        distant=MeshFile.Read(longgun?"Arms/WorldCarbine":"Arms/WorldPistol");
        m=parts.Spawn(parent,Art.iron);
        root=m.root;
        m.Parent("Round","Magazine");m.Parent("MagBase","Magazine");
        mag=m["Magazine"];well=m["MagWell"];rest=m["Offhand"];
        baseplate=m["MagBase"];round=m["Round"];
        slide=m[longgun?"ChargingHandle":"Slide"];
        bolt=m[longgun?"Bolt":"Slide"];lever=m["Trigger"];
        pull=m["SlidePull"];action=m["BoltRelease"];ejection=m["Ejection"];sight=m["Sight"];
        muzzle=m["Muzzle"];slideRest=slide.localPosition;boltRest=bolt.localPosition;
        if(!longgun){m.Parent("RearSight","Slide");m.Parent("Sight","Slide");}
        else dot=Solid(root,"Reflex window",sight.localPosition-Vector3.forward*.0063f,
            new Vector3(.041f,.0294f,1),"ffffff",1.1f,PrimitiveType.Quad,Art.Material("Reflex"));
        pullLength=longgun?.085f:.038f;removeLength=longgun?.195f:.136f;
        withdraw=longgun?new Vector3(0,-.995f,.10f):new Vector3(0,-.978f,-.208f);
    }
    public void Render(Vector3 pos,Quaternion rot,float trigger,float cycle,float charge,bool attached,bool hasRounds,Vector3 eye){
        root.SetPositionAndRotation(pos,rot);
        if(longgun){
            bolt.localPosition=boltRest-Vector3.forward*(Mathf.Max(cycle,.985f*charge)*.074f);
            slide.localPosition=slideRest-Vector3.forward*(charge*.085f);
            Vector3 v=root.InverseTransformPoint(eye)-sight.localPosition;
            bool inRange=v.z<-.031f&&v.z> -1.4f&&v.x*v.x+v.y*v.y<.0256f;
            if(dot.gameObject.activeSelf!=inRange)dot.gameObject.SetActive(inRange);
        }else slide.localPosition=slideRest-Vector3.forward*(Mathf.Max(charge,cycle)*pullLength);
        lever.localRotation=Quaternion.Euler(Mathf.Clamp01(trigger)*14,0,0);
        m.Show("Magazine",attached);m.Show("Round",hasRounds);
    }
    public void Detail(float distance){
        float threshold=Art.Quest2?2.6f:3.85f;
        bool useWorld=distance>threshold+(compact?-.52f:.52f);
        if(useWorld==compact)return;
        compact=useWorld;
        foreach(var piece in parts.pieces){
            if(!piece.mesh)continue;
            m[piece.key].GetComponent<MeshFilter>().sharedMesh=compact?distant[piece.key].mesh:piece.mesh;
        }
    }
    public Transform Spare(Transform parent,bool top=true,bool pocket=false){
        var v=Node("Magazine",parent);
        var source=pocket?distant:parts;
        Draw(v,source["Magazine"].mesh,Art.iron);
        if(top)Draw(Node("Follower",v,round.localPosition),source["Round"].mesh,Art.iron);
        return v;
    }
    public Transform Pocket(Transform parent,bool local) {
        var t=Spare(parent,true,!local);
        t.localPosition=new Vector3(0,longgun?-.012f:-.021f,0);
        t.localRotation=Quaternion.Euler(longgun?187:167,90,0);
        // Each spare has a high-contrast pull tab. It vanishes with the magazine.
        var a=mag.InverseTransformPoint(baseplate.position);
        if(local){
            var cap=Solid(t,"Taped baseplate",a-Vector3.up*.003f,
                new Vector3(longgun?.024f:.018f,.005f,longgun?.046f:.035f),"cea155",.79f);
            cap.localRotation=Quaternion.Euler(longgun?3:-9,0,0);
            Solid(t,"Tab",a-Vector3.up*.007f,new Vector3(.014f,.003f,.016f),"edb567",1.04f);
        }
        return t;
    }
    public void SetOnStand(int index){
        var t=Plan.Guns[index];
        // Top edge tilted up along the presentation cradle.
        Quaternion q=Quaternion.Euler(0,index==0?-88:89,0)*Quaternion.Euler(0,0,-49);
        Render(t+new Vector3(index==0?.032f:-.106f,.061f,0),q,0,0,0,true,true,Vector3.zero);
        for(int s=-1;s<2;s+=2){
            var a=t+Vector3.right*s*(index==0?.066f:.2f);
            Solid(root.parent,"Cradle",a-Vector3.up*.032f,new Vector3(.045f,.071f,.242f),"484e49");
        }
    }
}
public sealed class Sidearm {
    public const int Pistol=1,Carbine=2;
    static readonly Vector3 X=Vector3.right,Y=Vector3.up,Z=Vector3.forward;
    public int weapon {get;private set;}
    public int capacity=>weapon==Carbine?30:15;
    public int rounds {get;private set;}
    public bool chamber {get;private set;}
    public int[] reserves=new int[3];
    public int loaded=>rounds+(chamber?1:0);
    public int spares=>(reserves[0]>0?1:0)+(reserves[1]>0?1:0)+(reserves[2]>0?1:0);
    public bool seated {get;private set;}
    public bool locked {get;private set;}
    public bool pulling=>held==Hold.Slide;
    public bool supporting=>held==Hold.Guard;
    public bool handling=>held!=Hold.Free;
    public bool handlingMag=>held==Hold.Mag||held==Hold.Withdraw;
    public bool heldMag=>held==Hold.Mag;
    public bool automatic=>weapon==Carbine;
    #if ACRE_QA
    public void PrepareLastRound(){rounds=0;chamber=true;}
    #endif
    public string stepHint {
        get{
            if(weapon==0)return "Choose a weapon at the bench";
            if(held==Hold.Withdraw)return "Pull the magazine clear";
            if(pulling)return maxPull>.79f?"Release the action":"Pull back to the stop";
            if(heldMag)return seated?"A  Release the old mag":automatic?"Seat the magazine ahead of the grip":"Seat the magazine in the grip";
            if(!seated)return spares>0?"Grip a vest magazine with your left hand":"Find a resupply crate";
            if(locked)return rounds>0?"Rack the action or click right stick":"A  Eject magazine";
            if(!chamber)return rounds>0?"Grip and pull the action back":"A  Eject magazine";
            return "";
        }
    }
    public GunView view=>weapon==0?null:guns[weapon-1];
    public Transform heldObject=>weapon==0?null:loose[weapon-1];
    public int heldCount {get;private set;}
    public float manual {get;private set;}
    public int shotId;
    public Action<Vector3,Vector3,int> onShot;
    public Action<Vector3,Vector3,bool> onCase;
    public Action<string> onMechanism;
    public readonly GunView[] guns=new GunView[2];
    readonly Transform[,] spareVisuals=new Transform[2,3];
    readonly Transform[] loose=new Transform[2];
    readonly Suit actor;
    readonly Pilot driver;
    readonly Soundscape sound;
    public Transform droppedRoot;
    enum Hold {Free, Mag, Withdraw, Slide, Guard}
    Hold held;
    const int dropMax=5;
    readonly Transform[,] dropModel=new Transform[2,dropMax];
    readonly Vector3[] drift=new Vector3[dropMax],spin=new Vector3[dropMax];
    readonly int[] fill=new int[dropMax];
    readonly float[] dropAge=new float[dropMax];
    int cursor;
    float slideCycle,cd,charge,maxPull,magPull,recoil,recoilV,bump,jiggle,magTravel;
    bool captured,ignore;
    Vector3 startHand;
    Quaternion keptAim=Quaternion.identity;
    public Sidearm(Transform parent,Pilot p,Suit body,Soundscape foley){
        driver=p;actor=body;sound=foley;droppedRoot=Node("Discarded",parent);
        for(int i=0;i<2;i++){
            var g=guns[i]=new GunView(i+1,parent);
            g.m.Show(false);
            for(int j=0;j<3;j++){
                var t=spareVisuals[i,j]=g.Pocket(body.slots[j],true);
                t.gameObject.SetActive(false);
            }
            loose[i]=g.Spare(parent);loose[i].gameObject.SetActive(false);
            for(int j=0;j<dropMax;j++){
                dropModel[i,j]=g.Spare(droppedRoot,true,true);
                dropModel[i,j].gameObject.SetActive(false);
            }
        }
    }
    public void Equip(int id,bool ready=true){
        for(int i=0;i<2;i++){
            guns[i].m.Show(id==i+1);
            loose[i].gameObject.SetActive(false);
            for(int j=0;j<dropMax;j++)dropModel[i,j].gameObject.SetActive(false);
        }
        weapon=id;held=Hold.Free;heldCount=0;locked=false;seated=id!=0;
        chamber=seated&&ready;rounds=seated?capacity-(chamber?1:0):0;
        manual=recoil=cd=slideCycle=charge=recoilV=0;ignore=true;
        Resupply();keptAim=driver.r.pose.rotation;
        if(id>0){sound?.UI("seat",.66f);driver.r.Pulse(.45f);}
    }
    public void Resupply(){
        for(int j=0;j<3;j++)reserves[j]=weapon==0?0:capacity;
        ShowPouches();
    }
    void ShowPouches(){
        for(int i=0;i<2;i++)for(int j=0;j<3;j++)
            spareVisuals[i,j].gameObject.SetActive(weapon==i+1&&reserves[j]>0);
    }
    void Mechanism(string clip,float gain=1,float pitch=1){
        sound?.UI(clip,gain,pitch);
        onMechanism?.Invoke(clip);
    }
    public void CancelGrip(){
        if(heldMag)ReleaseSpare();
        if(pulling)ReleaseAction();
        held=Hold.Free;charge=0;maxPull=0;captured=false;
        if(view!=null)view.mag.localPosition=view.well.localPosition;
    }
    int Slot(Vector3 hand,bool full){
        int slot=-1;float r=.169f;
        for(int j=0;j<3;j++){
            if((reserves[j]>0)!=full)continue;
            float d=Vector3.Distance(actor.slots[j].position,hand);
            if(d<r){r=d;slot=j;}
        }
        return slot;
    }
    void Carry(int count,Vector3 initial,Quaternion rotation){
        held=Hold.Mag;heldCount=count;captured=false;magTravel=0;
        var mag=heldObject;
        mag.SetPositionAndRotation(initial,rotation);mag.gameObject.SetActive(true);
        mag.GetChild(0).gameObject.SetActive(count>0);
        driver.l.Pulse(.235f);
    }
    void Drop(int n,Vector3 p,Quaternion q,Vector3 velocity){
        int i=cursor++%dropMax;
        dropAge[i]=0;fill[i]=n;drift[i]=velocity;spin[i]=new Vector3(215,86,-46);
        var obj=dropModel[weapon-1,i];obj.gameObject.SetActive(true);
        obj.GetChild(0).gameObject.SetActive(n>0);obj.SetPositionAndRotation(p,q);
    }
    void Gravity(float dt){
        for(int i=0;i<dropMax;i++){
            var o=dropModel[weapon-1,i];if(!o.gameObject.activeSelf)continue;
            dropAge[i]+=dt;
            if(dropAge[i]>15){o.gameObject.SetActive(false);continue;}
            if(spin[i].sqrMagnitude<.1f)continue;
            drift[i]+=Physics.gravity*dt;
            var delta=drift[i]*dt;
            if(Physics.Raycast(o.position+Y*.024f,delta.normalized,out var hit,delta.magnitude+.04f,Walls)){
                if(hit.normal.y>.5f||dropAge[i]>1.5f){
                    o.SetPositionAndRotation(hit.point+Y*.019f,Quaternion.Euler(0,Mathf.Repeat(cursor*137+i*62,360),90));
                    spin[i]=Vector3.zero;continue;
                }
                drift[i]=Vector3.Reflect(drift[i],hit.normal)*.32f;
            }
            o.position+=delta;o.Rotate(spin[i]*dt,Space.Self);
            if(o.position.y<.015f){o.position=Flat(o.position)+Y*.018f;o.rotation=Quaternion.Euler(0,i*61,90);spin[i]=Vector3.zero;}
        }
    }

    public void Eject(bool catchInHand=false){
        if(!seated||view==null)return;
        var v=view;
        var position=v.mag.position;Quaternion q=v.root.rotation;
        if(catchInHand)Carry(rounds,position,q);
        else Drop(rounds,position+q*v.withdraw*.063f,q,q*v.withdraw*.83f);
        rounds=0;seated=false;
        v.mag.localPosition=v.well.localPosition;
        Mechanism("eject",.8f,automatic?.9f:1.057f);driver.r.Pulse(.203f);
    }
    void ReleaseSpare(){
        if(!heldMag)return;
        int s=Slot(driver.l.pose.position,false);
        if(s>=0 && heldCount>0) {
            reserves[s]=heldCount;Mechanism("latch",.52f,1.28f);ShowPouches();
        } else Drop(heldCount,heldObject.position,heldObject.rotation,-Y*.32f);
        held=Hold.Free;heldCount=0;captured=false;heldObject.gameObject.SetActive(false);
    }
    void Seat(){
        if(!heldMag||seated)return;
        rounds=heldCount;heldCount=0;held=Hold.Free;seated=true;
        captured=false;heldObject.gameObject.SetActive(false);view.mag.localPosition=view.well.localPosition;
        Mechanism("seat",.9f,automatic?.89f:1.11f);
        driver.l.Pulse(.55f,.062f);driver.r.Pulse(.33f);
    }
    void Feed(){
        if(!chamber&&rounds>0&&seated){rounds--;chamber=true;}
        locked=seated&&!chamber;
    }
    void ReleaseAction(bool releaseCatch=false) {
        if(!pulling&&!releaseCatch)return;
        if(releaseCatch||maxPull>.764f){
            if(chamber&&!releaseCatch){
                chamber=false;
                onCase?.Invoke(view.ejection.position,view.root.right,true);
            }
            locked=false;Feed();
            Mechanism("rack",.789f,automatic?.89f:1.076f);
            driver.r.Pulse(.423f,.048f);driver.l.Pulse(.253f,.042f);
        } else Mechanism("latch",.45f,1.08f);
        if(pulling)held=Hold.Free;
        charge=maxPull=0;
    }
    void Grip(){
        var v=view;
        Vector3 hand=driver.l.pose.position;
        float d=Vector3.Distance(v.pull.position,hand);
        float off=Vector3.Distance(v.rest.position,hand);
        float b=Vector3.Distance(v.baseplate.position,hand);
        var rel=v.root.InverseTransformPoint(hand);
        int slot=Slot(hand,true);
        bool onTop=rel.y>(automatic?.067f:.038f)&&rel.z<(automatic?.067f:.084f);
        if(d<.155f&&onTop&&d<=(slot<0?1:Vector3.Distance(hand,actor.slots[slot].position)+.012f)){
            held=Hold.Slide;startHand=rel;maxPull=0;
            Mechanism("latch",.33f,.93f);driver.l.Pulse(.21f);
        } else if(seated&&b<.118f&&rel.y<-.046f&&(automatic||rel.y<-.083f||b+.011f<off)&&b<=(slot<0?1:Vector3.Distance(hand,actor.slots[slot].position))){
            held=Hold.Withdraw;startHand=rel;magPull=0;driver.l.Pulse(.197f);
        } else if(slot>=0){
            int count=reserves[slot];reserves[slot]=0;ShowPouches();
            Carry(count,actor.slots[slot].position,actor.slots[slot].rotation);
            Mechanism("latch",.46f,1.155f);
        } else if(off<(automatic?.213f:.154f)){
            held=Hold.Guard;driver.l.Pulse(.18f);
        } else {
            for(int i=0;i<dropMax;i++){
                var obj=dropModel[weapon-1,i];
                if(obj.gameObject.activeSelf&&fill[i]>0&&Vector3.Distance(hand,obj.position)<.251f){
                    Carry(fill[i],obj.position,obj.rotation);obj.gameObject.SetActive(false);break;
                }
            }
        }
    }
    void Mechanic(float dt,ref PlayerPose p,bool active){
        var v=view;var l=driver.l;var r=driver.r;
        if(active&&r.pressed1){
            if(held==Hold.Withdraw)Eject(true);
            else Eject();
        }
        if(active&&r.clicked&&locked&&held==Hold.Free)ReleaseAction(true);
        if(active&&l.pinch&&held==Hold.Free)Grip();
        var rel=v.root.InverseTransformPoint(l.pose.position);
        if(pulling) {
            float current=Mathf.Clamp01((startHand.z-rel.z)/v.pullLength);
            if(current>.764f&&maxPull<=.764f)l.Pulse(.42f);
            maxPull=Mathf.Max(current,maxPull);charge=current;
            var hand=v.pull.position-v.root.forward*v.pullLength*current;
            p.left=hand+v.root.up*.013f-v.root.right*.03f;
            p.leftRot=v.root.rotation*Quaternion.Euler(0,0,-54);
            if(!l.grab||Vector3.Distance(rel,startHand)>.34f)ReleaseAction();
        } else if(held==Hold.Withdraw){
            magPull=Mathf.Clamp(Vector3.Dot(rel-startHand,v.withdraw),0,v.removeLength);
            v.mag.localPosition=v.well.localPosition+magPull*v.withdraw;
            p.left=v.baseplate.position-v.root.right*.012f;
            p.leftRot=v.root.rotation;
            if(magPull>v.removeLength*.702f)Eject(true);
            else if(!l.grab){held=Hold.Free;v.mag.localPosition=v.well.localPosition;Mechanism("latch",.34f);}
        } else if(heldMag) {
            Transform mag=heldObject;
            var z=v.root.rotation;
            var inlet=v.well.localPosition+v.withdraw*v.removeLength;
            var heldPos=l.pose.position+l.pose.rotation*new Vector3(.013f,.024f,.004f);
            var looseLocal=v.root.InverseTransformPoint(heldPos);
            var along=Vector3.Dot(looseLocal-v.well.localPosition,v.withdraw);
            var radial=(looseLocal-v.well.localPosition-v.withdraw*along).magnitude;
            var align=Mathf.InverseLerp(.285f,.159f,Vector3.Distance(inlet,looseLocal));
            var targetRot=Quaternion.Slerp(l.pose.rotation,z,align);
            if(!seated&&!captured&&radial<.083f&&along<v.removeLength+.114f&&along>.023f&&Vector3.Dot(l.pose.rotation*Y,z*Y)>-.12f){
                captured=true;magTravel=Mathf.Clamp(along,.025f,v.removeLength);driver.l.Pulse(.129f,.03f);
            }
            if(captured){
                if(radial>.176f||along>v.removeLength+.14f){captured=false;}
                else {
                    magTravel=Mathf.MoveTowards(magTravel,Mathf.Clamp(along-.028f,0,v.removeLength),dt*1.64f);
                    heldPos=v.well.position+z*v.withdraw*magTravel;
                    targetRot=z;
                    p.left=heldPos-z*new Vector3(.014f,.034f,0);p.leftRot=z;
                    if(magTravel<(automatic?.06f:.047f)||(!l.grab&&along<v.removeLength*.885f)){Seat();return;}
                }
            }
            mag.SetPositionAndRotation(Vector3.Lerp(mag.position,heldPos,Damp(captured?44:33,dt)),Quaternion.Slerp(mag.rotation,targetRot,Damp(31,dt)));
            if(!l.grab)ReleaseSpare();
        } else if(supporting){
            p.left=automatic?v.rest.position-v.root.up*.018f-v.root.right*.018f:v.rest.position-v.root.right*.045f-v.root.up*.018f;
            p.leftRot=v.root.rotation*Quaternion.Euler(automatic?-6:7,automatic?7:14,automatic?69:24);
            if(!l.grab||Vector3.Distance(v.rest.position,l.pose.position)>(automatic?.33f:.244f))held=Hold.Free;
        }
    }
    void Shot(){
        if(!chamber||locked||pulling||held==Hold.Withdraw){
            if(driver.r.tap){Mechanism("empty",.71f);driver.r.Pulse(.093f);}
            return;
        }
        cd=automatic?.104f:.149f;shotId++;slideCycle=1;
        chamber=false;Feed();
        recoilV+=(automatic?92:191)*(supporting?.58f:1);
        jiggle=UnityEngine.Random.Range(-1f,1f);bump=automatic?.022f:.029f;
        driver.r.Pulse(automatic?.758f:.897f,.066f);if(supporting)driver.l.Pulse(.312f);
        sound?.UI(automatic?"carbine":"pistol",.926f,UnityEngine.Random.Range(.933f,1.055f));
        onCase?.Invoke(view.ejection.position,view.root.right,false);
        onShot?.Invoke(view.muzzle.position,view.root.forward,weapon);
    }
    public void Tick(float dt,ref PlayerPose p,bool active,bool stow=false){
        p.gun=weapon;p.shots=shotId;
        p.flags&=~(Suit.SeatedMag|Suit.Charged|Suit.Support|Suit.Held|Suit.Racking|Suit.Lock|Suit.Stowed);
        if(weapon==0){p.gunPos=p.right;p.gunRot=p.rightRot;return;}
        Gravity(dt);
        var v=view;
        var right=driver.r;var left=driver.l;
        cd=Mathf.Max(0,cd-dt);
        float spring=1-Mathf.Exp(-24*dt);
        bump=Mathf.Lerp(bump,0,spring);
        float sub=dt/3;
        for(int t=0;t<3;t++){recoilV-=recoil*711f*sub;recoilV*=Mathf.Exp(-19f*sub);recoil+=recoilV*sub;}
        var aim=right.aim;
        if(supporting&&automatic){
            var axis=left.pose.position-right.pose.position-aim*Y*.076f;
            if(axis.sqrMagnitude>.013f&&Vector3.Dot(axis.normalized,aim*Z)>.16f)
                aim=Quaternion.Slerp(aim,Quaternion.LookRotation(axis,aim*Y),.88f);
        }
        if(Quaternion.Dot(keptAim,keptAim)<.8f||Quaternion.Angle(keptAim,aim)>47)keptAim=aim;
        keptAim=Quaternion.Slerp(keptAim,aim,Damp(supporting?32:58,dt));
        var rot=keptAim*Quaternion.Euler(-recoil,jiggle*recoil*.21f,jiggle*recoil*.189f);
        float rise=automatic?.027f:.033f;
        var pos=right.pose.position+rot*Y*rise-rot*Z*bump;
        if(stow){
            rot=actor.core.rotation*Quaternion.Euler(68,-14,1);
            pos=actor.pelvis+actor.core.right*.272f-actor.core.up*.037f;
            p.flags|=Suit.Stowed;
        }else {p.right=pos-rot*Y*rise;p.rightRot=rot;}
        v.root.SetPositionAndRotation(pos,rot);
        if(stow||!active||!left.tracked){
            if(held!=Hold.Free)CancelGrip();
        } else Mechanic(dt,ref p,active);
        if(!right.fire)ignore=false;
        slideCycle=Mathf.Max(0,slideCycle-dt*12.91f);
        manual=Mathf.MoveTowards(manual,charge,dt*24);
        if(active&&!stow&&right.tracked&&!ignore&&cd<=0&&(automatic?right.fire:right.tap))Shot();
        v.Render(pos,rot,active?right.trigger:0,locked?1:slideCycle,manual,seated,rounds>0,p.head);
        p.gunPos=pos;p.gunRot=rot;p.ammo=loaded;p.shots=shotId;
        p.mags=(reserves[0]>0?1:0)|(reserves[1]>0?2:0)|(reserves[2]>0?4:0);
        p.flags|=(seated?Suit.SeatedMag:0)|(chamber?Suit.Charged:0)|(supporting?Suit.Support:0)|(heldMag?Suit.Held:0)
            |(pulling?Suit.Racking:0)|(locked?Suit.Lock:0);
        p.pitch=manual;
    }
}
}

