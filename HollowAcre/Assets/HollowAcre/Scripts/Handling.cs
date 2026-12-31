using UnityEngine;
using HollowAcre.Net;
using static HollowAcre.Art;

namespace HollowAcre {
public sealed partial class Sidearm {
    enum CarryState { Belt, Hand, Loose }
    CarryState state;
    readonly PhysicalGear[] physics=new PhysicalGear[2];
    readonly GunView[] rack=new GunView[2];
    // One bench allocation per operator, with ammo conserved across physical swaps.
    sealed class Loan {
        public int count;
        public bool occupied,chamber,seated,locked;
        public readonly int[] spares=new int[3];
    }
    readonly Loan[] storage=new Loan[2];
    Transform StoragePoint(int i)=>storage[i].occupied&&physics[i].free?guns[i].root:rack[i].root;
    void ReturnLoan(){
        if(weapon==0)return;
        int id=weapon-1;var item=storage[id];
        item.occupied=true;item.chamber=chamber;item.seated=seated;
        item.locked=locked;item.count=rounds;
        for(int j=0;j<3;j++)item.spares[j]=reserves[j];
        if(!onGround){
            rig.Secure();view.m.Show(false);
            var copy=rack[id];
            copy.m.Show(true);
            copy.Render(copy.root.position,copy.root.rotation,0,locked?1:0,0,seated,rounds!=0,driver.p.head);
        }
        loose[id].gameObject.SetActive(false);
    }
    void SelectLoan(int id){
        var pose=StoragePoint(id-1);
        var position=pose.position;var rotation=pose.rotation;
        ReturnLoan();
        weapon=id;var item=storage[id-1];
        seated=!item.occupied||item.seated;
        chamber=!item.occupied||item.chamber;
        locked=item.occupied&&item.locked;
        rounds=item.occupied?item.count:capacity-1;
        for(int k=0;k<3;k++)reserves[k]=item.occupied?item.spares[k]:capacity;
        item.occupied=false;
        rig.Secure();
        rack[id-1].m.Show(false);view.m.Show(true);
        view.mag.localPosition=view.well.localPosition;
        view.root.SetPositionAndRotation(position,rotation);rig.AttachedMagazine(seated);
        manual=recoil=cd=slideCycle=charge=recoilV=bump=maxPull=magPull=0;
        cursor=0;captured=false;heldCount=0;held=Hold.Free;
        ShowPouches();
    }
    public PhysicalGear rig=>weapon==0?null:physics[weapon-1];
    public bool inHand=>weapon!=0&&state==CarryState.Hand;
    public bool onGround=>weapon!=0&&state==CarryState.Loose;
    public bool atBelt=>weapon!=0&&state==CarryState.Belt;
    public bool blocked=>inHand&&rig.blocked;
    public bool leftHanded {get;private set;}
    public bool inReach {get;private set;}
    public bool holsterReady {get;private set;}
    Vector3 priorOther,otherSpeed;
    int nearHand=-1;
    float lost,readyTime,deadTrigger,grace;
    readonly HandDock leftDock=new HandDock(),rightDock=new HandDock();
    // Ease the constraint in grip space. The tracked palm keeps following its
    // controller throughout, even as the fingers settle on the grip or slide.
    sealed class HandDock {
        int last;
        bool blending;
        float age;
        Vector3 delta,prior;
        Quaternion turn=Quaternion.identity,from=Quaternion.identity;
        public void Reset(){last=0;delta=prior=Vector3.zero;turn=from=Quaternion.identity;blending=false;}
        public void Resolve(Palm controller,ref Vector3 point,ref Quaternion rot,int action,float dt){
            if(!controller.tracked){Reset();return;}
            if(action==last&&action==0&&!blending)return;
            var basis=controller.pose;
            var undo=Quaternion.Inverse(basis.rotation);
            var offset=undo*(point-basis.position);var desired=undo*rot;
            if(last!=action){
                // Primary wrist is rigid on the weapon. The magazine is already
                // interpolated as one piece with the hand by the insertion guide.
                blending=action!=1&&action!=2&&(last!=1||delta.sqrMagnitude>.0039f);
                age=0;prior=delta;from=turn;last=action;
            }
            if(blending){
                age+=dt;
                float u=Kinetics.Ease(age/(action==0?.097f:.078f));
                delta=Vector3.Lerp(prior,offset,u);turn=Quaternion.Slerp(from,desired,u);
                point=basis.position+basis.rotation*delta;rot=basis.rotation*turn;
                blending=u<1;
            } else {delta=offset;turn=desired;}
        }
    }
    void RestoreTrackedHands(ref PlayerPose p,float dt){
        int main=inHand?1:0;
        int mode=!inHand||!handling?0:heldMag?2:supporting?3:pulling?4:5;
        leftDock.Resolve(driver.l,ref p.left,ref p.leftRot,leftHanded?main:mode,dt);
        rightDock.Resolve(driver.r,ref p.right,ref p.rightRot,leftHanded?mode:main,dt);
    }
    Transform shadow;
    public Vector3 hip=>actor.holster;
    public Vector3 handle=>weapon==0?hip:atBelt?hip:view.root.position;
    public void InstallBench(Transform armory){
        for(int i=0;i<2;i++){
            rack[i]=new GunView(i+1,armory);rack[i].SetOnStand(i);
        }
        shadow=SoftShadow(droppedRoot,.4f,.19f);
        shadow.gameObject.SetActive(false);
    }
    public static bool CanTouch(Vector3 a,Vector3 b){
        return !Physics.Linecast(a,b,Walls,QueryTriggerInteraction.Ignore);
    }
    void PlaceBelt(){
        var heading=Quaternion.Euler(0,actor.chestYaw,0);
        float low=automatic?Mathf.InverseLerp(.618f,.245f,hip.y):0;
        // Let the sling tip outward over the leg during a deep crouch.
        float maxPitch=Mathf.Asin(Mathf.Clamp01((hip.y-.021f)/.536f))*Mathf.Rad2Deg+5;
        var rot=heading*Quaternion.Euler(automatic?Mathf.Min(73-52*low,maxPitch):79,automatic?13+26*low:2,automatic?13:6);
        view.root.SetPositionAndRotation(hip,rot);
    }
    void Draw(bool left,bool direct=false){
        leftHanded=left;state=CarryState.Hand;
        rig.Secure();rig.AttachedMagazine(seated);
        held=Hold.Free;holsterReady=inReach=false;
        priorOther=other.pose.position;otherSpeed=Vector3.zero;
        lost=readyTime=0;grace=direct?0:.08f;
        ignore=true;deadTrigger=.087f;
        Mechanism("take",.63f,automatic?.86f:1.048f);
        primary.Pulse(.31f,.05f);
        if(direct)view.root.SetPositionAndRotation(primary.pose.position,primary.pose.rotation);
    }
    #if ACRE_QA
    public void DrawForReel(){Draw(false,true);}
    #endif
    public void Recall(){
        if(weapon==0)return;
        CancelGrip();rig.Secure();state=CarryState.Belt;
        holsterReady=inReach=false;ignore=true;
        charge=maxPull=manual=slideCycle=recoil=recoilV=bump=0;
        PlaceBelt();
        Mechanism("holster",.62f,automatic?.896f:1.08f);
        primary.Pulse(.27f,.043f);
    }
    public void PracticeReset(){
        if(weapon==0)return;
        CancelGrip();
        rounds=capacity-1;chamber=seated=true;locked=false;ignore=true;
        for(int j=0;j<dropMax;j++)dropModel[weapon-1,j].gameObject.SetActive(false);
        cursor=0;
        rig.AttachedMagazine(true);Resupply();
        if(onGround)Recall();
    }
    void DropWeapon(bool gentle=false){
        CancelGrip();
        state=CarryState.Loose;rig.LetGo(gentle);
        holsterReady=inReach=false;ignore=true;
        primary.Pulse(.13f,.029f);
    }
    // At the supply bench each operator has one assigned firearm. Switching returns
    // the old one to its cradle. A menu selection issues it to the right hip.
    public int Bench(out int hand){
        hand=-1;if(inHand)return 0;
        float best=.165f;
        int pick=0;
        for(int j=0;j<2;j++){
            if(weapon==j+1||rack[j]==null)continue;
            var pos=StoragePoint(j).position;
            for(int k=0;k<2;k++){
                var user=k==0?driver.l:driver.r;
                if(!user.tracked)continue;
                float dist=Vector3.Distance(pos,user.pose.position);
                if(onGround&&Vector3.Distance(user.pose.position,handle)<dist)continue;
                if(dist>best||!CanTouch(user.pose.position,pos)||!CanTouch(driver.p.head,pos))continue;
                best=dist;hand=k;pick=j+1;
            }
        }
        return pick;
    }
    public bool TakeFromBench(int id,int side){
        if(id<=0||Bench(out int actual)!=id||side!=actual)return false;
        var input=side==0?driver.l:driver.r;
        if(!input.pinch)return false;
        SelectLoan(id);
        Draw(side==0);
        return true;
    }
    void Touch(float dt,bool active,ref PlayerPose p,bool suspended){
        if(inHand){
            bool down=(p.flags&Suit.Down)!=0;
            if(down){DropWeapon(true);return;}
            if(!primary.tracked||!driver.live&&!driver.simulated){
                lost+=dt;ignore=true;
                if(lost>.162f)Recall();
                return;
            }
            lost=0;
            if(suspended){
                if(handling)CancelGrip();
                if(!primary.grab)Recall();
                ignore=true;return;
            }
            readyTime+=dt;
            float beltDistance=Vector3.Distance(primary.pose.position,hip);
            bool near=beltDistance<(holsterReady?.202f:.157f);
            if(near&&!holsterReady&&readyTime>.18f)primary.Pulse(.14f,.027f);
            holsterReady=near;
            if(!primary.grab){
                bool pass=!other.reserved&&other.tracked&&other.grab&&(held==Hold.Free||held==Hold.Guard)&&
                    Vector3.Distance(other.pose.position,view.root.position)<.135f;
                if(pass){
                    CancelGrip();Draw(!leftHanded);
                } else if(holsterReady)Recall();
                else DropWeapon();
            }
            return;
        }
        if(atBelt)PlaceBelt();
        if(onGround&&(view.root.position.y<-.65f||view.root.position.sqrMagnitude>15500)){
            Recall();return;
        }
        if(!active||suspended){nearHand=-1;inReach=false;return;}
        int hover=-1;float closest=atBelt?.189f:.159f;
        for(int i=0;i<2;i++){
            var hand=i==0?driver.l:driver.r;
            if(!hand.tracked||hand.reserved)continue;
            var pt=hand.pose.position;
            float d=Vector3.Distance(pt,handle);
            if(onGround){
                // The fore-end can be reached when the grip faces the floor.
                var local=view.root.InverseTransformPoint(pt);
                var barrel=new Vector3(0,automatic?.068f:.047f,Mathf.Clamp(local.z,-.034f,automatic?.275f:.103f));
                d=Mathf.Min(d,(local-barrel).magnitude+.029f);
            }
            if(d>closest||!CanTouch(pt,handle)||(onGround&&!CanTouch(p.head,handle)))continue;
            hover=i;closest=d;
            if(hand.pinch){Draw(i==0);nearHand=-1;return;}
        }
        inReach=hover>=0;
        if(hover>=0&&nearHand!=hover)(hover==0?driver.l:driver.r).Pulse(.125f,.026f);
        nearHand=hover;
    }
    void PositionHands(float dt,ref PlayerPose p,bool active,bool suspended){
        var v=view;
        if(!inHand||suspended||!primary.tracked){
            if(held!=Hold.Free)CancelGrip();
            if(atBelt)PlaceBelt();
            if(!inHand||!primary.tracked)return;
        }
        var hand=primary;var off=other;
        if(off.tracked){
            var vel=dt>.00001f?(off.pose.position-priorOther)/dt:Vector3.zero;
            otherSpeed=Vector3.Lerp(otherSpeed,Vector3.ClampMagnitude(vel,5.2f),Damp(26,dt));
            priorOther=off.pose.position;
        }else otherSpeed=Vector3.zero;
        var grip=hand.pose.rotation;
        if(supporting&&automatic){
            Vector3 direction=off.pose.position-hand.pose.position-grip*Y*.057f;
            if(direction.sqrMagnitude>.015f&&Vector3.Dot(direction.normalized,grip*Z)>.09f)
                grip=Quaternion.Slerp(grip,Quaternion.LookRotation(direction,grip*Y),.9f);
        }
        float swing=automatic&&!supporting?1.38f:0;
        var q=grip*Quaternion.Euler(swing-recoil,jiggle*recoil*.21f,jiggle*recoil*.189f);
        var goal=hand.pose.position-q*Z*bump;
        rig.Follow(new Pose(goal,q),p.head,p.headRot,dt,supporting,handling&&!supporting);
        if(rig.impact>.095f){
            hand.Pulse(.12f+.36f*rig.impact,.049f);
            sound?.Play("knock",v.root.position,.1f+.32f*rig.impact,automatic?.66f:.882f,8);
        }
        if(leftHanded){p.left=v.root.position;p.leftRot=v.root.rotation;}
        else {p.right=v.root.position;p.rightRot=v.root.rotation;}
        if(suspended||!active||!off.tracked||off.reserved){
            if(held!=Hold.Free)CancelGrip();
            // A working primary hand can still fire or release the magazine on its own.
            if(active&&!suspended&&driver.r.pressed1)Eject();
        } else if(leftHanded){
            var swap=p;
            swap.left=p.right;swap.leftRot=p.rightRot;
            Mechanic(dt,ref swap,true);
            p.right=swap.left;p.rightRot=swap.leftRot;
        }else Mechanic(dt,ref p,true);
    }
    void GroundShadow(){
        if(!shadow)return;
        if(!onGround){if(shadow.gameObject.activeSelf)shadow.gameObject.SetActive(false);return;}
        var t=view.root;
        var top=t.TransformPoint(0,.07f,automatic?.108f:.034f)+Y*.173f;
        if(!Physics.Raycast(top,-Y,out var hit,.548f,Walls|(1<<10),QueryTriggerInteraction.Ignore)||hit.normal.y<.54f){
            shadow.gameObject.SetActive(false);return;
        }
        if(!shadow.gameObject.activeSelf)shadow.gameObject.SetActive(true);
        var flat=Flat(t.forward);
        var basePoint=hit.point;
        if(basePoint.z> -50&&Mathf.Abs(basePoint.y)<.05f)basePoint.y=Yard.Grade(basePoint.x,basePoint.z);
        shadow.SetPositionAndRotation(basePoint+Y*.008f,Quaternion.Euler(90,
            Mathf.Atan2(flat.x,flat.z)*Mathf.Rad2Deg,0));
        shadow.localScale=new Vector3(automatic?.284f:.173f,automatic?.941f:.294f,1);
    }
    public void Tick(float dt,ref PlayerPose p,bool active,bool stow=false,bool inhibitFire=false){
        p.gun=weapon;p.shots=shotId;
        p.flags&=~(Suit.SeatedMag|Suit.Charged|Suit.Support|Suit.Held|Suit.Racking|Suit.Lock|Suit.Stowed|Suit.LeftMain|Suit.Loose|Suit.Withdraw);
        Gravity(dt);
        // Only the two static issue pieces use distance meshes. A pickup
        // always activates the separate, full-detail model on the physics rig.
        if(p.head.z< -50f){
            for(int i=0;i<2;i++){
                var vDisplay=rack[i];
                if(vDisplay!=null&&vDisplay.root.gameObject.activeInHierarchy)
                    vDisplay.Detail(Vector3.Distance(vDisplay.root.position,p.head));
            }
        }
        if(weapon==0){
            p.gunPos=p.right;p.gunRot=p.rightRot;p.pitch=0;p.mags=p.ammo=0;
            GroundShadow();return;
        }
        var v=view;
        cd=Mathf.Max(0,cd-dt);grace=Mathf.Max(0,grace-dt);deadTrigger-=dt;
        bump=Mathf.Lerp(bump,0,Damp(24,dt));
        int frames=Mathf.Max(1,Mathf.CeilToInt(dt*144));
        float sub=dt/frames;
        for(int t=0;t<frames;t++){recoilV-=recoil*823f*sub;recoilV*=Mathf.Exp(-18f*sub);recoil+=recoilV*sub;}
        Touch(dt,active,ref p,stow);
        PositionHands(dt,ref p,active,stow);
        RestoreTrackedHands(ref p,dt);
        GroundShadow();
        bool live=inHand&&primary.tracked&&primary.grab&&!stow&&active;
        if(!primary.fire&&live)ignore=false;
        if(inhibitFire||stow||!inHand||!primary.tracked)ignore=true;
        slideCycle=Mathf.Max(0,slideCycle-dt*12.91f);
        manual=Mathf.MoveTowards(manual,charge,dt*24);
        bool pullTrigger=automatic?primary.fire:primary.tap;
        if(live&&!ignore&&cd<=0&&deadTrigger<=0&&grace<=0&&pullTrigger&&
            (!blocked||Vector3.Distance(v.root.position,primary.pose.position)<.039f))Shot();
        if(seated)v.DisplayLoad(rounds);
        if(!onGround)v.Render(v.root.position,v.root.rotation,live?primary.trigger:0,locked?1:slideCycle,manual,seated,rounds>0,p.head);
        else if(!rig.body.IsSleeping())v.Render(v.root.position,v.root.rotation,0,locked?1:slideCycle,manual,seated,rounds>0,p.head,false);
        p.gunPos=v.root.position;p.gunRot=v.root.rotation;p.ammo=loaded;p.shots=shotId;
        p.mags=(reserves[0]>0?1:0)|(reserves[1]>0?2:0)|(reserves[2]>0?4:0);
        p.flags|=(seated?Suit.SeatedMag:0)|(chamber?Suit.Charged:0)|(supporting?Suit.Support:0)|(heldMag?Suit.Held:0)
            |(pulling?Suit.Racking:0)|(locked?Suit.Lock:0)|(!inHand?Suit.Stowed:0)|(onGround?Suit.Loose:0)
            |(leftHanded?Suit.LeftMain:0)|(held==Hold.Withdraw?Suit.Withdraw:0);
        p.pitch=held==Hold.Withdraw?magPull/v.removeLength:manual;
    }
}
}
