using System;
using UnityEngine;
using HollowAcre.Net;
using static HollowAcre.Art;
using static UnityEngine.Mathf;

namespace HollowAcre {
public enum Phase { Station, Briefing, Field, Success, Failure }
[Serializable]
public sealed class Clutch {
    public bool live;
    public Vector3 spot;
    public float left,frost;
    public int source=-1,strain;
}
[Serializable]
public sealed partial class Mission {
    public Phase phase;
    public int run,ice,lure,loss,present;
    public float time,gate,extraction,noiseUntil;
    public Vector3 noise;
    public bool trapped,blackout,deep;
    public int fixtures;
    public Vector3[] evac=new Vector3[2];
    public int aided,boarded;
    // A running station can be vented deliberately. The time stamp travels
    // with the squad so its gauge, plume, pack response and cooldown agree.
    public const float VentLife=5.65f,PressureCycle=24f;
    public float[] ventAt={-60,-60},ventHold=new float[2],lineReady=new float[2];
    public int vents,downMask,securedEggs,escapedEggs;
    public float[] quietUntil=new float[2],guideReady=new float[2],guideHold=new float[2];
    public int[] givingOrder={-1,-1};
    public bool Following(int j)=>(aided&(1<<j))!=0&&(boarded&(1<<j))==0;
    public bool Waiting(int j)=>Following(j)&&quietUntil[j]>time;
    public bool CanGuide(int j)=>deep&&Following(j)&&time>=guideReady[j]&&Art.GroundDistance(evac[j],LowWater.Exit)>4.52f;
    public float lastGunfire=-99;
    public bool CanVent(int k)=>deep&&k>=0&&k<2&&Cold(k)&&boarded!=3&&time>=lineReady[k];
    public bool Venting(int k)=>deep&&Cold(k)&&time>=ventAt[k]&&time-ventAt[k]<VentLife;
    public float[] firstAid=new float[2];
    public int[] escort={-1,-1},towing={-1,-1,-1,-1};
    public Vector3[] prone=new Vector3[4];
    public int proneMask;
    public const float AdultLife=480f,BroodLife=155f;
    public bool AdultDown=>!deep&&beings[0].state==BehaviourState.Falling;
    public int pumps=>ice&3;
    public string Title=>deep?"LOW WATER":"HOLLOW ACRE";
    public string Case=>deep?"SCP-098":"SCP-3199";
    public string BriefKey=>deep?"ha-briefed-098":"ha-briefed";
    public bool Anchored(int i)=>(proneMask&(1<<i))!=0;
    public bool Towed(int i)=>Anchored(i)&&towing[i]>=0;
    public Vector3 DownAt(int i,PlayerPose[] team)=>Anchored(i)?prone[i]:team[i].root;
    // The emergency generator has enough capacity for just one compressor.
    public int powered=-1;
    public float[] chill=new float[3],health={100,100,100,100},bleed=new float[4],rescue=new float[4],protect=new float[4];
    public float[] ammoWait=new float[4],packing=new float[4];
    public int[] singleFill=new int[4];
    public int[] fills=new int[4],kills=new int[4],fired=new int[4],saved=new int[4];
    public Creature[] beings={new Creature(),new Creature(),new Creature(),new Creature()};
    public Clutch[] eggs={new Clutch(),new Clutch(),new Clutch()};
    public float rate,spawnTime,searchAt,alert,panic,patience,barrier,chargeAfter;
    public int wander,stuns,claws;
    public float staggerLife,staggerAfter;
    public Vector3 breakGoal;
    public const float BriefLength=41.45f;
    public int Frozen=>((ice&1)!=0?1:0)+((ice&2)!=0?1:0)+((ice&4)!=0?1:0);
    public bool Complete=>phase==Phase.Success||phase==Phase.Failure;
    public bool Field=>phase==Phase.Field||Complete;
    public bool Inside=>InsidePen(beings[0].pos,.67f);
    public static bool InsidePen(Vector3 point,float inset=0) => Mathf.Abs(point.x)<3.49f-inset&&point.z>3.02f+inset&&point.z<10.54f-inset;
    public bool Here(int id)=>id>=0&&id<4&&(present&(1<<id))!=0;
    public int Count=>Bits(present);
    public static int Bits(int mask)=>((mask&1)!=0?1:0)+((mask&2)!=0?1:0)+((mask&4)!=0?1:0)+((mask&8)!=0?1:0);
    public bool Cold(int i)=>(ice&(1<<i))!=0;
    public void BeginField(){
        phase=Phase.Field;time=0;tape=FieldArchive.Choose(deep);spawnTime=21;searchAt=15;patience=20;
        if(deep){
            for(int i=0;i<2;i++)evac[i]=LowWater.Workers[i];
            SurgeonPack.Begin(this);return;
        }
        // The first patrol can take either side of the pen. Its direction is
        // shared by the squad and doesn't depend on a hidden operator's route.
        wander=run%2==0?0:5;
        if(blackout){spawnTime=8.1f;searchAt=10.31f;patience=9.3f;}
        var adult=beings[0];adult.pos=new Vector3(1.217f,0,19.4f);adult.yaw=186;
        adult.gaze=Plan.Arrival+Vector3.up*1.524f;adult.hp=AdultLife;
        adult.Enter(BehaviourState.Listen);
    }
    public static Vector3 Spawn(int id,bool field){
        Vector3 p=field?Plan.Arrival:Plan.Base;
        return p+new Vector3(id==1?1.15f:id==2?-1.053f:id==3?2.29f:0,0,id%2==1?.39f:0);
    }
    public static string Format(float t)=>((int)t/60).ToString("00")+":"+((int)t%60).ToString("00");
    public string Objective {
        get{
            if(Complete)return phase==Phase.Success?(deep?"EVACUATION COMPLETE":"CONTAINMENT SECURE"):loss==1?"OPERATOR LOST":"SQUAD DOWN";
            if(phase==Phase.Briefing)return "LISTEN TO THE OFFICER";
            if(phase==Phase.Station)return "PREPARE FOR DEPLOYMENT";
            if(deep){
                if(pumps!=3)return "START THE PUMPS     "+Frozen+" / 2";
                if(aided!=3)return "TREAT THE WORKERS     "+Bits(aided)+" / 2";
                if(boarded!=3)return "ESCORT TO LIFT     "+Bits(boarded)+" / 2";
                return "STEP INTO THE LIFT";
            }
            if(ice!=7)return "FREEZE THE NESTS     "+Frozen+" / 3";
            if(AdultDown)return trapped?"REGROUP AT THE TRUCK":"TAG THE ADULT'S REMAINS";
            if(lure==0)return "START THE LURE AT THE PEN";
            if(!trapped)return Inside?"CLOSE THE GATE NOW":"DRAW IT INSIDE THE PEN";
            return "REGROUP AT THE TRUCK";
        }
    }
}
[Serializable]
public struct Command {
    public int target,serial;
    public Vector3 pos,dir;
    public int gun;
}
public static class Tasks {
    // Targets 0..2 cryo, 3 pen, 4 recovery, 5..8 supplies, 9..12 rescue, 13..15 loose eggs.
    public static Vector3 Spot(int k,Mission w,PlayerPose[] team){
        if(k<0||k>=16)return Vector3.up*100;
        if(w.deep){
            if(k<2)return LowWater.Pumps[k];
            if(k<4)return w.evac[k-2]+Vector3.up*(w.Following(k-2)?1.262f:.851f);
            if(k==4)return LowWater.Exit;
            if(k<9)return LowWater.Ammo[k-5];
        }
        if(k<3)return Plan.Stations[k]+Vector3.up*.248f;
        if(k==3)return w.AdultDown?w.beings[0].pos+Vector3.up*.583f:Plan.Switch;
        if(k==4)return Plan.Truck;
        if(k<9)return Plan.Ammo[k-5];
        if(k<13)return w.DownAt(k-9,team)+Vector3.up*.79f;
        return w.eggs[k-13].spot+Vector3.up*.189f;
    }
    public static bool Available(int k,Mission w,int id){
        if(k<0||k>=16||w.phase!=Phase.Field||w.health[id]<=0)return false;
        if(w.deep){
            if(k<2)return !w.Cold(k)||w.CanVent(k);
            if(k<4)return w.pumps==3&&((w.aided&(1<<(k-2)))==0||w.CanGuide(k-2));
            if(k==4)return w.boarded==3;
            if(k>=13)return false;
        }
        if(k<3)return !w.Cold(k);
        if(k==3)return w.ice==7&&!w.trapped&&(!w.AdultDown||w.beings[0].age>.83f);
        if(k==4)return w.trapped;
        if(k<9)return w.ammoWait[id]<=0;
        if(k<13)return k-9!=id&&w.Here(k-9)&&w.health[k-9]<=0;
        return w.eggs[k-13].live;
    }
    public static bool Reach(Vector3 spot,in PlayerPose player,int k,float slack=0){
        float reach=k==4?2.48f:k>=9&&k<13?1.84f:1.58f;
        if(GroundDistance(spot,player.root)>reach+slack)return false;
        Vector3 h=player.head;
        if(h.y<.21f)h=player.root+Vector3.up*1.52f;
        Vector3 d=spot-h;
        return d.sqrMagnitude<.19f||!Physics.Raycast(h,d.normalized,Max(0,d.magnitude-.534f),Walls,QueryTriggerInteraction.Ignore);
    }
    public static float Fraction(int k,Mission w){
        if(k<0)return 0;
        if(w.deep&&k<2&&w.Cold(k))return w.ventHold[k];
        if(w.deep&&k>=2&&k<4)return w.Following(k-2)?w.guideHold[k-2]:w.firstAid[k-2];
        if(k<3)return w.chill[k];
        if(k==3)return w.gate;
        if(k==4)return w.extraction;
        if(k<9)return 0;
        if(k<13)return w.rescue[k-9];
        return w.eggs[k-13].frost;
    }
    public static string Prompt(int k,Mission w,int n){
        if(k<0)return "";
        if(w.deep){
            if(k<2&&w.Cold(k))return "HOLD X   /   VENT PRESSURE";
            if(k<2)return k==0?"HOLD X   /   START WEST PUMP":"HOLD X   /   START EAST PUMP";
            if(k<4&&w.Following(k-2)){
                string name=k==2?"VOSS":"HALE";
                return "HOLD X   /   "+name+(w.Waiting(k-2)||w.escort[k-2]!=n?"   FOLLOW ME":"   WAIT HERE");
            }
            if(k<4)return k==2?"HOLD X   /   TREAT VOSS":"HOLD X   /   TREAT HALE";
            if(k==4)return n==w.Count?"HOLD X   /   RAISE LIFT":"INSIDE LIFT    "+n+" / "+w.Count;
        }
        if(k<3){
            if(w.blackout&&w.powered>=0&&w.powered<3&&w.powered!=k)return "POWER IN USE    /    "+Plan.Names[w.powered];
            return "HOLD X   /   FREEZE "+Plan.Names[k];
        }
        if(k==3&&w.AdultDown)return "HOLD X   /   TAG REMAINS";
        if(k==3)return w.lure==0?"HOLD X   /   SOUND LURE":w.Inside?"HOLD X   /   CLOSE GATE":"WAIT FOR THE ADULT";
        if(k==4)return n==w.Count?"HOLD X   /   EXTRACT":"AT TRUCK    "+n+" / "+w.Count;
        if(k<9)return "X   /   RESUPPLY";
        if(k<13)return "HOLD X   /   REVIVE   0"+(k-8);
        return "HOLD X   /   FREEZE LOOSE EGG";
    }
    public static int Choose(Mission w,int id,PlayerPose[] team) {
        int slot=-1;float best=100;
        if(!w.Here(id)||w.phase!=Phase.Field)return slot;
        var p=team[id];
        for(int k=0;k<16;k++){
            if(!Available(k,w,id))continue;
            Vector3 point=Spot(k,w,team);
            float score=GroundDistance(point,p.root);
            if(score>2.6f||!Reach(point,p,k,k==3&&w.AdultDown?.83f:0))continue;
            // When a clutch and an isolator are within arm's reach, prefer
            // what is actually being inspected over the nearest floor point.
            var to=point-p.head;
            if(to.sqrMagnitude>.001f){
                float aim=Vector3.Dot(p.headRot*Vector3.forward,to.normalized);
                if(w.deep&&k>=2&&k<=3&&w.Following(k-2)){
                    // An escort beside a gun, starter, lift or dropped partner
                    // shouldn't become the target of an unrelated X press.
                    if(aim<.944f)continue;
                    score+=1.68f;
                }
                score-=1.12f*aim;
                if(k<4||k>=13)score-=.79f*InverseLerp(.928f,.996f,aim);
            }
            if(w.deep&&k<=1&&w.Cold(k))score+=.27f;
            if(k==3&&w.AdultDown)score-=1.12f;
            if(k>=9&&k<13)score-=3;
            if(k==4)score-=2;
            if(k>=5&&k<9)score+=.31f;
            if(score<best){slot=k;best=score;}
        }
        return slot;
    }
    public static bool InsideLift(in PlayerPose p){
        // The moving grille occupies -18.91 .. -18.65. A hand in its
        // travel must release the interlock even with both boots inside.
        if(Mathf.Abs(p.root.x)>2.412f||p.root.z< -22.54f||p.root.z> -19.26f)return false;
        if(p.head.z> -19.094f)return false;
        return HandSafe(p.left,p.head)&&HandSafe(p.right,p.head);
    }
    static bool HandSafe(Vector3 hand,Vector3 head){
        // Ignore an uninitialised or stale controller outside physical reach.
        return hand.z< -19.06f||(hand-head).sqrMagnitude>2.56f;
    }
    public static int Together(Mission w,PlayerPose[] players){
        int n=0;
        for(int i=0;i<4;i++)if(w.Here(i)&&w.health[i]>0){
            var p=players[i];
            if(w.deep?InsideLift(p):GroundDistance(Plan.Truck,p.root)<4.79f)n++;
        }
        return n;
    }
}
public partial class Simulation {
    public Mission state;
    public readonly PlayerPose[] team;
    RouteGrid grid;
    public void Map(RouteGrid map){grid=map;}
    readonly int[] action={-1,-1,-1,-1};
    readonly float[] expiry=new float[4];
    readonly float[] nextShot=new float[4];
    readonly int[] received=new int[4];
    readonly float[] pathTime=new float[4];
    readonly Vector3[] waypoint=new Vector3[4],intent=new Vector3[4],lastPos=new Vector3[4];
    readonly float[] pinned=new float[4];
    readonly Vector3[] footPosition=new Vector3[4],pace=new Vector3[4];
    readonly bool[] sampled=new bool[4];
    readonly float[] interval=new float[4];
    // The host keeps a last perceived position. A hidden player never supplies an
    // exact continuously moving target. Render clients consume the normal snapshots.
    Vector3 trail,trailVelocity;
    float heardUntil=-1,observedAt=-200,listenAgain,nextMuffled;
    bool onTrail;
    int investigation;
    readonly int[] claims=new int[16],worker=new int[16];
    public Simulation(RouteGrid map,PlayerPose[] list,Mission initial){
        grid=map;team=list;state=initial;
        if(initial.phase==Phase.Field&&(initial.beings[0].state==BehaviourState.Chase||
                initial.beings[0].state==BehaviourState.Investigate)){
            trail=Flat(initial.beings[0].gaze);onTrail=true;observedAt=initial.time-.25f;
            if(initial.beings[0].state==BehaviourState.Investigate)ResumeSearch(initial.beings[0]);
        }
    }
    public void Control(int i,int k){
        if(i<0||i>=4||!state.Here(i))return;
        if(action[i]!=k)state.packing[i]=0;
        action[i]=k;expiry[i]=state.time+.398f;
    }
    public void ResetSlot(int i){
        state.health[i]=100;state.rescue[i]=0;state.bleed[i]=0;state.ammoWait[i]=0;state.packing[i]=0;state.protect[i]=3;
        StopTow(i);
        action[i]=-1;nextShot[i]=0;received[i]=0;sampled[i]=false;pace[i]=Vector3.zero;
    }
    public void Tick(float dt){
        var w=state;
        if(w.phase==Phase.Station||w.Complete)return;
        w.time+=dt;
        if(w.phase==Phase.Briefing){
            if(w.time>=Mission.BriefLength)w.BeginField();
            return;
        }
        if(w.present==0)return;
        for(int i=0;i<4;i++){
            w.signals[i].Step(w,dt,i,team[i]);
            w.ammoWait[i]=Max(0,w.ammoWait[i]-dt);
            w.protect[i]=Max(0,w.protect[i]-dt);
        }
        BeaconTick(dt);
        TaskTick(dt);
        if(w.Complete)return;
        if(w.deep)surgeons.Step(w,team,grid,dt);
        else{
            EggTick(dt);
            ObserveSteps(dt);
            for(int i=0;i<w.beings.Length;i++)Enemy(i,dt);
        }
        for(int j=0;j<4;j++)if(w.Here(j)&&w.health[j]<=0)w.downMask|=1<<j;
        int up=0,lost=0;
        for(int i=0;i<4;i++)if(w.Here(i)){
            if(w.health[i]>0)up++;
            else if((w.bleed[i]-=dt)<=0)lost++;
        }
        if(up==0||lost>0){w.phase=Phase.Failure;w.loss=up==0?2:1;}
    }

    void TaskTick(float dt){
        Mission w=state;
        Array.Clear(claims,0,claims.Length);
        for(int id=0;id<4;id++){
            int k=action[id];
            bool single=k>=20&&k<24;
            if(single)k-=15; // 20..23 are the same four cases with a mag in hand.
            if(!w.Here(id)||w.time>expiry[id]||!Tasks.Available(k,w,id)){w.packing[id]=0;continue;}
            var point=Tasks.Spot(k,w,team);
            if(!Tasks.Reach(point,team[id],k,k==3&&w.AdultDown?1.013f:.183f)){w.packing[id]=0;continue;}
            if(single){
                var p=team[id];var hand=(p.flags&Suit.LeftMain)==0?p.left:p.right;
                if((p.flags&Suit.Held)==0||(hand-point).sqrMagnitude>.47f*.47f){w.packing[id]=0;continue;}
                w.packing[id]=Min(1,w.packing[id]+dt/.811f);
                if(w.packing[id]<1)continue;
                w.packing[id]=0;w.ammoWait[id]=4.72f;
                w.singleFill[id]=++w.fills[id];action[id]=-1;
                continue;
            }
            claims[k]++;worker[k]=id;
            if(k>=5&&k<9){
                w.fills[id]++;w.ammoWait[id]=14;
                w.health[id]=Min(100,w.health[id]+16);action[id]=-1;
                // The heavy lid carries. A louder, fresher gunshot still wins.
                if(w.deep){
                    if(w.noiseUntil<w.time+.395f){w.noise=Flat(point);w.noiseUntil=w.time+1.51f;}
                }else Noise(id,point,10.48f);
            }
        }
        Carry(dt);
        if(w.deep)PumpTasks(dt);else FarmTasks(dt);
        for(int i=0;i<4;i++)if(w.Here(i)&&w.health[i]<=0){
            if(claims[9+i]>0){
                w.rescue[i]=Min(1,w.rescue[i]+dt*.387f);
                if(w.rescue[i]>=1){
                    w.health[i]=62;w.protect[i]=4.72f;w.bleed[i]=w.rescue[i]=0;w.saved[worker[9+i]]++;StopTow(i);
                }
            }else w.rescue[i]=Max(0,w.rescue[i]-dt*.4f);
        }
        if((w.deep?w.boarded==3:w.trapped)){
            bool together=Tasks.Together(w,team)==w.Count;
            w.extraction=Clamp01(w.extraction+dt*(claims[4]>0&&together?.591f:-1));
            if(w.extraction>=1)w.phase=Phase.Success;
        }
    }
    void FarmTasks(float dt){
        var w=state;
        // A wound timer takes a free switch. In Blackout it still waits
        // behind a live operator. It cannot stack a second operator's bonus.
        if(w.Latched&&claims[w.TimedNest]==0)claims[w.TimedNest]=1;
        if(w.blackout){
            // A held switch keeps priority. Transfer only on release, disconnect, or a full freeze.
            if(w.powered<0||w.powered>2||claims[w.powered]==0||w.Cold(w.powered)){
                w.powered=-1;
                for(int j=0;j<3;j++)if(!w.Cold(j)&&claims[j]>0){w.powered=j;break;}
            }
        }
        for(int j=0;j<3;j++){
            if(w.Cold(j))continue;
            if(claims[j]>0&&(!w.blackout||w.powered==j)){
                w.chill[j]=Min(1,w.chill[j]+dt*(1+.36f*(claims[j]-1))/(w.blackout?5.42f:3.66f));
                w.noiseUntil=w.time+5;w.noise=Plan.Stations[j];
                if(w.chill[j]>=1){
                    w.ice|=1<<j;w.alert=Max(9,w.alert);w.panic=2.61f;
                    if(w.eggs[j].live&&w.eggs[j].source==j){w.eggs[j].live=false;w.securedEggs++;}
                    if(w.ice!=7 && w.time<w.spawnTime-5)w.spawnTime=w.time+5;
                }
            } else w.chill[j]=Max(0,w.chill[j]-dt*.158f);
        }
        if(!w.trapped&&w.ice==7){
            bool clear=true;
            for(int i=0;i<4;i++)if(w.Here(i)&&Mission.InsidePen(team[i].root,-.247f)){clear=false;break;}
            if(claims[3]>0&&(w.lure==0||w.Inside&&clear)){
                w.gate=Min(1,w.gate+dt/(w.AdultDown?1.41f:w.lure==0?.913f:.567f));
                if(w.gate>=1){
                    w.gate=0;
                    if(w.AdultDown){
                        // Tagging the body secures the evidence. Never call a
                        // dead specimen back to the pen or close an empty gate.
                        w.trapped=true;
                    }else if(w.lure==0){
                        w.lure=1;w.beings[0].Enter(BehaviourState.Lured);
                        w.barrier=0;pathTime[0]=0;
                    }else{
                        w.trapped=true;w.beings[0].Enter(BehaviourState.Contained);
                        w.beings[0].speed=0;w.beings[0].gaze=Plan.Switch;
                    }
                    for(int k=0;k<4;k++)if(action[k]==3)action[k]=-1;
                }
            } else w.gate=Max(0,w.gate-dt*2);
        }
        for(int i=0;i<3;i++)if(w.eggs[i].live){
            var c=w.eggs[i];
            c.frost=Clamp01(c.frost+dt*(claims[i+13]>0?1.247f:-.28f));
            if(c.frost>=1){c.live=false;w.securedEggs++;}
        }
    }
    void EggTick(float dt){
        var w=state;
        w.alert=Max(0,w.alert-dt);w.panic=Max(0,w.panic-dt);
        if(w.time>=w.spawnTime&&!w.trapped&&w.lure==0){
            for(int j=0;j<3;j++){
                int k=(j+w.run+w.Frozen)%3;
                if(w.Cold(k)||w.eggs[k].live||w.beings[k+1].state!=BehaviourState.Inactive)continue;
                var c=w.eggs[k];c.live=true;c.source=k;c.frost=0;
                int generation=w.run+k*3+w.Frozen+FloorToInt(w.time*.101f);
                c.strain=generation%3;c.spot=NestFloor(k,generation);
                c.left=w.blackout?7.2f:10.4f;break;
            }
            w.spawnTime=w.time+(w.blackout?Max(14,24-w.Count*2):Max(27,42-w.Count*3));
        }
        for(int i=0;i<3;i++){
            var c=w.eggs[i];if(!c.live)continue;
            c.left-=dt;
            if(c.left<=0){
                c.live=false;
                w.escapedEggs++;
                Hatching(i,c,w.beings[i+1]);
            }
        }
    }
    static float Intersect(Vector3 a,Vector3 normal,Vector3 point,float r){
        Vector3 d=point-a;
        float projection=Vector3.Dot(d,normal);
        float length=d.sqrMagnitude;
        if(length<=r*r)return 0;
        float arm=length-projection*projection;
        if(arm>r*r||projection<0)return float.MaxValue;
        return Max(0,projection-Sqrt(Max(0,r*r-arm)));
    }
    // Restrict the detailed test to the portion of the ray before cover.
    static bool NearSegment(Vector3 eye,Vector3 ray,float end,Vector3 center,float radius){
        var v=center-eye;
        float t=Clamp(Vector3.Dot(v,ray),0,end);
        return (v-ray*t).sqrMagnitude<=radius*radius;
    }
    // First intersection with a finite cylinder and both hemispherical caps.
    static float Capsule(Vector3 eye,Vector3 ray,Vector3 start,Vector3 end,float radius){
        Vector3 axis=end-start,m=eye-start;
        float length=axis.sqrMagnitude;
        if(length<.000001f)return Intersect(eye,ray,start,radius);
        float d=Vector3.Dot(axis,ray),p=Vector3.Dot(axis,m);
        float a=length-d*d,b=length*Vector3.Dot(ray,m)-p*d;
        float c=length*(m.sqrMagnitude-radius*radius)-p*p;
        if(c<=0&&p>=0&&p<=length)return 0;
        if(a>.000001f){
            float disc=b*b-a*c;
            if(disc<0)return float.MaxValue;
            float t=(-b-Sqrt(disc))/a;
            float y=p+t*d;
            if(t>=0&&y>=0&&y<=length)return t;
        }
        return Min(Intersect(eye,ray,start,radius),Intersect(eye,ray,end,radius));
    }
    static float TraceLimbs(Vector3 p,Vector3 ray,float size,LimbPose limb,float best){
        if(NearSegment(p,ray,best,limb.elbow,1.144f*size)){
            float upper=Capsule(p,ray,Vector3.Lerp(limb.shoulder,limb.elbow,.105f),limb.elbow,.105f*size);
            float lower=Capsule(p,ray,limb.elbow,limb.wrist,.083f*size);
            var tip=limb.wrist+limb.hand*(new Vector3(0,-.376f,.178f)*size);
            float hand=Capsule(p,ray,limb.wrist,tip,.078f*size);
            best=Min(best,Min(hand,Min(upper,lower)));
        }
        if(NearSegment(p,ray,best,limb.knee,.894f*size)){
            float thigh=Capsule(p,ray,limb.hip,limb.knee,.124f*size);
            float shin=Capsule(p,ray,limb.knee,limb.ankle,.079f*size);
            float feet=Capsule(p,ray,limb.ankle,limb.ankle+limb.foot*1.72f-Vector3.up*(.098f*size),.081f*size);
            best=Min(best,Min(feet,Min(thigh,shin)));
        }
        return best;
    }
    public static int Trace(Mission w,Vector3 origin,Vector3 direction,float distance,out bool head,out float hit){
        if(w.deep)return SurgeonPack.Trace(w,origin,direction,distance,out head,out hit);
        hit=distance;head=false;int id=-1;
        for(int j=0;j<4;j++){
            Creature c=w.beings[j];if(!c.Alive||c.state==BehaviourState.Contained)continue;
            float scale=j==0?1:.429f+.019f*j;
            if(!NearSegment(origin,direction,hit,c.pos+Vector3.up*(1.304f*scale),2.041f*scale))continue;
            var facing=Quaternion.Euler(0,c.yaw,0);
            var z=facing*Vector3.forward;
            Vector3 ctr=c.pos;
            bool fresh=c.sample.Fresh(c);
            var pose=fresh?c.sample:Specimen.EstimateHitPose(c,j,facing,scale);
            float h,best;
            // Two overlapping cranium volumes follow pitch and roll. Limb
            // capsules use the same endpoints that drove skinning this frame.
            if(fresh&&pose.limbs!=null){
                var left=pose.limbs[0];var right=pose.limbs[1];
                var axis=pose.look*(new Vector3(0,.073f,-.027f)*scale);
                h=Min(Intersect(origin,direction,pose.skull+axis,.196f*scale),
                    Intersect(origin,direction,pose.skull-axis,.172f*scale));
                var core=(left.hip+right.hip)*.5f+(Vector3.up*.091f+z*.139f)*scale;
                var ribs=pose.shoulder-Vector3.up*(.104f*scale);
                var span=(right.shoulder-left.shoulder)*.214f;
                float main=Intersect(origin,direction,core,.637f*scale);
                float upper=Capsule(origin,direction,ribs-span,ribs+span,.337f*scale);
                var nape=pose.skull-pose.shoulder;
                float neck=Capsule(origin,direction,pose.shoulder+nape*.306f,pose.shoulder+nape*.55f,.176f*scale);
                best=Min(Min(h,neck),Min(main,upper));
                best=TraceLimbs(origin,direction,scale,left,best);
                best=TraceLimbs(origin,direction,scale,right,best);
            }else{
                h=Intersect(origin,direction,pose.skull,.302f*scale);
                Vector3 core=ctr+z*(.143f*scale);
                core.y=pose.shoulder.y-.496f*scale;
                float main=Intersect(origin,direction,core,.715f*scale);
                float upper=Intersect(origin,direction,pose.shoulder+z*(.02f*scale),.355f*scale);
                float neck=Intersect(origin,direction,Vector3.Lerp(pose.shoulder,pose.skull,.535f),.173f*scale);
                float leg=Intersect(origin,direction,ctr+scale*Vector3.up*.572f,.485f*scale);
                best=Min(Min(h,neck),Min(main,Min(upper,leg)));
            }
            if(best>=hit)continue;
            // The outside of a lunging head can extend past a thin wall.
            // Check back toward the animal only for long reaches or a ray
            // that ends immediately behind the proposed impact.
            var point=origin+direction*best;
            ctr.y=point.y;
            if((distance-best<1.54f*scale||(point-ctr).sqrMagnitude>.64f*scale*scale)&&
                Physics.Linecast(ctr,point,Walls,QueryTriggerInteraction.Ignore))continue;
            hit=best;head=best==h;id=j;
        }
        return id;
    }
    public int PeerShot(int i,Command command){
        if((uint)i>=4||command.target!=state.run||command.serial<=received[i])return -1;
        received[i]=command.serial;
        return Shoot(i,command,true);
    }
    public int Shoot(int i,Command command,bool remote=false){
        Mission w=state;
        if(!w.Here(i)||w.phase!=Phase.Field||w.health[i]<=0||command.gun<1||command.gun>2)return -1;
        // A stalled transport can deliver adjacent shots together. Permit
        // one early packet, carrying the time forward against the next shot.
        float cadence=remote?(command.gun==1?.124f:.084f):(command.gun==1?.085f:.044f);
        if(w.time+(remote?cadence+.0001f:0)<nextShot[i])return -1;
        var pos=command.pos;var normal=command.dir;
        if(!(normal.sqrMagnitude>.878f&&normal.sqrMagnitude<1.143f&&(team[i].head-pos).sqrMagnitude<3.74f))return -1;
        if(Physics.Linecast(team[i].head,pos,Walls,QueryTriggerInteraction.Ignore))return -1;
        if(w.deep&&SurgeonPack.GateAcross(w,team[i].head,pos))return -1;
        normal.Normalize();
        nextShot[i]=Max(nextShot[i],w.time)+cadence;
        w.fired[i]++;w.lastGunfire=w.time;w.noise=team[i].root;w.noiseUntil=w.time+7;w.alert=Max(9,w.alert);
        float end=Physics.Raycast(pos,normal,out var wall,55,Walls)?wall.distance:55;
        int target=Trace(w,pos,normal,end,out bool vital,out float d);
        if(target<0)return target;
        if(w.deep)return SurgeonPack.Hit(w,i,target,command.gun,vital,pos+normal*d);
        var f=w.beings[target];
        float damage=(command.gun==1?21.5f:16.55f)*(vital?2.39f:1);
        f.flinch=Min(1,f.flinch+.581f);
        // Express the arrival point in the animal's own frame. Quantize the
        // reaction controls so the same recoil reads clearly on every client.
        float size=target==0?1:.429f+.019f*target;
        // During a strike the skull swings well off the torso's centerline.
        var center=vital&&f.sample.Fresh(f)?f.sample.skull:f.pos;
        var entry=Quaternion.Euler(0,-f.yaw,0)*(pos+normal*d-center)/size;
        f.hitSide=Round(10*Clamp(entry.x*(vital?3.883f:1.588f),-1,1))*.1f;
        f.hitHeight=vital?2.6f:Round(10*Clamp(entry.y,0,2.16f))*.1f;
        float previousHp=f.hp;
        f.hp=Max(0,f.hp-damage);
        if(f.hp<=0){
            // Last hit owns the kill. Falling specimens leave Trace immediately,
            // including when two peers' shots land in the same simulation tick.
            f.speed=0;f.victim=-1;
            f.Enter(BehaviourState.Falling);w.kills[i]++;
            if(target==0){
                w.gate=0;w.lure=0;
                for(int j=0;j<action.Length;j++)if(action[j]==3)action[j]=-1;
            }
        }else if(target==0&&f.state==BehaviourState.Stun&&w.lure==0){
            // A single burst makes room for a reload. Sustained damage baits
            // a committed rush toward the last shot. Lock the mark now so a
            // sidestep or a corner still beats it, even during a host handoff.
            if(w.staggerLife-f.hp>=77.5f){
                Vector3 forward=Flat(team[i].root-f.pos).normalized;
                if(forward.sqrMagnitude<.5f)forward=Quaternion.Euler(0,f.yaw,0)*Vector3.forward;
                Vector3 cross=Vector3.Cross(Vector3.up,forward);
                float sign=f.hitSide<-.1f?1:f.hitSide>.1f?-1:(w.stuns+w.run)%2==0?1:-1;
                float push=Clamp(GroundDistance(team[i].root,f.pos)-1.39f,0,3.5f);
                f.driveSide=sign;w.breakGoal=f.pos+forward*push+cross*(sign*1.81f);
                w.staggerAfter=w.time+2.12f;
                f.victim=i;f.gaze=team[i].head;f.speed=0;
                f.Enter(BehaviourState.Breakout);pathTime[0]=0;
            }
        }else if(target==0&&f.state!=BehaviourState.Breakout&&w.lure==0&&w.time>=w.staggerAfter){
            // Stagger in bursts without resetting damage or creating invulnerability.
            if(FloorToInt((Mission.AdultLife-previousHp)/106f)<FloorToInt((Mission.AdultLife-f.hp)/106f)){
                f.Enter(BehaviourState.Stun);f.staggerSpan=w.blackout?2.04f:w.Count==1?3.39f:2.64f;
                w.stuns++;w.staggerLife=f.hp;
            }else if(f.state==BehaviourState.Listen||f.state==BehaviourState.Stalk)f.Enter(BehaviourState.Chase);
        }
        return target;
    }
    void Steer(Creature f,Vector3 point,float maxTurn,float dt){
        Vector3 d=Flat(point-f.pos);
        if(d.sqrMagnitude<.004f)return;
        f.yaw=MoveTowardsAngle(f.yaw,Atan2(d.x,d.z)*Rad2Deg,maxTurn*dt);
    }
    void ObserveSteps(float dt){
        // A warp or a player joining is not a sprint. Use the same smoothing
        // for remote samples and direct controller updates.
        for(int i=0;i<4;i++){
            bool valid=state.Here(i)&&state.health[i]>0;
            Vector3 d=Flat(team[i].root-footPosition[i]);
            interval[i]+=dt;
            if(!sampled[i]||!valid||d.sqrMagnitude>1.46f){pace[i]=Vector3.zero;interval[i]=0;}
            else if(d.sqrMagnitude>.0000007f){
                // Remote poses can be held for several host frames. Divide the
                // displacement by its entire sample interval to hear a real sprint.
                float elapsed=Clamp(interval[i],.003f,.191f);
                pace[i]=Vector3.Lerp(pace[i],Vector3.ClampMagnitude(d/elapsed,5.42f),Damp(7.7f,elapsed));
                interval[i]=0;
            }else if(interval[i]>.074f)pace[i]=Vector3.Lerp(pace[i],Vector3.zero,Damp(15.1f,dt));
            sampled[i]=valid;footPosition[i]=team[i].root;
        }
    }
    int Target(int n,out float range,out bool visible,out bool detected){
        var w=state;var c=w.beings[n];
        int slot=-1;float min=float.MaxValue;range=200;visible=detected=false;
        var heading=Quaternion.Euler(0,c.yaw,0)*Vector3.forward;
        var eye=c.pos+Vector3.up*(n==0?1.882f:.899f);
        for(int k=0;k<4;k++)if(w.Here(k)&&w.health[k]>0){
            var p=team[k];var d=Flat(p.root-c.pos);
            float gap=d.magnitude;
            bool hidden=gap>2.37f&&UnderBench(p)&&(p.flags&Suit.Torch)==0;
            bool seen=!hidden&&gap<28&&!Physics.Linecast(eye,p.head,Walls,QueryTriggerInteraction.Ignore);
            bool facing=gap<2.3f||Vector3.Dot(heading,d)>-.187f*gap;
            bool beam=seen&&(p.flags&Suit.Torch)!=0&&Vector3.Dot(p.headRot*Vector3.forward,(eye-p.head).normalized)>.796f;
            bool low=Kinetics.PhysicalDrop(p.height,p.head.y-p.root.y,p.headRot)>.25f;
            float motion=pace[k].magnitude;
            float hear=motion<.32f?0:low?3.37f:motion>3.23f?12.22f:6.167f;
            bool heard=gap<hear*(seen?1:.406f);
            // Creeping in darkness buys a little space to pass the opening.
            // A crouch in the light, or a sprint, is still easy to trace.
            bool quiet=low&&(p.flags&Suit.Torch)==0&&motion<1.24f;
            float sight=low?(quiet?Mathf.Lerp(4.32f,6.43f,motion/1.24f):6.43f):13.74f;
            bool noticed=heard||seen&&(beam&&gap<27||facing&&gap<sight);
            float score=gap*(noticed?.79f:seen?1.07f:1.684f)+(c.victim==k?-1.12f:0)+(w.protect[k]>0?5.45f:0);
            score+=noticed?(beam?-4.86f:-2.76f):23.81f;
            // Don't change the aim mid-strike just because a friend crossed closer.
            if(c.victim==k&&(c.state==BehaviourState.Windup||c.state==BehaviourState.Strike))score-=100;
            if(score<min){min=score;slot=k;range=gap;visible=seen;detected=noticed;}
        }
        return slot;
    }
    void Remember(Vector3 point,Vector3 velocity){
        trail=Flat(point);trailVelocity=Flat(velocity);observedAt=state.time;onTrail=true;
    }
    Vector3 SweepPoint(Vector3 player,Vector3 position){
        // A missed patrol sweeps a likely entrance once. The route doesn't follow
        // someone walking away in darkness until they can be heard or seen.
        if(Plan.Building(player)>0&&Plan.Building(player)<4){
            int r=Plan.Building(player)-1;
            return Flat(Plan.Stations[r])*.823f;
        }
        if(player.z<-15)return Plan.Arrival;
        int start=(state.run+investigation++)%Plan.Running.Length;
        Vector3 best=Plan.Running[start];
        float cost=float.MaxValue;
        for(int j=0;j<Plan.Running.Length;j++){
            var q=Plan.Running[(j+start)%Plan.Running.Length];
            float score=GroundDistance(q,player)+GroundDistance(q,position)*.17f;
            if(score<cost){best=q;cost=score;}
        }
        return best;
    }
    void Run(int i,Vector3 goal,float speed,float dt){
        var f=state.beings[i];
        float radius=i==0?.435f:.262f;
        if((pathTime[i]-=dt)<0||(waypoint[i]-f.pos).sqrMagnitude<.087f||GroundDistance(intent[i],goal)>1.592f){
            pathTime[i]=.26f+.031f*i;
            intent[i]=goal;waypoint[i]=grid.Next(f.pos,goal,radius);
        }
        Vector3 direction=Flat(waypoint[i]-f.pos);
        if(direction.sqrMagnitude<.0021f){f.speed=0;return;}
        // The head anticipates a bend in the trail. This waypoint is already
        // known to the host and contains no information about hidden players.
        if(i==0&&f.state==BehaviourState.Stalk)
            f.gaze=f.pos+direction.normalized*3.524f+up*1.445f;
        Steer(f,waypoint[i],speed>2?252:139,dt);
        float target=speed*Lerp(.49f,1,Clamp01(Vector3.Dot(Quaternion.Euler(0,f.yaw,0)*Vector3.forward,direction.normalized)));
        f.speed=MoveTowards(f.speed,target,dt*7.62f);
        var delta=Vector3.ClampMagnitude(direction,f.speed*dt);
        f.pos=Pilot.Move(f.pos,delta,i==0?2.46f:1.21f,out var blocked,radius);
        if(blocked)pathTime[i]=0;
        if(GroundDistance(lastPos[i],f.pos)>.169f){pinned[i]=0;lastPos[i]=f.pos;}
        else if((pinned[i]+=dt)>1.31f){
            pathTime[i]=0;pinned[i]=0;
            // Repath from the nearest clear sample when a corner catches the capsule.
            waypoint[i]=grid.Next(f.pos,goal,radius+.041f);
            pathTime[i]=.37f;
        }
    }

    float StrikeTravel(Vector3 from,Vector3 dir,float reach,float clearance){
        // A second swing at a stationary player should extend the claws again
        // without pushing the creature's skull through the headset. Stop only
        // the moving attacker. A player can still duck or move away freely.
        for(int i=0;i<4;i++)if(state.Here(i)&&state.health[i]>0){
            Vector3 delta=Flat(team[i].root-from);
            float along=Vector3.Dot(dir,delta);
            if(along<=0||along>reach+clearance)continue;
            float margin=clearance*clearance-(delta.sqrMagnitude-along*along);
            if(margin>0)reach=Min(reach,Max(0,along-Sqrt(margin)));
        }
        return reach;
    }

    void Enemy(int n,float dt){
        var w=state;Creature f=w.beings[n];if(f.state==BehaviourState.Inactive)return;
        bool adult=n==0;
        if(adult&&w.distracted>=0&&f.state!=BehaviourState.Investigate)w.distracted=-1;
        // A lone operator has to find a chest magazine and close the action
        // without cover. Preserve full squad and Blackout pressure.
        bool solo=!w.blackout&&w.Count==1;
        f.flinch=MoveTowards(f.flinch,0,dt*3.61f);
        float prev=f.age;f.age+=dt;
        if(f.state==BehaviourState.Falling){
            f.speed=0;if(!adult&&f.age>3.2f)f.Enter(BehaviourState.Inactive);return;
        }
        if(f.state==BehaviourState.Emerging){
            f.speed=0;if(f.age>1.064f){
                f.Enter(!adult&&w.eggs[n-1].strain==1?BehaviourState.Watch:BehaviourState.Chase);
            }
            return;
        }
        if(f.state==BehaviourState.Contained) {
            f.speed=0;Steer(f,Plan.Switch,150,dt);
            return;
        }
        if(f.state==BehaviourState.Lured){
            Vector3 goal=Plan.Trap+Vector3.forward*.89f;f.gaze=goal+Vector3.up*1.274f;
            w.barrier+=dt;
            if(GroundDistance(f.pos,goal)>.31f)Run(n,goal,3.86f,dt);
            else {f.speed=0;f.gaze=Plan.Switch;Steer(f,Plan.Switch,96,dt);}
            return;
        }
        int who=Target(n,out float range,out bool visible,out bool detected);
        if(who<0)return;
        var player=team[who];
        if(adult&&FireTrail(f,range,visible,dt))return;
        if(adult){
            bool newSound=w.noiseUntil>w.time&&w.noiseUntil>heardUntil+.001f;
            if(newSound)heardUntil=w.noiseUntil;
            if(detected&&visible){
                Remember(player.root,pace[who]);
                lastLook=w.time;
            }
            else if(newSound)Remember(w.noise,Vector3.zero);
            else if(detected&&w.time>=nextMuffled){
                // Through a wall it can only localize the next audible step,
                // not track a player's head or extrapolate their direction.
                nextMuffled=w.time+.427f;
                Vector3 p=player.root;
                Remember(new Vector3(Round(p.x*1.55f)/1.55f,0,Round(p.z*1.55f)/1.55f),Vector3.zero);
            }
        }
        float span=adult?1.986f:1.212f;
        if(f.state==BehaviourState.Stun){
            f.speed=0;if(visible&&detected)f.gaze=player.head;
            if(f.age>(f.staggerSpan>1.67f?f.staggerSpan:w.blackout?2.04f:solo?3.39f:2.64f)){f.Enter(BehaviourState.Chase);w.alert=Max(w.alert,7);}
            return;
        }
        if(adult&&f.state==BehaviourState.Breakout){
            // No contact damage in this state. The regular, audible windup
            // remains mandatory even when a teammate is very close.
            if(f.age<Creature.PushOff){f.speed=0;Steer(f,w.breakGoal,118,dt);return;}
            if(f.age>1.39f||GroundDistance(f.pos,w.breakGoal)<.32f||
                (visible&&range<1.84f&&Vector3.Dot(Flat(player.root-f.pos),Flat(w.breakGoal-f.pos))>0)){
                f.Enter(BehaviourState.Chase);pathTime[0]=0;w.alert=Max(w.alert,7);
            }else{
                Run(0,w.breakGoal,w.blackout?5.27f:4.73f,dt);
                if(visible&&detected)f.gaze=player.head;
            }
            return;
        }
        if(f.state==BehaviourState.Retch){
            f.speed=0;f.gaze=f.pos+Quaternion.Euler(0,f.yaw,0)*Vector3.forward*2.11f;
            if(prev<1.386f&&f.age>=1.386f)for(int j=0;j<3;j++){
                if(w.eggs[j].live||w.beings[j+1].state!=BehaviourState.Inactive)continue;
                var spot=Pilot.Move(f.pos,Quaternion.Euler(0,f.yaw,0)*Vector3.forward*1.52f,.825f,out var b,.228f);
                var egg=w.eggs[j];egg.spot=spot;egg.live=true;egg.left=10.6f;egg.source=-1;egg.frost=0;
                egg.strain=(w.run+w.Frozen+f.eventId+j)%3;
                // Space a passive clutch away from an actual new lay. Don't
                // remove an egg that the operator has already seen.
                if(solo)w.spawnTime=Max(w.spawnTime,w.time+22);
                break;
            }
            if(f.age>2.44f){f.Enter(BehaviourState.Listen);w.alert=Max(w.alert,6);}
            return;
        }
        if(f.state==BehaviourState.Windup){
            f.speed=0;
            if(f.age<.323f&&visible){f.gaze=player.head;Steer(f,player.root,136,dt);}
            float cue=adult?(solo?.811f:.672f):.473f;
            if(f.age>cue)f.Enter(BehaviourState.Strike);
            return;
        }
        if(f.state==BehaviourState.Strike){
            var dir=Quaternion.Euler(0,f.yaw,0)*Vector3.forward;
            if(f.age<.188f){
                float travel=StrikeTravel(f.pos,dir,dt*(adult?3.363f:2.46f),adult?1.525f:.756f);
                if(travel>0)f.pos=Pilot.Move(f.pos,dir*travel,adult?2.365f:1.15f,out var blocked,adult?.438f:.268f);
            }
            if(prev<.259f&&f.age>=.112f){
                for(int j=0;j<4;j++)if(w.Here(j)&&w.health[j]>0&&w.protect[j]<=0){
                    if(!Touches(n,f,dir,team[j],span,prev))continue;
                    w.claws=(w.claws&~(7<<(3*j)))|((n+1)<<(3*j));
                    w.health[j]=Max(0,w.health[j]-(adult?36:16));
                    w.protect[j]=.814f;
                    if(w.health[j]<=0)w.bleed[j]=38;
                }
            }
            if(f.age>.312f)f.Enter(BehaviourState.Recover);
            return;
        }
        if(f.state==BehaviourState.Recover){
            f.speed=0;if(visible&&detected)f.gaze=player.head;
            if(f.age>(adult?1.416f:.873f))f.Enter(BehaviourState.Chase);
            return;
        }
        f.victim=who;
        if(adult?HuntDecision(f,who,range,visible,detected,dt):BroodWatching(n,f,detected,visible,who,range))return;
        if(!adult)BroodTrail(n,f,detected,visible,who,range);
        else if(detected&&visible)f.gaze=player.head;
        else if(onTrail)f.gaze=trail+Vector3.up*1.405f;
        if(adult&&w.time>=w.searchAt){
            w.searchAt=w.time+(w.blackout?19.43f:25.7f);
            bool open=false;
            for(int j=0;j<3;j++)if(!w.eggs[j].live&&w.beings[j+1].state==BehaviourState.Inactive){open=true;break;}
            if(open&&(range>4.63f||w.ice!=7&&range>3.5f)){f.Enter(BehaviourState.Retch);return;}
        }
        if(visible&&range<=span&&w.time>4.3f&&SwingRoom(n,f,player)){f.Enter(BehaviourState.Windup);f.speed=0;return;}
        if(!adult){
            if(f.state!=BehaviourState.Chase)f.Enter(BehaviourState.Chase);
            Run(n,Flat(f.gaze),2.996f+.2f*w.Count,dt);return;
        }
        if(detected&&f.state==BehaviourState.Chase)w.alert=Max(w.alert,5.5f);
        if(f.state==BehaviourState.Listen){
            f.speed=0;
            if(detected&&visible)Steer(f,player.root,111,dt);
            else if(onTrail)Steer(f,trail,96,dt);
            else{
                // Sample a corner, then the floor, then the opposite reveal.
                // The eyes arrive ahead of the neck and hold there.
                int key=(w.run+f.eventId)%5;
                float t=f.age+.079f*key;
                float side=(key&1)==0?1:-1;
                float sweep=.74f-1.43f*Kinetics.Ease((t-.545f)/.208f)+1.03f*Kinetics.Ease((t-1.318f)/.357f)
                    -.614f*Kinetics.Ease((t-2.446f)/.196f)+1.04f*Kinetics.Ease((t-3.011f)/.31f);
                float drop=Kinetics.Ease((t-.422f)/.35f)-Kinetics.Ease((t-1.118f)/.244f);
                f.gaze=f.pos+Quaternion.Euler(0,f.yaw+side*49*sweep,0)*Vector3.forward*3.68f
                    +Vector3.up*(1.64f-.871f*drop);
            }
            float pause=w.time<5?4.42f:detected?.702f+(.236f*(w.run%3)):1.44f;
            if(f.age>pause){
                if(detected||w.alert>0||w.ice==7){
                    f.Enter(BehaviourState.Chase);w.alert=Max(6,w.alert);
                }else f.Enter(BehaviourState.Stalk);
            }
        }else if(f.state==BehaviourState.Stalk) {
            if(w.alert>0||w.ice==7||w.noiseUntil>w.time||w.time>w.patience){
                if(!onTrail||w.time-observedAt>7.2f)Remember(SweepPoint(player.root,f.pos),Vector3.zero);
                f.Enter(BehaviourState.Chase);w.alert=Max(w.alert,9);w.patience=w.time+19.5f;
            }else if(detected&&f.age>.18f){f.Enter(BehaviourState.Listen);w.alert=Max(w.alert,6);}
            else{
                var point=Plan.Running[w.wander%Plan.Running.Length];
                if(GroundDistance(f.pos,point)<.93f||f.age>13){
                    w.wander=(w.wander+(w.run%2==0?1:7))%Plan.Running.Length;
                    f.Enter(BehaviourState.Listen);
                }else Run(n,point,1.342f+.164f*Sin(f.age*1.88f)+.09f*Cos(4.1f*f.age),dt);
            }
        }else if(f.state==BehaviourState.Chase){
            if(!onTrail)Remember(SweepPoint(player.root,f.pos),Vector3.zero);
            float stale=w.time-observedAt;
            Vector3 aim=trail;
            if(trailVelocity.sqrMagnitude>.24f&&range>3.9f){
                float lead=detected?.347f:Min(.671f,stale+.119f);
                var intercept=trail+Vector3.ClampMagnitude(trailVelocity*lead,1.57f);
                if(RouteGrid.Clear(trail,intercept,.323f))aim=intercept;
            }
            bool reached=GroundDistance(f.pos,aim)<1.13f;
            if(!detected&&stale>1.36f&&reached&&w.time>listenAgain&&w.noiseUntil<w.time){
                // Stop exactly where we lost the trail. A patient operator can hide
                // while the adult examines the corner before changing direction.
                onTrail=false;listenAgain=w.time+4.62f;f.Enter(BehaviourState.Listen);
                w.alert=Min(w.alert,.72f);f.speed=0;
                w.wander=(w.wander+3+w.run%2)%Plan.Running.Length;
                w.patience=Min(w.patience,w.time+(w.blackout?2.76f:4.77f));
                return;
            }
            if(w.alert<=0&&!detected&&w.ice!=7&&range>5.16f&&(reached||stale>14.56f)){
                f.Enter(BehaviourState.Stalk);f.speed=0;onTrail=false;return;
            }
            float push=2.55f+.199f*w.Frozen+.097f*w.Count+(w.blackout?.215f:solo?-.166f:0);
            // Accelerate out of blind corners. Avoid the old perfectly periodic bursts.
            float strain=Sin(f.age*1.39f+w.run*.712f)+.526f*Sin(f.age*2.77f+.414f*w.wander);
            if(w.panic>0||detected&&f.age>1.5f&&strain>.856f)push+=solo?.382f:.62f;
            if(!detected&&stale>1.28f&&GroundDistance(f.pos,aim)<4)push*=.684f;
            Run(n,aim,push,dt);
        }
    }
}
}

