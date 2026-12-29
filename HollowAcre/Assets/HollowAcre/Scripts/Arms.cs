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
    int lastVisible=-1;
    readonly MeshFilter installed;
    public GunView(int id,Transform parent){
        longgun=id==2;
        parts=MeshFile.Read(longgun?"Arms/Carbine":"Arms/Pistol");
        distant=MeshFile.Read(longgun?"Arms/WorldCarbine":"Arms/WorldPistol");
        m=parts.Spawn(parent,Art.iron);
        root=m.root;
        m.Parent("Round","Magazine");m.Parent("MagBase","Magazine");
        mag=m["Magazine"];well=m["MagWell"];rest=m["Offhand"];
        baseplate=m["MagBase"];round=m["Round"];
        installed=round.GetComponent<MeshFilter>();
        slide=m[longgun?"ChargingHandle":"Slide"];
        bolt=m[longgun?"Bolt":"Slide"];lever=m["Trigger"];
        pull=m["SlidePull"];action=m["BoltRelease"];ejection=m["Ejection"];sight=m["Sight"];
        muzzle=m["Muzzle"];slideRest=slide.localPosition;boltRest=bolt.localPosition;
        if(!longgun){m.Parent("RearSight","Slide");m.Parent("Sight","Slide");}
        // Retain the pistol's sliding sight anchor. Both windows are actual
        // apertures, with the line of sight crossing the game's ray at 15 m.
        var lens=Art.Material("Reflex");
        Vector3 aperture=longgun?new Vector3(.041f,.0294f,1):new Vector3(.0257f,.0167f,1);
        float zero=(muzzle.localPosition.y-root.InverseTransformPoint(sight.position).y)/15f;
        lens.SetVector("_Lens",new Vector4(aperture.x,aperture.y,zero,longgun?1:0));
        dot=Solid(sight,"Coated combiner",Vector3.back*(longgun?.0063f:.001f),aperture,
            "ffffff",1.1f,PrimitiveType.Quad,lens);
        pullLength=longgun?.085f:.038f;removeLength=longgun?.195f:.136f;
        withdraw=longgun?new Vector3(0,-.995f,.10f):new Vector3(0,-.978f,-.208f);
    }
    public void Render(Vector3 pos,Quaternion rot,float trigger,float cycle,float charge,bool attached,bool hasRounds,Vector3 eye,bool pose=true){
        if(pose)root.SetPositionAndRotation(pos,rot);
        if(longgun){
            bolt.localPosition=boltRest-Vector3.forward*(Mathf.Max(cycle,.985f*charge)*.074f);
            slide.localPosition=slideRest-Vector3.forward*(charge*.085f);
        }else slide.localPosition=slideRest-Vector3.forward*(Mathf.Max(charge,cycle)*pullLength);
        var v=sight.InverseTransformPoint(eye);
        bool inRange=v.z<-.022f&&v.z> -1.42f&&v.x*v.x+v.y*v.y<.069f;
        if(dot.gameObject.activeSelf!=inRange)dot.gameObject.SetActive(inRange);
        lever.localRotation=Quaternion.Euler(Mathf.Clamp01(trigger)*14,0,0);
        m.Show("Magazine",attached);m.Show("Round",hasRounds);
    }
    public void DisplayLoad(int rounds){
        if(compact||rounds<=0||rounds==lastVisible)return;
        lastVisible=rounds;
        installed.sharedMesh=MagazineWindow.Gauge(longgun?2:1,rounds);
    }
    public void Detail(float distance){
        float threshold=Art.Quest2?1.44f:1.97f;
        bool useWorld=distance>threshold+(compact?-.206f:.206f);
        if(useWorld==compact)return;
        compact=useWorld;lastVisible=-1;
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
    public static Vector3 RestPosition(int index){
        // Fit the grip within ordinary standing reach of the edge of the worktop.
        return new Vector3(index==0?-1.025f:.958f,index==0?1.0623f:1.1077f,-76.852f);
    }
    public static Quaternion OnBench(int index)=>Quaternion.Euler(0,index==0?-88:88,0);
    public void SetOnStand(int index){
        var t=RestPosition(index);
        var q=OnBench(index);
        Render(t,q,0,0,0,true,true,Vector3.zero);
        var shoe=Node("Issue cradle",root.parent);
        shoe.SetPositionAndRotation(new Vector3(t.x,.9537f,t.z),q);
        Draw(shoe,MeshFile.Read("Arms/Cradles")[longgun?"Carbine":"Pistol"].mesh,Art.iron);
        shoe.gameObject.layer=10;
        void SolidRest(Vector3 center,Vector3 size){
            var c=shoe.gameObject.AddComponent<BoxCollider>();
            c.center=center;c.size=size;c.contactOffset=.0014f;
        }
        void Seat(float z,float height,float half,float width,float lip){
            SolidRest(new Vector3(0,height*.5f,z),new Vector3(.04f,height,width));
            if(height>.045f)
                SolidRest(new Vector3(0,height-.0065f,z),new Vector3(2*half+.021f,.013f,width+.003f));
            for(int sign=-1;sign<=1;sign+=2)
                SolidRest(new Vector3(sign*(half+.0054f),height+lip*.5f-.004f,z),
                    new Vector3(.0108f,lip+.008f,width+.003f));
            var dark=SoftShadow(shoe,.196f,width+.083f);
            dark.localPosition=new Vector3(0,.0013f,z);
            Paint(dark.GetComponent<Renderer>(),new Color(.009f,.008f,.006f,.75f),true);
        }
        if(longgun){
            Seat(-.273f,.143f,.0238f,.024f,.025f);
            Seat(.309f,.2072f,.0254f,.032f,.029f);
        }else{
            Seat(-.018f,.0247f,.0174f,.032f,.012f);
            Seat(.106f,.13615f,.0159f,.029f,.018f);
        }
        float zmid=longgun?.017f:.046f;
        SolidRest(new Vector3(0,.0047f,zmid),new Vector3(.04f,.0094f,longgun?.669f:.194f));
        var baseMark=SoftShadow(shoe,.145f,longgun?.977f:.276f);
        baseMark.localPosition=new Vector3(0,.0012f,zmid);
        Paint(baseMark.GetComponent<Renderer>(),new Color(.012f,.01f,.009f,.56f),true);
        var shade=SoftShadow(root,.208f,longgun?1.15f:.341f);
        shade.SetPositionAndRotation(new Vector3(t.x,.9551f,t.z)+q*Vector3.forward*(longgun?.095f:.037f),
            q*Quaternion.Euler(90,0,0));
        Paint(shade.GetComponent<Renderer>(),new Color(.009f,.008f,.006f,.36f),true);
    }
}
public sealed partial class Sidearm {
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
    public bool partialMag=>heldMag&&heldCount>0&&heldCount<capacity&&!captured;
    public int pickupId {get;private set;}
    bool rejectedEmpty;
    public bool TopOff(int request){
        if(request!=pickupId||!partialMag)return false;
        heldCount=capacity;MagazineWindow.Apply(heldObject,weapon,heldCount);other.Pulse(.311f,.061f);
        Mechanism("latch",.357f,1.225f);
        return true;
    }
    public bool automatic=>weapon==Carbine;
    #if ACRE_QA
    public void PrepareLastRound(){rounds=0;chamber=true;}
    #endif
    public string stepHint {
        get{
            if(weapon==0)return "Hold either grip on a gun at the bench";
            if(onGround)return inReach?"Hold grip to pick it back up":"Weapon dropped     /     Y for recovery";
            if(!inHand)return "Hold grip at your right hip to draw";
            if(holsterReady)return "Release grip here to stow";
            if(blocked)return "Weapon obstructed";
            if(held==Hold.Withdraw)return "Pull the magazine clear";
            if(pulling)return maxPull>.79f?"Release the action":"Pull back to the stop";
            if(heldMag)return seated?"A   Release the old mag":inWell?"Push up to seat":automatic?"Guide the magazine into the well":"Guide the magazine into the grip";
            if(!seated)return spares>0?"Take a vest magazine with your free hand":"Find a resupply crate";
            if(locked)return rounds>0?"Rack or click the gun-hand stick":"A  Eject magazine";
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
    public Action<Vector3,Vector3,bool,bool> onCase;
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
    readonly Transform[,] dropModel=new Transform[2,dropMax];
    readonly PhysicalGear[,] spent=new PhysicalGear[2,dropMax];
    int cursor;
    float slideCycle,cd,charge,maxPull,magPull,recoil,recoilV,bump,jiggle,magTravel;
    bool captured,ignore;
    float insertionStart;
    public bool inWell=>heldMag&&captured;
    public static Vector3 MagOffset(bool left)=>new Vector3(left?-.004f:.004f,.029f,.004f);
    Vector3 startHand;
    public Palm primary=>leftHanded?driver.l:driver.r;
    public Palm other=>leftHanded?driver.r:driver.l;
    public Sidearm(Transform parent,Pilot p,Suit body,Soundscape foley){
        driver=p;actor=body;sound=foley;droppedRoot=Node("Discarded",parent);
        for(int i=0;i<2;i++){
            var g=guns[i]=new GunView(i+1,parent);
            physics[i]=new PhysicalGear(g.root,i==1,false,foley);
            physics[i].echo.heard=key=>onMechanism?.Invoke(key);
            storage[i]=new Loan();
            g.m.Show(false);
            for(int j=0;j<3;j++){
                var t=spareVisuals[i,j]=g.Pocket(body.slots[j],true);
                t.gameObject.SetActive(false);
            }
            loose[i]=g.Spare(parent);loose[i].gameObject.SetActive(false);
            for(int j=0;j<dropMax;j++){
                dropModel[i,j]=g.Spare(droppedRoot,true,true);
                spent[i,j]=new PhysicalGear(dropModel[i,j],i==1,true,foley);
                dropModel[i,j].gameObject.SetActive(false);
            }
        }
    }
    public void Equip(int id,bool ready=true){
        leftDock.Reset();rightDock.Reset();
        for(int i=0;i<2;i++){
            storage[i].occupied=false;
            physics[i].Secure();
            guns[i].m.Show(id==i+1);
            if(rack[i]!=null){
                var v=rack[i];v.m.Show(id!=i+1);
                v.Render(v.root.position,v.root.rotation,0,0,0,true,true,Vector3.zero);
            }
            loose[i].gameObject.SetActive(false);
            for(int j=0;j<dropMax;j++)dropModel[i,j].gameObject.SetActive(false);
        }
        weapon=id;held=Hold.Free;heldCount=0;locked=false;seated=id!=0;
        chamber=seated&&ready;rounds=seated?capacity-(chamber?1:0):0;
        manual=recoil=cd=slideCycle=charge=recoilV=0;ignore=true;
        state=CarryState.Belt;leftHanded=false;inReach=holsterReady=false;
        bump=jiggle=maxPull=magPull=0;captured=false;cursor=0;
        if(id!=0){
            rig.AttachedMagazine(true);
            view.mag.localPosition=view.well.localPosition;
            PlaceBelt();
        }
        Resupply();
    }
    public void Resupply(){
        for(int j=0;j<3;j++)reserves[j]=weapon==0?0:capacity;
        ShowPouches();
    }
    void ShowPouches(){
        for(int i=0;i<2;i++)for(int j=0;j<3;j++){
            bool visible=weapon==i+1&&reserves[j]>0;
            spareVisuals[i,j].gameObject.SetActive(visible);
            if(visible)MagazineWindow.Apply(spareVisuals[i,j],weapon,reserves[j]);
        }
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
        pickupId++;rejectedEmpty=false;
        held=Hold.Mag;heldCount=count;captured=false;magTravel=0;
        var mag=heldObject;
        mag.SetPositionAndRotation(initial,rotation);mag.gameObject.SetActive(true);
        MagazineWindow.Apply(mag,weapon,count);
        other.Pulse(.235f);
    }
    void Drop(int n,Vector3 p,Quaternion q,Vector3 velocity){
        int i=NextSpace(weapon-1);cursor=i+1;
        ref var state=ref stack[weapon-1,i];state.age=0;state.count=n;
        var obj=dropModel[weapon-1,i];obj.gameObject.SetActive(true);
        obj.GetChild(0).gameObject.SetActive(n>0);
        var shell=spent[weapon-1,i];
        shell.Toss(p,q,velocity,q*new Vector3(3.46f,2.2f,-1.13f));
    }
    public void Eject(bool catchInHand=false){
        if(!seated||view==null)return;
        var v=view;
        rig.AttachedMagazine(false);
        var position=v.mag.position;Quaternion q=v.root.rotation;
        if(catchInHand)Carry(rounds,position,q);
        else Drop(rounds,position+q*v.withdraw*.063f,q,q*v.withdraw*.83f);
        rounds=0;seated=false;
        v.mag.localPosition=v.well.localPosition;
        Mechanism("eject",.8f,automatic?.9f:1.057f);primary.Pulse(.203f);
    }
    void ReleaseSpare(){
        if(!heldMag)return;
        int s=Slot(other.pose.position,false);
        if(s>=0 && heldCount>0) {
            reserves[s]=heldCount;Mechanism("latch",.52f,1.28f);ShowPouches();
            other.Pulse(.197f+.138f*heldCount/capacity,.039f);
        } else Drop(heldCount,heldObject.position,heldObject.rotation,Vector3.ClampMagnitude(otherSpeed,4f)-Y*.18f);
        held=Hold.Free;heldCount=0;captured=false;heldObject.gameObject.SetActive(false);
    }
    void Seat(){
        if(!heldMag||seated)return;
        rounds=heldCount;heldCount=0;held=Hold.Free;seated=true;rig.AttachedMagazine(true);
        captured=false;heldObject.gameObject.SetActive(false);view.mag.localPosition=view.well.localPosition;
        Mechanism("seat",.9f,automatic?.89f:1.11f);
        float fill=(float)rounds/capacity;
        other.Pulse(.308f+.249f*fill,.036f+.029f*fill);primary.Pulse(.246f+.087f*fill);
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
                onCase?.Invoke(view.ejection.position,view.root.right,true,automatic);
            }
            locked=false;Feed();
            Mechanism("rack",.789f,automatic?.89f:1.076f);
            primary.Pulse(.423f,.048f);other.Pulse(.253f,.042f);
        } else Mechanism("latch",.45f,1.08f);
        if(pulling)held=Hold.Free;
        charge=maxPull=0;
    }
    void Grip(){
        var v=view;
        Vector3 hand=other.pose.position;
        float d=Vector3.Distance(v.pull.position,hand);
        float off=Vector3.Distance(v.rest.position,hand);
        float b=Vector3.Distance(v.baseplate.position,hand);
        var rel=v.root.InverseTransformPoint(hand);
        int slot=Slot(hand,true);
        bool onTop=rel.y>(automatic?.067f:.038f)&&rel.z<(automatic?.067f:.084f);
        if(d<.155f&&onTop&&d<=(slot<0?1:Vector3.Distance(hand,actor.slots[slot].position)+.012f)){
            held=Hold.Slide;startHand=rel;maxPull=0;
            Mechanism("latch",.33f,.93f);other.Pulse(.21f);
        } else if(seated&&b<.118f&&rel.y<-.046f&&(automatic||rel.y<-.083f||b+.011f<off)&&b<=(slot<0?1:Vector3.Distance(hand,actor.slots[slot].position))){
            held=Hold.Withdraw;startHand=rel;magPull=0;other.Pulse(.197f);
        } else if(slot>=0){
            int count=reserves[slot];reserves[slot]=0;ShowPouches();
            Carry(count,actor.slots[slot].position,actor.slots[slot].rotation);
            Mechanism("latch",.46f,1.155f);
        } else if(off<(automatic?.213f:.154f)){
            held=Hold.Guard;
            // A short seating detent, distinct from the longer magazine catch.
            other.Pulse(automatic?.283f:.216f,automatic?.027f:.021f);
        } else {
            for(int i=0;i<dropMax;i++){
                var obj=dropModel[weapon-1,i];
                if(obj.gameObject.activeSelf&&stack[weapon-1,i].count>0&&Vector3.Distance(hand,obj.position)<.154f&&CanTouch(hand,obj.position)&&CanTouch(driver.p.head,obj.position)){
                    Carry(stack[weapon-1,i].count,obj.position,obj.rotation);obj.gameObject.SetActive(false);break;
                }
            }
        }
    }
    void Mechanic(float dt,ref PlayerPose p,bool active){
        var v=view;var l=other;
        float side=leftHanded?-1:1;
        if(active&&driver.r.pressed1){
            if(held==Hold.Withdraw)Eject(true);
            else Eject();
        }
        if(active&&primary.clicked&&locked&&held==Hold.Free)ReleaseAction(true);
        if(active&&l.pinch&&held==Hold.Free)Grip();
        var rel=v.root.InverseTransformPoint(l.pose.position);
        if(pulling) {
            float current=Mathf.Clamp01((startHand.z-rel.z)/v.pullLength);
            if(current>.764f&&maxPull<=.764f)l.Pulse(.42f);
            maxPull=Mathf.Max(current,maxPull);charge=current;
            var hand=v.pull.position-v.root.forward*v.pullLength*current;
            p.left=hand+v.root.up*.013f-v.root.right*(side*.012f);
            p.leftRot=v.root.rotation*Quaternion.LookRotation(new Vector3(-side*.85f,0,.526f),new Vector3(side*.526f,.095f,.85f));
            if(!l.grab||Vector3.Distance(rel,startHand)>.34f)ReleaseAction();
        } else if(held==Hold.Withdraw){
            magPull=Mathf.Clamp(Vector3.Dot(rel-startHand,v.withdraw),0,v.removeLength);
            v.mag.localPosition=v.well.localPosition+magPull*v.withdraw;
            p.left=v.baseplate.position-v.root.right*(side*.005f);
            p.leftRot=v.root.rotation;
            if(magPull>v.removeLength*.702f)Eject(true);
            else if(!l.grab){held=Hold.Free;v.mag.localPosition=v.well.localPosition;Mechanism("latch",.34f);}
        } else if(heldMag) {
            Transform mag=heldObject;
            var z=v.root.rotation;
            var inlet=v.well.localPosition+v.withdraw*v.removeLength;
            var offset=MagOffset(leftHanded);
            var heldPos=l.pose.position+l.pose.rotation*offset;
            var looseLocal=v.root.InverseTransformPoint(heldPos);
            var travel=looseLocal-v.well.localPosition;
            float along=Vector3.Dot(travel,v.withdraw);
            float radial=(travel-v.withdraw*along).magnitude;
            float up=Vector3.Dot(l.pose.rotation*Y,z*Y);
            float forward=Vector3.Dot(l.pose.rotation*Z,z*Z);
            // Chamfer at the opening. A sideways magazine or one teleported
            // directly into the receiver can't latch. Keep both wrists free.
            bool aligned=up>.54f&&forward>.23f;
            float mouth=automatic?.061f:.052f;
            float guide=aligned&&!seated?Mathf.InverseLerp(.153f,.052f,Vector3.Distance(inlet,looseLocal)):0;
            var targetRot=Quaternion.Slerp(l.pose.rotation,z,guide*.79f);
            if(!seated&&!captured&&aligned&&radial<mouth&&along<v.removeLength+.058f&&along>v.removeLength*.475f){
                captured=true;insertionStart=along;
                magTravel=Mathf.Clamp(along,.058f,v.removeLength);
                l.Pulse(.156f,.028f);Mechanism("latch",.241f,automatic?1.37f:1.52f);
            }
            if(captured){
                if(radial>mouth+.046f||along>v.removeLength+.091f||up<.13f||forward<-.33f){
                    captured=false;l.Pulse(.09f,.031f);
                }else{
                    float end=automatic?.033f:.039f;
                    magTravel=Mathf.MoveTowards(magTravel,Mathf.Clamp(along-end,0,v.removeLength),dt*1.97f);
                    heldPos=v.well.position+z*v.withdraw*magTravel;
                    targetRot=z;
                    if(magTravel<.015f&&insertionStart-along>.026f&&radial<mouth+.017f){
                        Seat();return;
                    }
                }
            }
            float ease=Damp(captured?88:56,dt);
            mag.SetPositionAndRotation(Vector3.Lerp(mag.position,heldPos,ease),Quaternion.Slerp(mag.rotation,targetRot,ease));
            // The support hand and the replicated pose wrap the visible box.
            p.left=mag.position-mag.rotation*offset;p.leftRot=mag.rotation;
            // Warn before the operator releases an empty magazine. It drops
            // to the floor instead of silently turning into a spare.
            if(heldCount==0){
                bool rejected=Slot(l.pose.position,false)>=0;
                if(rejected&&!rejectedEmpty){l.Pulse(.396f,.083f);Mechanism("empty",.32f,.756f);}
                rejectedEmpty=rejected;
            }
            if(!l.grab)ReleaseSpare();
        } else if(supporting){
            p.left=automatic?v.rest.position-v.root.up*.012f-v.root.right*(.004f*side):v.rest.position-v.root.right*(.026f*side)-v.root.up*.019f;
            p.leftRot=v.root.rotation*(automatic?Quaternion.LookRotation(new Vector3(side*.91f,0,.414f),new Vector3(-side*.414f,.115f,.91f)):Quaternion.Euler(9,side*15,side*21));
            if(!l.grab||Vector3.Distance(v.rest.position,l.pose.position)>(automatic?.33f:.244f))held=Hold.Free;
        }
    }
    void Shot(){
        if(!chamber||locked||pulling||held==Hold.Withdraw){
            if(primary.tap){Mechanism("empty",.71f);primary.Pulse(.093f);}
            return;
        }
        cd=automatic?.104f:.149f;shotId++;slideCycle=1;
        chamber=false;Feed();
        recoilV+=(automatic?92:191)*(supporting?.58f:1);
        jiggle=UnityEngine.Random.Range(-1f,1f);bump=automatic?.022f:.029f;
        primary.Pulse(automatic?.758f:.897f,.066f);if(supporting)other.Pulse(.312f);
        sound?.UI(automatic?"carbine":"pistol",automatic?.689f:.926f,UnityEngine.Random.Range(.933f,1.055f));
        onCase?.Invoke(view.ejection.position,view.root.right,false,automatic);
        onShot?.Invoke(view.muzzle.position,view.root.forward,weapon);
    }
}
}

