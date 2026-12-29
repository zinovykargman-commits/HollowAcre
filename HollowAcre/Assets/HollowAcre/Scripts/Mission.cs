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
    public int source=-1;
}
[Serializable]
public sealed class Mission {
    public Phase phase;
    public int run,ice,lure,loss,present;
    public float time,gate,extraction,noiseUntil;
    public Vector3 noise;
    public bool trapped,blackout;
    // The emergency generator has enough capacity for just one compressor.
    public int powered=-1;
    public float[] chill=new float[3],health={100,100,100,100},bleed=new float[4],rescue=new float[4],protect=new float[4];
    public float[] ammoWait=new float[4];
    public int[] fills=new int[4],kills=new int[4],fired=new int[4],saved=new int[4];
    public Creature[] beings={new Creature(),new Creature(),new Creature(),new Creature()};
    public Clutch[] eggs={new Clutch(),new Clutch(),new Clutch()};
    public float rate,spawnTime,searchAt,alert,panic,patience,barrier,chargeAfter;
    public int wander,stuns;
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
        phase=Phase.Field;time=0;spawnTime=21;searchAt=15;patience=20;wander=5;
        if(blackout){spawnTime=8.1f;searchAt=10.31f;patience=9.3f;}
        var adult=beings[0];adult.pos=new Vector3(1.217f,0,19.4f);adult.yaw=186;
        adult.gaze=Plan.Arrival+Vector3.up*1.524f;adult.hp=100;
        adult.Enter(BehaviourState.Listen);
    }
    public static Vector3 Spawn(int id,bool field){
        Vector3 p=field?Plan.Arrival:Plan.Base;
        return p+new Vector3(id==1?1.15f:id==2?-1.053f:id==3?2.29f:0,0,id%2==1?.39f:0);
    }
    public static string Format(float t)=>((int)t/60).ToString("00")+":"+((int)t%60).ToString("00");
    public string Objective {
        get{
            if(Complete)return phase==Phase.Success?"CONTAINMENT SECURE":loss==1?"OPERATOR LOST":"SQUAD DOWN";
            if(phase==Phase.Briefing)return "LISTEN TO THE OFFICER";
            if(phase==Phase.Station)return "PREPARE FOR DEPLOYMENT";
            if(ice!=7)return "FREEZE THE NESTS     "+Frozen+" / 3";
            if(lure==0)return "START THE LURE AT THE PEN";
            if(!trapped)return Inside?"CLOSE THE GATE NOW":"DRAW IT INSIDE THE PEN";
            return "REGROUP AT THE TRUCK";
        }
    }
}
[Serializable]
public struct Command {
    public int target;
    public Vector3 pos,dir;
    public int gun;
}
public static class Tasks {
    // Targets 0..2 cryo, 3 pen, 4 recovery, 5..8 supplies, 9..12 rescue, 13..15 loose eggs.
    public static Vector3 Spot(int k,Mission w,PlayerPose[] team){
        if(k<0||k>=16)return Vector3.up*100;
        if(k<3)return Plan.Stations[k]+Vector3.up*.248f;
        if(k==3)return Plan.Switch;
        if(k==4)return Plan.Truck;
        if(k<9)return Plan.Ammo[k-5];
        if(k<13)return team[k-9].root+Vector3.up*.79f;
        return w.eggs[k-13].spot+Vector3.up*.189f;
    }
    public static bool Available(int k,Mission w,int id){
        if(k<0||k>=16||w.phase!=Phase.Field||w.health[id]<=0)return false;
        if(k<3)return !w.Cold(k);
        if(k==3)return w.ice==7&&!w.trapped;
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
        if(k<3)return w.chill[k];
        if(k==3)return w.gate;
        if(k==4)return w.extraction;
        if(k<9)return 0;
        if(k<13)return w.rescue[k-9];
        return w.eggs[k-13].frost;
    }
    public static string Prompt(int k,Mission w,int n){
        if(k<0)return "";
        if(k<3){
            if(w.blackout&&w.powered>=0&&w.powered<3&&w.powered!=k)return "POWER IN USE    /    "+Plan.Names[w.powered];
            return "HOLD X   /   FREEZE "+Plan.Names[k];
        }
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
            if(score>2.6f||!Reach(point,p,k))continue;
            if(k>=9&&k<13)score-=3;
            if(k==4)score-=2;
            if(k>=5&&k<9)score+=.31f;
            if(score<best){slot=k;best=score;}
        }
        return slot;
    }
    public static int Together(Mission w,PlayerPose[] players){
        int n=0;
        for(int i=0;i<4;i++)if(w.Here(i)&&GroundDistance(Plan.Truck,players[i].root)<4.79f&&w.health[i]>0)n++;
        return n;
    }
}
public class Simulation {
    public Mission state;
    public readonly PlayerPose[] team;
    readonly RouteGrid grid;
    readonly int[] action={-1,-1,-1,-1};
    readonly float[] expiry=new float[4];
    readonly float[] nextShot=new float[4];
    readonly float[] pathTime=new float[4];
    readonly Vector3[] waypoint=new Vector3[4],intent=new Vector3[4],lastPos=new Vector3[4];
    readonly float[] pinned=new float[4];
    readonly int[] claims=new int[16],worker=new int[16];
    public Simulation(RouteGrid map,PlayerPose[] list,Mission initial){
        grid=map;team=list;state=initial;
    }
    public void Control(int i,int k){
        if(i<0||i>=4||!state.Here(i))return;
        action[i]=k;expiry[i]=state.time+.398f;
    }
    public void ResetSlot(int i){
        state.health[i]=100;state.rescue[i]=0;state.bleed[i]=0;state.ammoWait[i]=0;state.protect[i]=3;
        action[i]=-1;nextShot[i]=0;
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
            w.ammoWait[i]=Max(0,w.ammoWait[i]-dt);
            w.protect[i]=Max(0,w.protect[i]-dt);
        }
        TaskTick(dt);
        if(w.Complete)return;
        EggTick(dt);
        for(int i=0;i<w.beings.Length;i++)Enemy(i,dt);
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
            if(!w.Here(id)||w.time>expiry[id]||!Tasks.Available(k,w,id))continue;
            var point=Tasks.Spot(k,w,team);
            if(!Tasks.Reach(point,team[id],k,.183f))continue;
            claims[k]++;worker[k]=id;
            if(k>=5&&k<9){
                w.fills[id]++;w.ammoWait[id]=14;
                w.health[id]=Min(100,w.health[id]+16);action[id]=-1;
            }
        }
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
                    if(w.eggs[j].live&&w.eggs[j].source==j)w.eggs[j].live=false;
                    if(w.ice!=7 && w.time<w.spawnTime-5)w.spawnTime=w.time+5;
                }
            } else w.chill[j]=Max(0,w.chill[j]-dt*.158f);
        }
        for(int i=0;i<4;i++)if(w.Here(i)&&w.health[i]<=0){
            if(claims[9+i]>0){
                w.rescue[i]=Min(1,w.rescue[i]+dt*.387f);
                if(w.rescue[i]>=1){
                    w.health[i]=62;w.protect[i]=4.72f;w.bleed[i]=w.rescue[i]=0;w.saved[worker[9+i]]++;
                }
            }else w.rescue[i]=Max(0,w.rescue[i]-dt*.4f);
        }
        if(!w.trapped&&w.ice==7){
            bool clear=true;
            for(int i=0;i<4;i++)if(w.Here(i)&&Mission.InsidePen(team[i].root,-.247f)){clear=false;break;}
            if(claims[3]>0&&(w.lure==0||w.Inside&&clear)){
                w.gate=Min(1,w.gate+dt/(w.lure==0?.913f:.567f));
                if(w.gate>=1){
                    w.gate=0;
                    if(w.lure==0){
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
        if(w.trapped){
            bool together=Tasks.Together(w,team)==w.Count;
            w.extraction=Clamp01(w.extraction+dt*(claims[4]>0&&together?.591f:-1));
            if(w.extraction>=1)w.phase=Phase.Success;
        }
        for(int i=0;i<3;i++)if(w.eggs[i].live){
            var c=w.eggs[i];
            c.frost=Clamp01(c.frost+dt*(claims[i+13]>0?1.247f:-.28f));
            if(c.frost>=1)c.live=false;
        }
    }
    void EggTick(float dt){
        var w=state;
        w.alert=Max(0,w.alert-dt);w.panic=Max(0,w.panic-dt);
        if(w.time>=w.spawnTime&&!w.trapped&&w.lure==0){
            for(int j=0;j<3;j++){
                int k=(j+w.run+w.Frozen)%3;
                if(w.Cold(k)||w.eggs[k].live||w.beings[k+1].state!=BehaviourState.Inactive)continue;
                var c=w.eggs[k];c.live=true;c.source=k;c.frost=0;c.spot=Flat(Plan.Stations[k])+Flat(Plan.Stations[k]-Plan.Nests[k]).normalized*.91f;
                c.left=w.blackout?7.2f:10.4f;break;
            }
            w.spawnTime=w.time+(w.blackout?Max(14,24-w.Count*2):Max(27,42-w.Count*3));
        }
        for(int i=0;i<3;i++){
            var c=w.eggs[i];if(!c.live)continue;
            c.left-=dt;
            if(c.left<=0){
                c.live=false;
                var f=w.beings[i+1];f.pos=c.spot;f.hp=49+3*w.Count;f.yaw=180-i*73;f.gaze=Plan.Arrival;
                f.Enter(BehaviourState.Emerging);pathTime[i+1]=0;
            }
        }
    }
    static float Intersect(Vector3 a,Vector3 normal,Vector3 point,float r){
        Vector3 d=point-a;
        float projection=Vector3.Dot(d,normal);
        float arm=d.sqrMagnitude-projection*projection;
        if(arm>r*r||projection<-.01f)return float.MaxValue;
        return Max(0,projection-Sqrt(Max(.0001f,r*r-arm)));
    }
    public static int Trace(Mission w,Vector3 origin,Vector3 direction,float distance,out bool head,out float hit){
        hit=distance;head=false;int id=-1;
        for(int j=0;j<4;j++){
            Creature c=w.beings[j];if(!c.Alive||c.state==BehaviourState.Contained)continue;
            float scale=j==0?1:.429f+.019f*j;
            var z=Quaternion.Euler(0,c.yaw,0)*Vector3.forward;
            bool low=c.state==BehaviourState.Stun||c.state==BehaviourState.Strike;
            Vector3 ctr=c.pos;
            float h=Intersect(origin,direction,ctr+scale*(Vector3.up*(low?2.025f:2.521f)+z*(low?.713f:.425f)),.367f*scale);
            float main=Intersect(origin,direction,ctr+scale*(Vector3.up*(low?1.136f:1.344f)+z*.143f),.715f*scale);
            float upper=Intersect(origin,direction,ctr+scale*(Vector3.up*(low?1.611f:1.898f)+z*.182f),.464f*scale);
            float leg=Intersect(origin,direction,ctr+scale*Vector3.up*.572f,.485f*scale);
            float best=Min(Min(h,main),Min(upper,leg));
            if(best<hit){hit=best;head=best==h;id=j;}
        }
        return id;
    }
    public int Shoot(int i,Command command){
        Mission w=state;
        if(!w.Here(i)||w.phase!=Phase.Field||w.health[i]<=0||w.time<nextShot[i]||command.gun<1||command.gun>2)return -1;
        var pos=command.pos;var normal=command.dir;
        if(!(normal.sqrMagnitude>.878f&&normal.sqrMagnitude<1.143f&&(team[i].head-pos).sqrMagnitude<3.74f))return -1;
        if(Physics.Linecast(team[i].head,pos,Walls,QueryTriggerInteraction.Ignore))return -1;
        normal.Normalize();
        nextShot[i]=w.time+(command.gun==1?.085f:.044f);
        w.fired[i]++;w.noise=team[i].root;w.noiseUntil=w.time+7;w.alert=Max(9,w.alert);
        float end=Physics.Raycast(pos,normal,out var wall,55,Walls)?wall.distance:55;
        int target=Trace(w,pos,normal,end,out bool vital,out float d);
        if(target<0)return target;
        var f=w.beings[target];
        float damage=(command.gun==1?21.5f:16.55f)*(vital?2.39f:1);
        f.flinch=Min(1,f.flinch+.581f);
        if(target!=0){
            f.hp-=damage;
            if(f.hp<=0){f.Enter(BehaviourState.Falling);w.kills[i]++;}
        }else if(f.state!=BehaviourState.Stun&&w.lure==0){
            f.hp-=damage;
            if(f.hp<=0){
                f.hp=96+9*w.Count;f.Enter(BehaviourState.Stun);w.stuns++;
            }else if(f.state==BehaviourState.Listen||f.state==BehaviourState.Stalk)f.Enter(BehaviourState.Chase);
        }
        return target;
    }
    void Steer(Creature f,Vector3 point,float maxTurn,float dt){
        Vector3 d=Flat(point-f.pos);
        if(d.sqrMagnitude<.004f)return;
        f.yaw=MoveTowardsAngle(f.yaw,Atan2(d.x,d.z)*Rad2Deg,maxTurn*dt);
    }
    int Target(int n,out float range,out bool visible) {
        var w=state;var c=w.beings[n];
        int slot=-1;float min=float.MaxValue;range=200;visible=false;
        for(int k=0;k<4;k++)if(w.Here(k)&&w.health[k]>0){
            Vector3 d=team[k].root-c.pos;
            float gap=Flat(d).magnitude;
            bool seen=gap<28&&!Physics.Linecast(c.pos+Vector3.up*(n==0?1.821f:.899f),team[k].head,Walls,QueryTriggerInteraction.Ignore);
            float score=gap*(seen?1:1.663f)+(c.victim==k?-.91f:0)+(w.protect[k]>0?2:0);
            if(score<min){min=score;slot=k;range=gap;visible=seen;}
        }
        return slot;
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


    void Enemy(int n,float dt){
        var w=state;Creature f=w.beings[n];if(f.state==BehaviourState.Inactive)return;
        bool adult=n==0;
        f.flinch=MoveTowards(f.flinch,0,dt*3.61f);
        float prev=f.age;f.age+=dt;
        if(f.state==BehaviourState.Falling){
            f.speed=0;if(f.age>1.64f)f.Enter(BehaviourState.Inactive);return;
        }
        if(f.state==BehaviourState.Emerging){
            f.speed=0;if(f.age>1.064f)f.Enter(BehaviourState.Chase);return;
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
        int who=Target(n,out float range,out bool visible);
        if(who<0)return;
        var player=team[who];
        bool lit=(player.flags&Suit.Torch)!=0;
        bool crouching=Kinetics.PhysicalDrop(player.height,player.head.y,player.headRot)>.25f;
        bool looks=Vector3.Dot(player.headRot*Vector3.forward,(f.pos+Vector3.up*1.62f-player.head).normalized)>.798f;
        bool detected=visible&&range<(lit&&looks?27:crouching?6.5f:13.51f);
        float span=adult?1.986f:1.212f;
        if(f.state==BehaviourState.Stun){
            f.speed=0;f.gaze=player.head;
            if(f.age>(w.blackout?2.04f:2.64f)){f.Enter(BehaviourState.Chase);w.alert=Max(w.alert,7);}
            return;
        }
        if(f.state==BehaviourState.Retch){
            f.speed=0;f.gaze=f.pos+Quaternion.Euler(0,f.yaw,0)*Vector3.forward*2.11f;
            if(prev<1.386f&&f.age>=1.386f)for(int j=0;j<3;j++){
                if(w.eggs[j].live||w.beings[j+1].state!=BehaviourState.Inactive)continue;
                var spot=Pilot.Move(f.pos,Quaternion.Euler(0,f.yaw,0)*Vector3.forward*1.52f,.825f,out var b,.228f);
                var egg=w.eggs[j];egg.spot=spot;egg.live=true;egg.left=10.6f;egg.source=-1;egg.frost=0;break;
            }
            if(f.age>2.44f){f.Enter(BehaviourState.Listen);w.alert=Max(w.alert,6);}
            return;
        }
        if(f.state==BehaviourState.Windup){
            f.speed=0;
            if(f.age<.323f){f.gaze=player.head;Steer(f,player.root,136,dt);}
            if(f.age>(adult?.672f:.473f))f.Enter(BehaviourState.Strike);
            return;
        }
        if(f.state==BehaviourState.Strike){
            var dir=Quaternion.Euler(0,f.yaw,0)*Vector3.forward;
            if(f.age<.188f){
                f.pos=Pilot.Move(f.pos,dir*(dt*(adult?3.363f:2.46f)),adult?2.365f:1.15f,out var blocked,adult?.438f:.268f);
            }
            if(prev<.138f&&f.age>=.138f){
                for(int j=0;j<4;j++)if(w.Here(j)&&w.health[j]>0&&w.protect[j]<=0){
                    var target=team[j];Vector3 d=Flat(target.root-f.pos);
                    if(d.magnitude>span+.19f||Vector3.Dot(dir,d.normalized)<.278f&&d.magnitude>.517f)continue;
                    if(Physics.Linecast(f.pos+Vector3.up*(adult?1.53f:.85f),target.head,Walls,QueryTriggerInteraction.Ignore))continue;
                    w.health[j]=Max(0,w.health[j]-(adult?36:16));
                    w.protect[j]=.814f;
                    if(w.health[j]<=0)w.bleed[j]=38;
                }
            }
            if(f.age>.312f)f.Enter(BehaviourState.Recover);
            return;
        }
        if(f.state==BehaviourState.Recover){
            f.speed=0;f.gaze=player.head;
            if(f.age>(adult?1.416f:.873f))f.Enter(BehaviourState.Chase);
            return;
        }
        f.victim=who;f.gaze=player.head;
        if(adult&&w.time>=w.searchAt){
            w.searchAt=w.time+(w.blackout?19.43f:25.7f);
            if(range>4.63f||w.ice!=7&&range>3.5f){f.Enter(BehaviourState.Retch);return;}
        }
        if(visible&&range<=span&&w.time>4.3f){f.Enter(BehaviourState.Windup);f.speed=0;return;}
        if(!adult){
            if(f.state!=BehaviourState.Chase)f.Enter(BehaviourState.Chase);
            Run(n,player.root,2.996f+.2f*w.Count,dt);return;
        }
        if(detected&&f.state==BehaviourState.Chase)w.alert=Max(w.alert,5.5f);
        if(f.state==BehaviourState.Listen){
            f.speed=0;Steer(f,player.root,104,dt);
            if(f.age>(w.time<5?4.5f:1.416f)){
                if(detected||w.alert>0||w.ice==7){f.Enter(BehaviourState.Chase);w.alert=Max(6,w.alert);}
                else f.Enter(BehaviourState.Stalk);
            }
        }else if(f.state==BehaviourState.Stalk) {
            if(w.alert>0||w.ice==7||w.noiseUntil>w.time||w.time>w.patience){
                f.Enter(BehaviourState.Chase);w.alert=Max(w.alert,9);w.patience=w.time+19.5f;
            }else if(detected&&f.age>.18f){f.Enter(BehaviourState.Listen);w.alert=Max(w.alert,6);}
            else{
                var point=Plan.Running[w.wander%Plan.Running.Length];
                if(GroundDistance(f.pos,point)<.93f||f.age>13){
                    w.wander=(w.wander+(w.run%2==0?1:7))%Plan.Running.Length;
                    f.Enter(BehaviourState.Listen);
                }else Run(n,point,1.498f,dt);
            }
        }else if(f.state==BehaviourState.Chase){
            if(w.alert<=0&&!detected&&w.ice!=7&&range>5.16f){f.Enter(BehaviourState.Stalk);f.speed=0;return;}
            float push=2.55f+.199f*w.Frozen+.097f*w.Count+(w.blackout?.215f:0);
            if(w.panic>0||f.age>6.66f&&f.age%7<1.438f)push+=.62f;
            Run(n,!visible&&w.noiseUntil>w.time?w.noise:player.root,push,dt);
        }
    }
}
}

